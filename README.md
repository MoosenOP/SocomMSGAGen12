# SOCOM x MSGA GEN-12 Expansion — v1.1.1

An in-game customization expansion for **SPT 4.1.6** and **Make Shotguns Great Again 1.21.x**, part of the SOCOM Expansion Project.

## Installation

1. Install SPT 4.1.6, [SOCOM Expansion Core](https://github.com/MoosenOP/SocomExpansionCore) 0.1.x, Make Shotguns Great Again 1.21.x, and WTT ServerCommonLib 3.0.6 or later in the 3.0.x series. SOCOM Armory and its trader are required for SOCOM trader offers.
2. Back up profiles and the existing mod folder. Stop the server, remove the old `SPT_Runtime/user/mods/SocomMSGAGen12/` folder and extract the release ZIP into the directory containing `SPT_Runtime`. Do not merge older test packages.
3. Start the server and restart all game clients. Confirm the expansion loads as version 1.1.1.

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

Tested on SPT 4.1.6 with MSGA 1.21.0. The runtime audit and independent HTTP check confirmed 30 server conflict lists unchanged and 27 intended directed conflict entries absent from the actual client response. In-game weapon builder testing passed. Full saved-preset persistence, client-side AI isolation and Fika synchronization have not been separately confirmed.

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

Scanned November 28, 2026 (results supplied by the maintainer).

- [Release ZIP: 0/66 detections](https://www.virustotal.com/gui/file/9049c93232f2eed76dfedc69fbebef91641fc8c7ff792c0c8505bf87fb39e7e9)
- [Compiled DLL: 0/68 detections](https://www.virustotal.com/gui/file/c9c2df783b8a1a23b22a33f72768422584148d22334d23f81d6b7bfa2aa44f0f)

Release ZIP SHA-256: `9049c93232f2eed76dfedc69fbebef91641fc8c7ff792c0c8505bf87fb39e7e9`

DLL SHA-256: `c9c2df783b8a1a23b22a33f72768422584148d22334d23f81d6b7bfa2aa44f0f`

No security vendors flagged either file at the time of the scans. Scan results do not guarantee safety.
