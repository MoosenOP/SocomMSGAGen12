using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SOCOM_MSGA;

// Synchronize the in-game allowed-item filters from both existing Chevron variants
// after content mods have registered their additions. Do not modify shared rail
// templates, slot identities, assets, or conflict lists.
[Injectable(TypePriority = OnLoadOrder.PostLoad + 50_004)]
public sealed class Gen12ChevronFilterCompatibility(TemplateTable templates, ISptLogger<Gen12ChevronFilterCompatibility> logger) : IOnLoad
{
    private static readonly string[] ChevronReferences = ["c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214"];
    private static readonly (string Parent, string Slot)[] Targets =
    [
        ("ff62ae5eb214827af6380e4a", "mod_mount_000"),
        ("d50097f8c272f4b85cc6c428", "mod_mount_000"),
        ("727231e3935e5e987ff45903", "mod_mount_000"),
        ("f42b7a4a53bb849fe384765d", "mod_mount_000"),
        ("52ede9dde9671ded9d3ce2ee", "mod_mount_000"),
        ("c8bcc1a2d50af34a50bb62ff", "mod_mount_000"),
        ("db66562b032f565e0a9c3687", "mod_foregrip"),
        ("f38d5937249f29902167fedf", "mod_foregrip"),
        ("5c354bba6b26ac23c62096a7", "mod_foregrip"),
        ("7719f7e0a50e442a03951479", "mod_foregrip"),
        ("ad23abdbdea254f0e4ecde32", "mod_foregrip"),
        ("83001fb99f91f4e8f0977cec", "mod_foregrip"),
        ("6a18f1e04e75b912c237aa27", "mod_foregrip"),
        ("6a18f1e04e75b912c237aa2c", "mod_foregrip"),
        ("c68b5bd980784d108b6e1fae", "mod_foregrip"),
        ("9ceef09b3f1c4faa8b410214", "mod_foregrip"),
    ];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var allowed = new HashSet<MongoId>();
        foreach (var reference in ChevronReferences)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!templates.Items.TryGetValue(new MongoId(reference), out var item) || item?.Properties is null)
            {
                logger.Warning($"[GEN-12 Revision C] Missing Chevron reference {reference}.");
                continue;
            }
            int count = 0;
            foreach (var slot in item.Properties.Slots ?? [])
            {
                if (!string.Equals(slot.Name, "mod_foregrip", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var filter in slot.Properties?.Filters ?? [])
                {
                    if (filter.Filter is null) continue;
                    foreach (var id in filter.Filter) { allowed.Add(id); count++; }
                }
            }
            logger.Success($"[GEN-12 Revision C] Chevron reference {reference}: {count} live filter entries.");
        }
        if (allowed.Count == 0)
        {
            logger.Warning("[GEN-12 Revision C] No Chevron foregrip entries available; leaving all target filters unchanged.");
            return Task.CompletedTask;
        }
        int successful = 0;
        int added = 0;
        foreach (var (parent, slotName) in Targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!templates.Items.TryGetValue(new MongoId(parent), out var item) || item?.Properties is null)
            {
                logger.Warning($"[GEN-12 Revision C] Missing target {parent}; skipped.");
                continue;
            }
            bool found = false;
            int localAdded = 0;
            foreach (var slot in item.Properties.Slots ?? [])
            {
                if (!string.Equals(slot.Name, slotName, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var filter in slot.Properties?.Filters ?? [])
                {
                    if (filter.Filter is null) continue;
                    found = true;
                    foreach (var id in allowed)
                        if (filter.Filter.Add(id)) localAdded++;
                }
            }
            if (!found) logger.Warning($"[GEN-12 Revision C] Missing target filter {parent}/{slotName}; skipped.");
            else { successful++; added += localAdded; logger.Success($"[GEN-12 Revision C] {parent}/{slotName}: {localAdded} entries added."); }
        }
        logger.Success($"[GEN-12 Revision C] Chevron live filter: {allowed.Count} unique entries; {successful}/{Targets.Length} target slots; {added} additions. Native rail filters unchanged.");
        return Task.CompletedTask;
    }
}
