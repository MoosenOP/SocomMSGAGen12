# Changelog

## v1.1.2 - MSGA 1.22 compatibility update

- Target MSGA 1.22.x on SPT 4.1.6; MSGA now requires Lots of Ammo ~2.0.1.
- Preserve all item IDs, offers, assets and compatibility logic.
- Update version metadata, diagnostic labels, build packaging and regression expectations.
- Structural checks, automated response regression tests and compilation passed. In-game functionality confirmed by the maintainer on December 14, 2026.

## v1.1.1 — MSGA 1.21 compatibility and customization

- Updated dependency compatibility to MSGA 1.21.x.
- Expanded the in-game item set to 28 custom definitions and 26 SOCOM LL3 offers, preserving existing item IDs.
- Retired the obsolete custom 7.25-inch barrel asset; its existing ID now references the MSGA 178mm asset. Added the SOCOM 114mm counterpart.
- Added six SOCOM 4-inch and 6-inch handguard variants in Black, FDE and JW4 Grey; added the two Chevron variants and standardized SBS/Chevron names to 6.5 inches.
- Updated SOCOM donor-relative virtual item balance and 12-/17-round magazine labels and capacities.
- Adopted donor-style localization with SOCOM appended to full names and purple SOCOM inventory backgrounds.
- Expanded standard/SOCOM receiver, magazine and attachment compatibility.
- Corrected the 4-inch bottom mount and inherited live Chevron filters across 16 short handguards while retaining existing rail filters.
- Added configurable, fail-safe client-facing conflict relaxation for selected GEN-12 pairings involving SOCOM items; preserved authoritative server conflicts and upstream files.
- Added standalone response regression tests, a runtime audit and independent loopback HTTP verification.

**Validation:** Revision C passed in-game testing. Revision D1 compiled, loaded, passed the runtime and HTTP checks (30 lists unchanged; 27 entries removed), and passed the in-game weapon builder test. Saved-preset persistence, client-side AI isolation and Fika synchronization remain unconfirmed separately.

## v1.1.0 — GEN-12 expansion and balance

- Added the custom PDW barrel and standard/SOCOM SBS7 handguard variants.
- Added the Genesis-12 Suppressor and revised virtual item balance.
- Preserved established IDs and SOCOM LL3 trader availability.
- Cleaned localization and release packaging.
