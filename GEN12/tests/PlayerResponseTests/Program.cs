using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using SOCOM_MSGA;

static void Assert(bool pass, string message) { if (!pass) throw new Exception(message); }
static JsonObject Items(JsonNode doc) => (doc["data"] ?? doc).AsObject();
static string[] Conflicts(JsonNode? item) => (item?["_props"]?["ConflictingItems"] as JsonArray)?.Select(x => x!.GetValue<string>()).ToArray() ?? [];
static string ReadPayload(string path)
{
    var bytes = File.ReadAllBytes(path);
    if (bytes.Length > 2 && (bytes[0] == 0x78 || (bytes[0] == 0x1f && bytes[1] == 0x8b)))
    {
        using var ms = new MemoryStream(bytes);
        using Stream decompressor = bytes[0] == 0x78 ? new ZLibStream(ms, CompressionMode.Decompress) : new GZipStream(ms, CompressionMode.Decompress);
        using var reader = new StreamReader(decompressor, Encoding.UTF8);
        return reader.ReadToEnd();
    }
    return Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
}
if (args.Length == 3 && args[0] == "--verify-live")
{
    var actual = JsonNode.Parse(ReadPayload(args[1]))!;
    var report = JsonNode.Parse(File.ReadAllText(args[2]))!;
    Assert(report["status"]?.GetValue<string>() == "PASS" && report["serverConflictsUnchanged"]?.GetValue<bool>() == true, "No successful server-side audit");
    var expected = report["serverConflicts"]!.AsObject();
    Assert(expected.Count == Gen12PlayerResponse.Targets.Count, "Incomplete server snapshot");
    int removed = 0;
    foreach (var kv in expected)
    {
        Assert(Gen12PlayerResponse.Targets.Contains(kv.Key), "Unexpected server snapshot target");
        var prior = kv.Value!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
        var remaining = prior.Where(x => !Gen12PlayerResponse.RemovePair(kv.Key, x)).ToArray();
        Assert(Items(actual).ContainsKey(kv.Key), "Client missing target " + kv.Key);
        Assert(Conflicts(Items(actual)[kv.Key]).OrderBy(x => x).SequenceEqual(remaining.OrderBy(x => x)), "Live conflict mismatch " + kv.Key);
        removed += prior.Length - remaining.Length;
    }
    Assert(removed > 0, "No actual pairing restrictions lifted");
    Assert(report["removedEntries"]!.GetValue<int>() == removed, "Report count mismatch");
    Console.WriteLine($"PASS LIVE: {expected.Count} server lists unchanged per audit, {removed} intended directed entries absent from actual HTTP response.");
    return;
}
if (args.Length != 2) throw new Exception("Expected original and expected fixture paths.");
string fixture = File.ReadAllText(args[0]);
var expectedDoc = JsonNode.Parse(File.ReadAllText(args[1]))!;
var result = Gen12PlayerResponse.Rewrite(fixture);
Assert(JsonNode.DeepEquals(JsonNode.Parse(result.Payload), expectedDoc), "Actual transformer differs from independently generated expected fixture");
Assert(result.Changes.Count > 0 && result.Changes.Sum(c => c.Removed.Length) > 0, "No changes");
Assert(result.OriginalConflicts.Count == 30, "Unexpected target count");
Assert(Gen12PlayerResponse.Rewrite(result.Payload).Payload == result.Payload, "Idempotence failure");
var raw = Items(JsonNode.Parse(fixture)!).ToJsonString();
Assert(JsonNode.DeepEquals(JsonNode.Parse(Gen12PlayerResponse.Rewrite(raw).Payload), Items(expectedDoc)), "Raw payload failure");
var malformed = JsonNode.Parse(fixture)!;
Items(malformed).Remove(Gen12PlayerResponse.Targets.First());
bool rejected = false;
try { Gen12PlayerResponse.Rewrite(malformed.ToJsonString()); } catch (InvalidDataException) { rejected = true; }
Assert(rejected, "Missing template not rejected");
// Exercise all directed combinations, including pairings absent from the actual source fixture.
var matrix = JsonNode.Parse(fixture)!;
var matrixItems = Items(matrix);
var classification = matrixItems.Where(x => Gen12PlayerResponse.Targets.Contains(x.Key)).ToDictionary(
    x => x.Key, x => (Barrel: x.Value!["_name"]!.GetValue<string>().Contains("barrel"), Socom: x.Value!["_name"]!.GetValue<string>().EndsWith(" SOCOM")));
foreach (var kv in classification)
{
    matrixItems[kv.Key]!["_props"]!["ConflictingItems"] = new JsonArray(classification.Keys.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray());
}
var actualMatrix = Items(JsonNode.Parse(Gen12PlayerResponse.Rewrite(matrix.ToJsonString()).Payload)!);
foreach (var kv in classification)
{
    var keep = classification.Where(x => x.Value.Barrel == kv.Value.Barrel || !(x.Value.Socom || kv.Value.Socom)).Select(x => x.Key);
    Assert(Conflicts(actualMatrix[kv.Key]).SequenceEqual(keep), "Full pair matrix mismatch " + kv.Key);
}
Console.WriteLine("PASS: all 900 directed combinations of 30 target templates match independent name-based classification.");
Console.WriteLine($"PASS: exact expected fixture, raw/envelope, idempotence, missing-template rejection; {result.Changes.Count} changed templates; {result.Changes.Sum(c => c.Removed.Length)} directed entries removed.");
