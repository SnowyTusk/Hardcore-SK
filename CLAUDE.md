# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Hardcore SK (HSK) is a large RimWorld modpack (~182 mods). The active development branch is `rw-1.6-port`, which ports HSK from RimWorld 1.5 to 1.6. The original `master` branch targets 1.5. The `development` branch is the upstream 1.5 work-in-progress.

## Repository Layout

The repo is designed to be cloned **into the RimWorld game root folder** (see `Using_Whole_Repo_In_Game_Root.md`). `.gitignore` excludes all vanilla game files, so only the mod files are tracked.

| Path | Purpose |
|------|---------|
| `Mods/` | All 182 mods (bundled and third-party) |
| `Mods/Core_SK/` | The central HSK mod — main DLC, events, AI hooks |
| `Mods/Skynet_SK/` | SkyAI enemy AI system (`SkyAI.dll`) |
| `Mods/Core_SK_*/` | Sub-mods bundled with Core_SK (DeepStorage, ExpandedRoofing, FertileFields, MendAndRecycle, Rimfridge) |
| `Config/` | Pre-configured game settings to copy into the game config folder |
| `CharacterEditor/` | Character editor presets |
| `ModsConfig.xml` | Canonical mod load order (153 active mods) |
| `.port-work/` | 1.6 port working area: decompiled C# source, build logs, RW 1.6 API reference files |
| `.port-backups/` | Snapshot of mods before port changes were applied |

## Building the C# Assemblies

No C# source is committed directly to `Mods/`. Source lives in `.port-work/decompiled/` — this was decompiled from the original DLLs and then adapted for 1.6.

The `.classic.csproj` files target .NET Framework 4.8, but VS ships only with 4.7.2 reference assemblies. The NuGet net4.8 package is already in `.port-work/packages/`. Pass `FrameworkPathOverride` at build time:

```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
$fw = "$PSScriptRoot\.port-work\packages\Microsoft.NETFramework.ReferenceAssemblies.net48.1.0.3\build\.NETFramework\v4.8"

# Build Core_SK first
& $msbuild .port-work\decompiled\Core_SK\Core_SK.classic.csproj /p:Configuration=Release /nologo "/p:FrameworkPathOverride=$fw"

# Build SkyAI (depends on Core_SK output)
& $msbuild .port-work\decompiled\SkyAI\SkyAI.classic.csproj  /p:Configuration=Release /nologo "/p:FrameworkPathOverride=$fw"

# Deploy
Copy-Item .port-work\decompiled\Core_SK\bin\Release\Core_SK.dll Mods\Core_SK\Assemblies\Core_SK.dll
Copy-Item .port-work\decompiled\SkyAI\bin\Release\SkyAI.dll     Mods\Core_SK\Assemblies\SkyAI.dll
```

**Reference paths in the `.classic.csproj` files** point to `D:\SteamLibrary\steamapps\common\RimWorld\` and local mod assemblies. If your Steam path differs, update the `<HintPath>` entries.

## Testing

There is no test suite. Validation is done by launching RimWorld and reading `%APPDATA%\..\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Player.log`. Load errors appear at the top; check for `Exception`, `TypeLoadException`, `MissingFieldException`, and `XmlException` lines.

## RimWorld 1.6 Port Status

Read `PORTING_1.6.md` for the full picture. Short summary of active blockers:

- **Core_SK.dll**: Multiple `TypeLoadException` / `MissingMemberException` due to 1.6 API removals — source fixes live in `.port-work/decompiled/Core_SK/`.
- **SkyAI.dll**: Blocked on `Verse.AI.PathFinderCostTuning` removal; must be rebuilt, not just excluded (removing it breaks `SkyMind.*` XML class references).
- **`soundAmbient`**: Needs conversion to the 1.6 ambient sound comp — not yet done.
- **`wildness`**: Must move from `RaceProperties.wildness` field to `statBases/Wildness` XML and `StatDef` — C# references also need updating.
- **Ctrl F / TD Find Lib**: Blocked on a 1.6-compatible TD Find Lib release.

Key RimWorld 1.6 API changes already tracked in `.port-work/rw16_api*` reference files:

| Removed / changed | Replacement |
|---|---|
| `WorldGrid.tiles` (List) | `WorldGrid` now exposes `TileAt(int)` / indexer |
| `Tile.biome` | `SurfaceTile.biome` (via new world tile types) |
| `ThingOwner.ThingOwnerTick/TickRare` | Removed; call manually or via comp |
| `AreaManager.SnowClear` | Removed |
| `SkyOverlay.OverlayColor` | Removed |
| `WeatherManager.growthSeasonMemory` | Removed |
| `RaceProperties.wildness` | `statBases/Wildness` + `StatDef` lookup |
| `ActiveDropPodInfo` | `ActiveTransporterInfo` |
| `TransportPodsArrivalActionUtility` | Reorganised into new classes |

## Mod Structure Conventions

Each mod folder follows standard RimWorld layout:

```
ModName/
  About/About.xml          # packageId, supportedVersions, dependencies
  LoadFolders.xml          # version-gated folder loading (v1.5, v1.6, etc.)
  Assemblies/              # compiled DLLs
  AssembliesCompat/        # DLLs loaded only on older RW versions (bypass via LoadFolders)
  Defs/                    # XML definitions
  Patches/                 # PatchOperation XML applied to other mods
  Royalty/ Ideology/ Biotech/ Anomaly/   # DLC-specific content
  Languages/               # Keyed strings and DefInjected translations
  Textures/ Sounds/ Resources/
  HSK                      # empty sentinel file — marks this mod as part of the HSK bundle
```

`LoadFolders.xml` controls which folders are loaded per game version. When adding 1.6 support to a mod, add a `<v1.6>` block mirroring the `<v1.5>` block (already done for all mods by the initial port pass).

`AssembliesCompat/` is used to ship 1.5-only DLLs that would break on 1.6 — they are excluded via `LoadFolders.xml` for the 1.6 path.

## Gitattributes / Export Script

`update_gitattribute.py` reads `ModsConfig.xml` and marks mods **not** in the active list as `export-ignore` in `.gitattributes`. Run it after changing the mod list:

```powershell
python update_gitattribute.py
```

The `HSK` sentinel file inside each mod folder is what the script uses to identify HSK-managed mods.

## Local Mods and the Game Root Workflow

If you clone the repo into the RimWorld game root, use `.git/info/exclude` (not `.gitignore`) to hide local-only mods and your real `Config/ModsConfig.xml`. See `Using_Whole_Repo_In_Game_Root.md` for an example exclude file.
