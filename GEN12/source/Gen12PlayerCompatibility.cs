using System.Reflection;
using System.Text.Json;
using HarmonyLib;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Callbacks;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Servers;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SOCOM_MSGA;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 50_005)]
public sealed class Gen12PlayerCompatibility(TemplateTable templates, ISptLogger<Gen12PlayerCompatibility> logger) : IOnLoad
{
    private const string PatchId = "com.socom.expansion.msga.gen12.clientresponse05d1";
    private static Harmony? harmony;
    private static TemplateTable? table;
    private static ISptLogger<Gen12PlayerCompatibility>? log;
    private static string? reportPath;
    private static readonly object ReportLock = new();
    private static bool reported;
    private static bool failureLogged;
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
            string config = Path.Combine(dir, "config", "Gen12PlayerCompatibility.json");
            reportPath = Path.Combine(dir, "reports", "Gen12_Player_Compatibility_RevisionD1.json");
            // Remove stale evidence even if disabled or initialization fails.
            if (File.Exists(reportPath)) File.Delete(reportPath);
            using var settings = JsonDocument.Parse(File.ReadAllText(config));
            if (!settings.RootElement.GetProperty("enabled").GetBoolean())
            {
                logger.Warning("[GEN-12 Revision D1] Client response feature disabled; Revision C behavior retained.");
                return Task.CompletedTask;
            }
            // Verified against the installed SPT 4.1.6 binary. This delegate conversion
            // intentionally causes a build error if a future SDK changes the endpoint signature.
            _ = (Func<DataCallbacks, string, EmptyRequestData, MongoId, ValueTask<StreamedJsonBody>>)BindEndpoint;
            var target = typeof(DataCallbacks).GetMethod(nameof(DataCallbacks.GetTemplateItems),
                BindingFlags.Public | BindingFlags.Instance, null,
                [typeof(string), typeof(EmptyRequestData), typeof(MongoId)], null);
            if (target is null || target.ReturnType != typeof(ValueTask<StreamedJsonBody>))
                throw new MissingMethodException("Expected SPT 4.1.6 streamed item response signature not found.");
            table = templates;
            log = logger;
            harmony = new Harmony(PatchId);
            harmony.Patch(target, postfix: new HarmonyMethod(typeof(Gen12PlayerCompatibility), nameof(Postfix)) { priority = Priority.Last });
            logger.Success("[GEN-12 Revision D1] StreamedJsonBody response hook installed. Awaiting /client/items request; server conflict table not edited.");
        }
        catch (Exception ex)
        {
            logger.Warning($"[GEN-12 Revision D1] Feature unavailable; original behavior retained: {ex.Message}");
        }
        return Task.CompletedTask;
    }

    private static ValueTask<StreamedJsonBody> BindEndpoint(DataCallbacks callbacks, string url,
        EmptyRequestData request, MongoId sessionId) => callbacks.GetTemplateItems(url, request, sessionId);

    private static void Postfix(ref ValueTask<StreamedJsonBody> __result)
    {
        // Never block an asynchronous original or consume a ValueTask twice.
        __result = RewriteAsync(__result);
    }

    private static async ValueTask<StreamedJsonBody> RewriteAsync(ValueTask<StreamedJsonBody> originalTask)
    {
        StreamedJsonBody original = await originalTask.ConfigureAwait(false);
        try
        {
            var before = Snapshot();
            if (original.Payload is null) throw new InvalidDataException("Empty streamed item response payload.");
            // The installed SptHttpListener.SendStreamedJsonAsync serializes Payload using
            // this same native option set, rather than serializing the wrapper itself.
            string originalJson = JsonSerializer.Serialize(original.Payload, JsonUtil.JsonSerializerOptionsNoIndent);
            var result = Gen12PlayerResponse.Rewrite(originalJson);
            if (!Same(before, result.OriginalConflicts)) throw new InvalidDataException("Original client conflict lists do not match live server templates.");
            var after = Snapshot();
            if (!Same(before, after)) throw new InvalidDataException("Live server conflict snapshot changed during response processing.");
            // Own the copied JSON independently of the temporary document and live item table.
            using var document = JsonDocument.Parse(result.Payload);
            var replacement = new StreamedJsonBody(document.RootElement.Clone())
            {
                ExtensionData = new Dictionary<string, object>(original.ExtensionData)
            };
            lock (ReportLock)
            {
                if (!reported)
                {
                    var report = new { status = "PASS", serverConflictsUnchanged = true, targetCount = before.Count,
                        changedItems = result.Changes.Count, removedEntries = result.Changes.Sum(c => c.Removed.Length),
                        serverConflicts = before, changes = result.Changes, utc = DateTimeOffset.UtcNow };
                    Directory.CreateDirectory(Path.GetDirectoryName(reportPath!)!);
                    string tmp = reportPath! + ".tmp";
                    File.WriteAllText(tmp, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
                    File.Move(tmp, reportPath!, overwrite: true);
                    log?.Success($"[GEN-12 Revision D1] Response audit PASS: {report.changedItems} templates, {report.removedEntries} directed conflict entries removed; {report.targetCount} live server lists unchanged. {reportPath}");
                    reported = true;
                }
            }
            return replacement;
        }
        catch (Exception ex)
        {
            lock (ReportLock)
            {
                if (!failureLogged) log?.Warning($"[GEN-12 Revision D1] Response audit failed; original response returned: {ex.Message}");
                failureLogged = true;
                reported = false;
                try { if (reportPath is not null && File.Exists(reportPath)) File.Delete(reportPath); } catch { }
            }
            return original;
        }
    }

    private static Dictionary<string,string[]> Snapshot()
    {
        var result = new Dictionary<string,string[]>(StringComparer.Ordinal);
        foreach (string id in Gen12PlayerResponse.Targets.OrderBy(x => x, StringComparer.Ordinal))
        {
            if (table is null || !table.Items.TryGetValue(new MongoId(id), out var item) || item?.Properties is null)
                throw new InvalidDataException($"Missing live template {id}.");
            result[id] = item.Properties.ConflictingItems?.Select(x => x.ToString()).ToArray() ?? [];
        }
        return result;
    }
    private static bool Same(Dictionary<string,string[]> a, Dictionary<string,string[]> b) =>
        a.Count == b.Count && a.All(p => b.TryGetValue(p.Key, out var other) &&
            p.Value.OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(other.OrderBy(x => x, StringComparer.Ordinal)));
}
