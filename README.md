# SOCOM x MSGA GEN-12 Expansion - v1.1.2

An in-game customization expansion for **SPT 4.1.6** and **Make Shotguns Great Again 1.22.x**, part of the SOCOM Expansion Project.

## v1.1.2 compatibility update

Targets MSGA 1.22.x on SPT 4.1.6. Install [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo) 2.0.x (minimum 2.0.1), now required by MSGA. Existing GEN-12 item definitions, assets and compatibility behavior are unchanged. The maintainer confirmed in-game functionality on December 14, 2026.

## Installation

1. Install SPT 4.1.6, [SOCOM Expansion Core](https://github.com/MoosenOP/SocomExpansionCore) 0.1.x, Make Shotguns Great Again 1.22.x, Lots of Ammo ~2.0.1, and WTT ServerCommonLib 3.0.6 or later in the 3.0.x series. SOCOM Armory and its trader are required for SOCOM trader offers.
2. Back up profiles and the existing mod folder. Stop the server, remove the old `SPT_Runtime/user/mods/SocomMSGAGen12/` folder and extract the release ZIP into the directory containing `SPT_Runtime`. Do not merge older test packages.
3. Start the server and restart all game clients. Confirm the expansion loads as version 1.1.2.

Keep dependency mods separate; no upstream files need to be edited. The previous custom 7.25-inch barrel item ID is retained and now uses the MSGA 178mm game asset. Existing IDs were preserved; back up profiles before updating.

## What's new in v1.1.1

- Updated for MSGA 1.21.x and expanded compatibility across standard and SOCOM game items.
- 28 custom item definitions and 26 SOCOM LL3 offers.
- Six new SOCOM short handguard variants, plus standard and SOCOM SBS and Chevron 6.5-inch variants.
- Updated virtual item balancing, magazine capacities, naming and purple SOCOM inventory backgrounds.
- Shared live Chevron attachment filters, corrected 4-inch in-game attachment positioning, and retained existing rail compatibility.
- Optional client-facing relaxation of selected GEN-12 pairing conflicts involving SOCOM items. The original server conflict data used by native bot generation remains intact.

## Compatibility option

`config/Gen12PlayerCompatibility.json` enables the optional client-response feature by default. Set `enabled` to `false` to restore the original conflict behavior, then restart the server and all clients. Standard/standard and unrelated conflicts are not removed by this feature. This is a client-facing change, not a proven player-owner-only override.

## Validation

For v1.1.2, structural checks, compilation and automated response regression tests passed; in-game functionality was confirmed by the maintainer. The following detailed runtime audit results refer to v1.1.1 on SPT 4.1.6 with MSGA 1.21.0. The runtime audit and independent HTTP check confirmed 30 server conflict lists unchanged and 27 intended directed conflict entries absent from the actual client response. In-game weapon builder testing passed. Full saved-preset persistence, client-side AI isolation and Fika synchronization have not been separately confirmed.

See [GEN12/CHANGELOG.md](GEN12/CHANGELOG.md) for release history. The source repository includes regression fixtures and a server-only validation script.

## Credits

This add-on depends on independently maintained SPT, Make Shotguns Great Again, SOCOM Expansion Core, WTT ServerCommonLib and SOCOM Armory projects. Dependency mods retain their own licenses and distribution terms and are not bundled here.

[Download releases](https://github.com/MoosenOP/SocomMSGAGen12/releases) · [Build instructions](GEN12/BUILDING.md)

## v1.1.1 screenshot gallery

![In-game GEN-12 showcase 1](images/genesis12-v111-01.png)

![In-game GEN-12 showcase 2](images/genesis12-v111-02.png)

![In-game GEN-12 showcase 3](images/genesis12-v111-03.png)

![In-game GEN-12 showcase 4](images/genesis12-v111-04.png)

## VirusTotal verification

Scanned December 14, 2026 (Arizona local date). The release archive and compiled DLL both received zero detections in the maintainer's VirusTotal reports.

| File | Detections | SHA-256 / report |
| --- | --- | --- |
| `SocomMSGAGen12_v1.1.2_SPT416.zip` | 0/66 | [`6e08d15c44a97f36fa8980e5b78e77091022102d5b6f65803a177f44d0155512`](https://www.virustotal.com/gui/file/6e08d15c44a97f36fa8980e5b78e77091022102d5b6f65803a177f44d0155512) |
| `SocomMSGAGen12.dll` | 0/69 | [`db10dbc696dc4663830f634ce2b3117a4b702299386c4ce8a6f3d2d1a0ae3519`](https://www.virustotal.com/gui/file/db10dbc696dc4663830f634ce2b3117a4b702299386c4ce8a6f3d2d1a0ae3519) |

These results apply only to the exact scanned files, not rebuilt archives or other versions. Zero detections do not guarantee safety.
