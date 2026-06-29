# RimWorld 1.6 Port Notes

Branch: `rw-1.6-port`, based on `development`.

## Mechanical changes applied

- Added `1.6` to mod `supportedVersions` blocks that already supported `1.5`.
- Added `v1.6` sections to `LoadFolders.xml` files by copying the existing `v1.5` sections.
- Renamed RimWorld 1.6 XML fields:
  - `causesNeed` → `chemicalNeed`
  - `holdSnow` → `holdSnowOrSand`
  - `hideAtSnowDepth` → `hideAtSnowOrSandDepth`
  - `wildness` (inside `<race>`) → `<Wildness>` inside `<statBases>`
- Converted `<building><soundAmbient>` to `<CompProperties_AmbientSound>` in comps.
- `<placingDraggableDimensions>` removed/commented out from affected Defs. NOTE: the more critical issue was in `BadHygiene.dll` which wrote to this field at runtime (see binary patch entry below).
- `Core_SK.dll` and `SkyAI.dll` rebuilt against RimWorld 1.6 assemblies.
- `Core_SK`: `CompBetterRottable_Patch` — renamed `"Tick"` to `"TickInterval"` (RimWorld 1.6 renamed `CompRottable.Tick(int)` to `TickInterval`); this was causing `PatchAll()` to throw, blocking all Core_SK Harmony patches.
- `Core_SK`: `CompBetterRottable_Patch::Postfix` — replaced decompiler artifact `[HarmonyPatch(/*Could not decode attribute arguments.*/)]` with `[HarmonyPatch(typeof(CompRottable), "TicksUntilRotAtCurrentTemp", MethodType.Getter)]`; the original attribute constructor was `(Type, String, MethodType)` and the `ref int __result` Postfix signature confirmed `TicksUntilRotAtCurrentTemp` (the only int-returning property getter on `CompRottable`).
- `SkyAI`: added `<EmbeddedResource>` entry for `SkyAI.Properties.Resources.resx` to `SkyAI.classic.csproj` with explicit `<LogicalName>SkyAI.Properties.Resources.resources</LogicalName>`; without it the rebuild produced a DLL with no embedded resources, causing `MissingManifestResourceException` at runtime.
- `Map Preview`: updated `1.5/Assemblies/LunarLoader.dll` to the 1.6 version; old 1.5 loader was incompatible with the 1.6 component DLLs already in `1.5/Lunar/Components/`, causing "file is damaged or incomplete".
- `Rimefeller_SK`: `BuildingsB_Refining.xml` — replaced removed `Rimefeller.CompRefineryPolymer` with `CompRefineryNeutro` (PolymerRefiner now produces Neutroamine; temporary fix pending investigation of 1.6 Rimefeller Polymer equivalent).
- `Core_SK`: `Buildings_Furniture.xml` — removed `<blueprintClass>Blueprint_Bookcase</blueprintClass>` (class removed from RimWorld 1.6; default `Blueprint_Build` is used).
- `Rimatomics_SK`: fixed unclosed `<building>` XML tag in `Buildings_G_HSK.xml` (broke entire file parse).
- `Core_SK` 16 Harmony patch source files: fixed ILSpy-decompiled `[HarmonyPatch(/*Could not decode attribute arguments.*/)]` artifacts — replaced with explicit `[HarmonyPatch(typeof(T), "MethodName", MethodType.Getter)]` forms confirmed via reflection on 1.6 Assembly-CSharp.dll. Affects: HarmonyPatches_Plant (3 patches), MethadonePatch, Patch_CompDeepScanner_DoFind, Patch_CompGlower_ShouldBeLitNow, Patch_CompPower, Patch_DeepResourceGrid_GetCellExtraColor, Patch_Hediff_Injury_PainOffset, Patch_MainMenuDrawer_DoTranslationInfoRect, Patch_MentalState_SocialFighting_ShouldStop, Patch_TickManager_TickRateMultiplier, Rimatomic_RemoveWarning, SkillDecayPatch, WorkTableOutdoors_Applies_Patch, WorkTableOutdoors_ExplanationPart_Patch, WorkTableOutdoors_TransformValue_Patch.
- `Rimatomics_SK Buildings_G_HSK.xml`: moved `<interactionCellOffset>` from inside `<building>` block to ThingDef root level (`BuildingProperties.interactionCellOffset` was removed in 1.6; the field now lives on `ThingDef` directly).
- `Rimatomics_SK Buildings_G_HSK.xml`: moved `<terrainAffordanceNeeded>`, `<designationCategory>`, `<researchPrerequisites>`, `<constructionSkillPrerequisite>` from inside `<building>` to ThingDef root level (all four moved from `BuildingProperties` to `ThingDef` in 1.6).
- Map Preview: updated all 5 `.lfc` hash files in `1.5/Lunar/Components/` to match the 1.6-era DLLs already present there (MD5 mismatch caused "file is damaged or incomplete" from LunarLoader).
- `Armor Racks` old 1.5 assembly bypassed for 1.6 via `LoadFolders.xml`.
- `World Beautification Project` assembly bypassed for 1.6 (textures-only path).
- `Prepare Landing` assembly bypassed for 1.6 (`LoadFolders.xml`).
- `TD Find Lib` assembly load suppressed for 1.6 (Ctrl F also disabled).
- `RPG Inventory` `.dds` textures fixed to BC7-compatible dimensions.
- `Core_SK` `HarmonyPatches_Plant.cs`: fixed `PlantUtility.GrowthSeasonNow` ambiguous match — RimWorld 1.6 changed the overload from `(IntVec3, Map, bool forSowing)` to `(IntVec3, Map, ThingDef)`; added parameter type list to `[HarmonyPatch]` attribute and updated Prefix signature + zone-lookup logic accordingly. Same fix applied to `GameCondition_Drought.cs`.
- `Dubs Mint Menus`: 1.5 DLL bypassed for 1.6 (`LoadFolders.xml` + empty `1.6/Assemblies/`) — `GizmoGridDrawer` target method removed in 1.6.
- `MoonLight SK`: 1.5 DLL bypassed for 1.6 — `QueueLongEvent` 6→7 param change.
- `Non uno Pinata`: 1.5 DLL bypassed for 1.6 — `Widgets.ThingIcon` signature change.
- `Core_SK/AssembliesCompat/UniversalFermenter_SK.dll`: moved from `Assemblies/` — `Listing_Standard.Label(string,float,string)` removed in 1.6 (now `Label(string,float,Nullable<TipSignal>)`); cctor was throwing TypeInitializationException blocking all Harmony patches.
- `RatkinRaceHSK TraderKinds_Caravan_Ratkin.xml`: replaced `<li Class="NewRatkin.StockGenerator_Mercenary">` with `StockGenerator_BuyExpensiveSimple` — vtable slot 6 invalid in 1.6 StockGenerator base class was causing TypeLoadException that failed the entire XML file load.
- `Core_SK_ExpandedRoofing`: updated `ExpandedRoofing.dll` to 1.6-compatible version from emipa606's fork (fixes transpiler invalid IL on `JobGiver_Work.TryIssueJobPackage` and LINQ sequence failures in HarmonyPatches cctor).
- `Core_SK_DeepStorage`: updated `LWM.DeepStorage.dll` to 1.6-compatible version from SP4RTAN's fork (fixes transpiler invalid IL on `GenThing.ItemCenterAt`).

