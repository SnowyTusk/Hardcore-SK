# RimWorld 1.6 Port Notes

Branch: `rw-1.6-port`, based on `development`.

## Mechanical changes already applied

- Added `1.6` to mod `supportedVersions` blocks that already supported `1.5`.
- Added `v1.6` sections to `LoadFolders.xml` files by copying the existing `v1.5` sections.
- Renamed simple RimWorld 1.6 XML fields:
  - `causesNeed` -> `chemicalNeed`
  - `holdSnow` -> `holdSnowOrSand`
  - `hideAtSnowDepth` -> `hideAtSnowOrSandDepth`

## Still requires real porting

These are intentionally not changed by blind replacement because they need structural edits or mod-specific validation:

- `soundAmbient` needs conversion to the 1.6 ambient sound comp.
- `wildness` needs conversion to `statBases/Wildness`.
- `placingDraggableDimensions` needs conversion to the 1.6 draw style model. The first pass removed these tags as a temporary load fallback, but `Core_SK`/patched code still references the removed field at runtime.
- DLL mods must be replaced with 1.6 builds or rebuilt against RimWorld 1.6 assemblies.

## Local load test notes

RimWorld tested version: `1.6.4633 rev1261`.

Updated from upstream 1.6 releases/branches:

- `Harmony`: GitHub release `v2.4.2.0`.
- `Humanoid Alien Races`: GitHub tag `1.6.0`.
- `Combat Extended`: GitHub release `v1.6.7.2.0` / mod version `16.7.2.0`.
- `HugsLib`: GitHub release `v12.0.0`.
- `Prepatcher`: GitHub tag `rw1.6`.
- `Fishery`: `localavaster/Fishery` branch `rimworld-1.6`.
- `Performance Fish`: `localavaster/Performance-Fish` branch `rimworld-1.6`.

Still temporarily removed from the active mod list:

- `uuugggg.tdfindlib`
- `odeum.wmbp`
- `m00nl1ght.unofficialupdates.preparelanding`

Current major blockers from `Player.log` after upstream updates:

- `Core_SK.dll` has `TypeLoadException` failures around removed/changed 1.6 APIs such as `RimWorld.ActiveDropPodInfo`.
- `Core_SK`/patched code still triggers `Verse.BuildableDef.placingDraggableDimensions` missing-field errors even after XML tags are removed.
- `SkyAI.dll` is not usable as-is on 1.6 due to `Verse.AI.PathFinderCostTuning`; disabling it causes missing `SkyMind.*` XML classes, so it needs a real rebuild rather than removal.
- `Ctrl_F` requires `TD Find Lib`; `TD Find Lib` only had an obvious 1.5 GitHub release during this pass, so both need a compatible 1.6 path.
- `RPG Inventory` has `.dds` texture load failures because several BC7 textures are not sized to multiples of 4.
- No C# source projects for `Core_SK`, `SkyAI`, `CombatExtended`, `ArmorRacks`, or `RocketMan` are present in this repository snapshot.

## Suggested next pass

1. Start RimWorld 1.6 with the generated `v1.6` metadata and capture `Player.log`.
2. Replace core library mods first: Harmony, AlienRaces, HugsLib/Prepatcher, Combat Extended, RocketMan/Performance Fish.
3. Fix XML load errors from the top of the log before gameplay testing.
4. Enable mods in groups and keep each group green before moving on.
