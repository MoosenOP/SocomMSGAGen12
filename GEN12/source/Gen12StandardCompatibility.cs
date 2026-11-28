using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SOCOM_MSGA;

// In-game compatibility only: append registered GEN-12 add-on templates to
// existing standard MSGA slots, without replacing their original filters.
// Run after item registration and before this add-on registers trader offers.
[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 1)]
public sealed class Gen12StandardCompatibility(TemplateTable templates, ISptLogger<Gen12StandardCompatibility> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        int added = 0;
        int missing = 0;
        void Extend(string parent, string slotName, string[] children)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!templates.Items.TryGetValue(new MongoId(parent), out var item) || item?.Properties is null)
            {
                missing++;
                logger.Warning($"[GEN-12 1.1.1] Missing standard MSGA template {parent}; compatibility skipped.");
                return;
            }
            bool found = false;
            foreach (var slot in item.Properties.Slots ?? [])
            {
                if (!string.Equals(slot.Name, slotName, StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var filter in slot.Properties?.Filters ?? [])
                {
                    if (filter.Filter is null) continue;
                    found = true;
                    foreach (var child in children)
                    {
                        var id = new MongoId(child);
                        if (!templates.Items.ContainsKey(id)) { missing++; continue; }
                        if (filter.Filter.Add(id)) added++;
                    }
                }
            }
            if (!found)
            {
                missing++;
                logger.Warning($"[GEN-12 1.1.1] Missing {slotName} filter on {parent}.");
            }
        }
        Extend("5db7c8f937454c211a9b6abf", "mod_pistol_grip", ["44636d326e4368099a6fc24c"]);
        Extend("5db7c8f937454c211a9b6abf", "mod_magazine", ["3c893ca0df864892c4970258", "71b6935f560e07319266291e", "69a3fcb7d52cb670bd1a9d80", "ecb2420b6aef87a42c2407b6"]);
        Extend("5db7c8f937454c211a9b6abf", "mod_reciever", ["f00ba3722e268faae8e382a8", "8194711ae34a9cd37c4a3033", "85577e55463212a89ca5864c", "bc8c344e8db10854c135ad32", "6dae3ad9a9830c64a232db73", "1bfe0554c7f480ed95016e8d"]);
        Extend("a1568593681c8f8b8ea61d2a", "mod_pistol_grip", ["44636d326e4368099a6fc24c"]);
        Extend("a1568593681c8f8b8ea61d2a", "mod_magazine", ["3c893ca0df864892c4970258", "71b6935f560e07319266291e", "69a3fcb7d52cb670bd1a9d80", "ecb2420b6aef87a42c2407b6"]);
        Extend("a1568593681c8f8b8ea61d2a", "mod_reciever", ["f00ba3722e268faae8e382a8", "8194711ae34a9cd37c4a3033", "85577e55463212a89ca5864c", "bc8c344e8db10854c135ad32", "6dae3ad9a9830c64a232db73", "1bfe0554c7f480ed95016e8d"]);
        Extend("f00ba3722e268faae8e382a8", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("f00ba3722e268faae8e382a8", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("8194711ae34a9cd37c4a3033", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("8194711ae34a9cd37c4a3033", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("85577e55463212a89ca5864c", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("85577e55463212a89ca5864c", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("bc8c344e8db10854c135ad32", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("bc8c344e8db10854c135ad32", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("6dae3ad9a9830c64a232db73", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("6dae3ad9a9830c64a232db73", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("1bfe0554c7f480ed95016e8d", "mod_barrel", ["59826745f24ffdc4e68ce11f", "f6c450b3547026ceda23d7d4", "92d8f9f79de51f76d21969af", "880271055d4dc2c3c0f0f34b", "a0a326559def9021291f4885", "02448fdc92bfa64185d93054", "6a18f1e04e75b912c237aa25", "690411b8cfd2f75fd4ffb662"]);
        Extend("1bfe0554c7f480ed95016e8d", "mod_handguard", ["6374b8ea6e2a1f031b8edb6f", "9bcbdc63c5362c0992b3609e", "a5891b6421140c63068c27e9", "bb7adcd5a60801219d5b8f8d", "daf70de9cf9cf900b3a4d2de", "8afbcab186d9ca43b539c927", "db66562b032f565e0a9c3687", "5c354bba6b26ac23c62096a7", "ad23abdbdea254f0e4ecde32", "ff62ae5eb214827af6380e4a", "727231e3935e5e987ff45903", "52ede9dde9671ded9d3ce2ee", "6a18f1e04e75b912c237aa27", "6a18f1e04e75b912c237aa2c", "c68b5bd980784d108b6e1fae", "9ceef09b3f1c4faa8b410214", "d50097f8c272f4b85cc6c428", "f42b7a4a53bb849fe384765d", "c8bcc1a2d50af34a50bb62ff", "f38d5937249f29902167fedf", "7719f7e0a50e442a03951479", "83001fb99f91f4e8f0977cec"]);
        Extend("59826745f24ffdc4e68ce11f", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("f6c450b3547026ceda23d7d4", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("92d8f9f79de51f76d21969af", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("880271055d4dc2c3c0f0f34b", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("a0a326559def9021291f4885", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("02448fdc92bfa64185d93054", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("6a18f1e04e75b912c237aa25", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("690411b8cfd2f75fd4ffb662", "mod_muzzle", ["8851489678b78ad575a33564", "c6de977280d041e5844209c1", "6a18f1e04e75b912c237aa31"]);
        Extend("ff62ae5eb214827af6380e4a", "mod_mount_000", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("ff62ae5eb214827af6380e4a", "mod_mount_001", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("ff62ae5eb214827af6380e4a", "mod_mount_002", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("727231e3935e5e987ff45903", "mod_mount_000", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("727231e3935e5e987ff45903", "mod_mount_001", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("727231e3935e5e987ff45903", "mod_mount_002", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("52ede9dde9671ded9d3ce2ee", "mod_mount_000", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("52ede9dde9671ded9d3ce2ee", "mod_mount_001", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("52ede9dde9671ded9d3ce2ee", "mod_mount_002", ["5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb"]);
        Extend("ff62ae5eb214827af6380e4a", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        Extend("727231e3935e5e987ff45903", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        Extend("52ede9dde9671ded9d3ce2ee", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        Extend("db66562b032f565e0a9c3687", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        Extend("5c354bba6b26ac23c62096a7", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        Extend("ad23abdbdea254f0e4ecde32", "mod_sight_front", ["5ba26b01d4351e0085325a51", "5dfa3d950dee1b22f862eae0", "5c17804b2e2216152006c02f", "5fb6567747ce63734e3fa1dc", "5bc09a30d4351e00367fb7c8", "5c18b90d2e2216152142466b", "5fc0fa362770a0045c59c677", "5894a73486f77426d259076c", "57fd23e32459772d0805bcf1", "544909bb4bdc2d6f028b4577", "5d10b49bd7ad1a1a560708b0", "5c06595c0db834001a66af6c", "5a7b483fe899ef0016170d15", "61605d88ffa6e502ac5e7eeb", "5c5952732e2216398b5abda2", "644a3df63b0b6f03e101e065"]);
        // Native rail child filters determine which Picatinny grips can be attached.
        foreach (var rail in new string[] { "5b7be47f5acfc400170e2dd2", "6269220d70b6c02e665f2635", "6269545d0e57f218e4548ca2", "669a6a4a525be1d2d004b8eb" })
        {
            if (!templates.Items.TryGetValue(new MongoId(rail), out var railItem) || railItem?.Properties is null) continue;
            int gripOptions = 0;
            foreach (var slot in railItem.Properties.Slots ?? [])
            {
                if (!string.Equals(slot.Name, "mod_foregrip", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var filter in slot.Properties?.Filters ?? [])
                    if (filter.Filter is not null) gripOptions += filter.Filter.Count;
            }
            logger.Success($"[GEN-12 Revision C] Native rail {rail}: {gripOptions} foregrip filter entries (unchanged).");
        }
        logger.Success($"[GEN-12 1.1.1 Revision C] Standard MSGA compatibility: {added} filter additions; {missing} missing templates/filters.");
        return Task.CompletedTask;
    }
}