## Building the C# assemblies

The `.classic.csproj` files require net4.8 reference assemblies. Since VS installs only reference .NET Framework 4.7.2, pass `FrameworkPathOverride` explicitly:

```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
$fw = "C:\Programming\Projects\Forks\Hardcore-SK\.port-work\packages\Microsoft.NETFramework.ReferenceAssemblies.net48.1.0.3\build\.NETFramework\v4.8"

# Build Core_SK first
& $msbuild .port-work\decompiled\Core_SK\Core_SK.classic.csproj /p:Configuration=Release /nologo "/p:FrameworkPathOverride=$fw"

# Then SkyAI (depends on the Core_SK.dll output)
& $msbuild .port-work\decompiled\SkyAI\SkyAI.classic.csproj  /p:Configuration=Release /nologo "/p:FrameworkPathOverride=$fw"

# Deploy
Copy-Item .port-work\decompiled\Core_SK\bin\Release\Core_SK.dll Mods\Core_SK\Assemblies\Core_SK.dll
Copy-Item .port-work\decompiled\SkyAI\bin\Release\SkyAI.dll     Mods\Core_SK\Assemblies\SkyAI.dll
```

## Upstream 1.6 replacements

- `Harmony`: GitHub release `v2.4.2.0`.
- `Humanoid Alien Races`: GitHub tag `1.6.0`.
- `Combat Extended`: GitHub release `v1.6.7.2.0` / mod version `16.7.2.0`.
- `HugsLib`: GitHub release `v12.0.0`.
- `Prepatcher`: GitHub tag `rw1.6`.
- `Fishery`: `localavaster/Fishery` branch `rimworld-1.6`.
- `Performance Fish`: `localavaster/Performance-Fish` branch `rimworld-1.6`.
- `Camera+`: `pardeike/CameraPlus` master `1.6/Assemblies/` (CameraPlus.dll + CrossPromotion.dll).
- `Common Sense`: `catgirlfighter/RimWorld_CommonSense` master `1.6/Assemblies/CommonSense.dll`.
- `Allow Tool`: `UnlimitedHugs/RimworldAllowTool` master `v1.6/Assemblies/AllowTool.dll` (placed in both root and `v1.5/` because LoadFolders loads both on 1.6).
- `Simple Sidearms SK`: `PeteTimesSix/SimpleSidearms` master `v1.6/Assemblies/SimpleSidearms.dll`.
- `Hospitality`: `OrionFive/Hospitality` master `1.6/Assemblies/` (Hospitality.dll + 0MultiplayerAPI.dll).
- `Map Preview`: `m00nl1ght-dev/MapPreview` main `1.6/Assemblies/LunarLoader.dll` + `1.6/Lunar/Components/` (5 DLLs).
- `Rimefeller SK`: `Dubwise56/Rimefeller` master `1.6/Assemblies/Rimefeller.dll`.
- `Animals Logic`: `quicksilverfox/RimworldMods` `AnimalsLogic/1.6/Assemblies/AnimalsLogic.dll` → placed in `1.6/Assemblies/` (new dir, no LoadFolders.xml).
- `PickUpAndHaul`: `pkp24/PickupAndHaul` main `1.6/Assemblies/PickUpAndHaul.dll` → placed in `1.6/Assemblies/` (new dir).
- `Need Bar Overflow`: `AmCh-Q/RimWorldMod_NeedBarOverflow` release v1.4.7 `1.6/Assemblies/Need Bar Overflow.dll` → placed in `1.6/Assemblies/` (new dir).
- `Animal Controls`: `TheLoneTec/RimWorld_AnimalControls` master `1.6/Assemblies/AnimalControls.dll` → placed in `1.6/Assemblies/` (new dir).
- `What's that mod`: `Epicguru/WhatsThatMod` master `1.6/Assemblies/` (WhatsThatMod.dll + 0ColourPicker16.dll) → placed in `1.6/Assemblies/` (new dir).
- `WikiRim` (HelpTab): `emipa606/WikiRim` main `1.6/Assemblies/HelpTab.dll` → placed in `1.6/Assemblies/` (new dir).
- `ArchitectSense.dll` (Core_SK bundled): moved to `AssembliesCompat/` — QueueLongEvent signature changed 6→7 params in 1.6; building category organization disabled on 1.6.
- `Rainbeau's Archipelagos.dll` (Core_SK bundled): moved to `AssembliesCompat/` — patches `GenStep_Terrain.TerrainFrom` which was removed in 1.6; archipelago biome map generation disabled on 1.6 (defs still load).
- `AnimalControls 1.6`: moved to `AssembliesCompat/` — `DefGenerator.GenerateImpliedDefs_PreResolve` NullRef crashes the game; XML-only mode (defs/patches load, no C# behavior).
- `Dubs Bad Hygiene BadHygiene.dll`: binary-patched — removed `stfld BuildableDef.placingDraggableDimensions` in `Harmony_TerrainPostLoad::Prefix` (field removed in 1.6); was causing ~700 terrain def load failures (all floors, natural terrain, water, roads).

## Bypassed for 1.6 (DLL not loaded; feature unavailable)

- `MyLittlePlanet`: `PlanetShapeGenerator` removed in 1.6; `Assemblies/` → `AssembliesCompat/` + `LoadFolders.xml`.
- `RimThemesLite`: custom Skyarkhangel fork, no 1.6 release; `Assemblies/` → `AssembliesCompat/` + `LoadFolders.xml`.
- `Rocketman`: no 1.6 GitHub release; `LoadFolders.xml` `<v1.6>` now points to new empty `1.6/` folder.
- `While Your Up - PUAH+`: references removed `HaulAIUtility.HaulToStorageJob`; created empty `1.6/Assemblies/` dir.
- `TakeItToStorage-jc-port`: transpiler incompatibility with 1.6 IL; created empty `1.6/Assemblies/` dir.
- `ArchitectSense.dll` (Core_SK bundled): `AssembliesCompat/` — building panel organization lost on 1.6.
- `Rainbeau's Archipelagos.dll` (Core_SK bundled): `AssembliesCompat/` — archipelago worldgen patches disabled on 1.6.
- `AnimalControls 1.6 Assemblies`: `AssembliesCompat/` — C# behavior disabled; XML content still loads.

## Still removed from the active mod list

- `uuugggg.tdfindlib` (TD Find Lib) + `Ctrl F` — needs a 1.6-compatible release.
- `odeum.wmbp` (Weapon Modularisation)
- `m00nl1ght.unofficialupdates.preparelanding` — assembly bypassed; XML-only features still load.

## Tested RimWorld version

`1.6.4850 rev646`

## Known remaining issues / next steps

- `Skynet.dll` (`Mods/Skynet_SK/Assemblies/`, 147 KB) is unchanged from 1.5. Binary inspection shows it does not reference removed APIs (`PathFinderCostTuning`, `WorldGrid.tiles`, `ThingOwnerTick`), so it is likely compatible. Verify at runtime.
- `Ctrl F` / `TD Find Lib`: re-enable once a 1.6-compatible TD Find Lib release is available.
- `RimThemesLite`: needs rebuild with 1.6 assemblies (Skyarkhangel custom fork, no public source); UI themes disabled.
- `Rocketman`: needs a 1.6 Steam Workshop release; performance optimization disabled.
- `While Your Up - PUAH+` / `TakeItToStorage`: need 1.6-compatible releases.
- `NewRatkin.StockGenerator_Mercenary`: vtable slot 6 invalid — XML workaround applied (StockGenerator_BuyExpensiveSimple substituted), but NewRatkin.dll itself still has broken vtable. Ratkin "free company" caravan won't generate mercenary pawns. Full fix needs NewRatkin.dll recompile.
- `RWLayout` `SettingsUI.xml`: `ElementPrototype[]` missing parameterless constructor — cosmetic (mod settings UI); gameplay unaffected.
- `Rimefeller PolymerRefiner`: needs investigation — `CompRefineryPolymer` was removed in 1.6 Rimefeller; the building currently produces Neutroamine as a stopgap. Find what replaced Polymers in upstream 1.6 Rimefeller XML.
- `DaysWorthOfFoodCalculator`: null method for `ChJees.Androids` and `com.skyarkhangel.skynet` — Android mod and Skynet patches for DaysWorthOfFoodCalculator fail because target methods changed in 1.6. Investigate.
- `UniversalFermenter_SK.dll`: moved to AssembliesCompat — fermentation Harmony patches don't apply on 1.6; investigate 1.6-compatible `Listing_Standard.Label` call.
- `Dubs Mint Menus` / `MoonLight SK` / `Non uno Pinata`: DLLs bypassed for 1.6; check for 1.6-compatible upstream releases.
- `Core_SK_ExpandedRoofing` / `Core_SK_DeepStorage`: need user to download 1.6-compatible DLLs (see mechanical changes section for sources); pending verification at runtime.
- `Core_SK`: `Patch_StorytellerUtility_DefaultThreatPointsNow` — `PointsFactorForColonyMutantsCurve` renamed to `PointsFactorForColonySubhumanCurve` in 1.6; `AccessTools.Field` returned null causing `ArgumentNullException` in Harmony `Is()`. Fixed field lookup to use new name.
- Run the game and capture `Player.log` to verify remaining errors after all DLL and XML updates.
