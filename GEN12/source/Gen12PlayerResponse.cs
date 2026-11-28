using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SOCOM_MSGA;

// Pure transformation of a serialized game-client response. Never accesses the live item table.
internal static class Gen12PlayerResponse
{
    internal static readonly HashSet<string> StandardBarrels = new(StringComparer.Ordinal)
    { "59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b" };
    internal static readonly HashSet<string> SocomBarrels = new(StringComparer.Ordinal)
    { "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662" };
    internal static readonly HashSet<string> StandardHandguards = new(StringComparer.Ordinal)
    { "6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa2c", "9ceef09b3f1c4faa8b410214" };
    internal static readonly HashSet<string> SocomHandguards = new(StringComparer.Ordinal)
    { "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "6a18f1e04e75b912c237aa27", "c68b5bd980784d108b6e1fae", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec" };
    internal static readonly HashSet<string> Targets = new(StandardBarrels.Concat(SocomBarrels).Concat(StandardHandguards).Concat(SocomHandguards), StringComparer.Ordinal);

    internal static bool RemovePair(string a, string b) =>
        (SocomBarrels.Contains(a) && (StandardHandguards.Contains(b) || SocomHandguards.Contains(b))) ||
        (StandardBarrels.Contains(a) && SocomHandguards.Contains(b)) ||
        (SocomHandguards.Contains(a) && (StandardBarrels.Contains(b) || SocomBarrels.Contains(b))) ||
        (StandardHandguards.Contains(a) && SocomBarrels.Contains(b));

    internal sealed record Change(string Item, string[] Before, string[] After, string[] Removed);
    internal sealed record Result(string Payload, Dictionary<string,string[]> OriginalConflicts, List<Change> Changes);

    // Supports the raw dictionary and the normal SPT data envelope. Unknown shapes fail closed.
    internal static Result Rewrite(string original)
    {
        using var doc = JsonDocument.Parse(original);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Expected item dictionary or envelope.");
        bool envelope = root.TryGetProperty("data", out var data);
        var items = envelope ? data : root;
        if (items.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Invalid item dictionary.");
        var before = new Dictionary<string,string[]>(StringComparer.Ordinal);
        var changes = new List<Change>();
        var replacements = new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (string id in Targets.OrderBy(x => x, StringComparer.Ordinal))
        {
            if (!items.TryGetProperty(id, out var item) || item.ValueKind != JsonValueKind.Object ||
                !item.TryGetProperty("_props", out var props) || props.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Missing expected GEN-12 template {id}.");
            if (!item.TryGetProperty("_id", out var itemId) || itemId.ValueKind != JsonValueKind.String || itemId.GetString() != id)
                throw new InvalidDataException($"Unexpected template identity {id}.");
            string[] conflicts = [];
            if (props.TryGetProperty("ConflictingItems", out var list) && list.ValueKind != JsonValueKind.Null)
            {
                if (list.ValueKind != JsonValueKind.Array || list.EnumerateArray().Any(x => x.ValueKind != JsonValueKind.String))
                    throw new InvalidDataException($"Unexpected conflict list {id}.");
                conflicts = list.EnumerateArray().Select(x => x.GetString()!).ToArray();
            }
            before.Add(id, conflicts);
            var removed = conflicts.Where(x => RemovePair(id, x)).ToArray();
            if (removed.Length == 0) continue;
            var kept = conflicts.Where(x => !RemovePair(id, x)).ToArray();
            // Edit only the selected item's JSON; verify by restoring the original list.
            var copy = JsonNode.Parse(item.GetRawText())!.AsObject();
            var p = copy["_props"]!.AsObject();
            p["ConflictingItems"] = new JsonArray(kept.Select(x => (JsonNode?)JsonValue.Create(x)).ToArray());
            string changed = copy.ToJsonString();
            p["ConflictingItems"] = JsonNode.Parse(props.GetProperty("ConflictingItems").GetRawText());
            if (!JsonNode.DeepEquals(copy, JsonNode.Parse(item.GetRawText())))
                throw new InvalidDataException($"Unexpected non-conflict change {id}.");
            replacements.Add(id, changed);
            changes.Add(new Change(id, conflicts, kept, removed));
        }
        if (changes.Count == 0) return new Result(original, before, changes);
        // Copy all non-target items and envelope fields verbatim as JSON values.
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            void WriteItems()
            {
                writer.WriteStartObject();
                foreach (var entry in items.EnumerateObject())
                {
                    writer.WritePropertyName(entry.Name);
                    if (replacements.TryGetValue(entry.Name, out string? replacement)) writer.WriteRawValue(replacement);
                    else writer.WriteRawValue(entry.Value.GetRawText(), skipInputValidation: true);
                }
                writer.WriteEndObject();
            }
            if (envelope)
            {
                writer.WriteStartObject();
                foreach (var entry in root.EnumerateObject())
                {
                    writer.WritePropertyName(entry.Name);
                    if (entry.NameEquals("data")) WriteItems();
                    else writer.WriteRawValue(entry.Value.GetRawText(), skipInputValidation: true);
                }
                writer.WriteEndObject();
            }
            else WriteItems();
        }
        return new Result(Encoding.UTF8.GetString(stream.ToArray()), before, changes);
    }
}
