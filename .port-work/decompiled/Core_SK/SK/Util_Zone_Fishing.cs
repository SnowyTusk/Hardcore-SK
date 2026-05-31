using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public static class Util_Zone_Fishing
{
	public const int minCellsToSpawnFish = 25;

	public static bool IsAquaticTerrain(Map map, IntVec3 position)
	{
		if (TerrainCheck.IsAquaticTerrain(position, map) || TerrainCheck.IsFrozenIce(position, map))
		{
			return true;
		}
		return false;
	}

	public static void UpdateZoneProperties(Map map, List<IntVec3> aquaticCells, ref int oceanCellsCount, ref int riverCellsCount, ref int marshCellsCount, ref bool isAffectedByBiome, ref bool isAffectedByToxicFallout, ref bool isAffectedByBadTemperature, ref int maxFishStock)
	{
		map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout);
		map.GameConditionManager.ConditionIsActive(GameConditionDefOf.VolcanicWinter);
		bool zoneIsOutdoor = false;
		bool zoneIsUnroofed = false;
		oceanCellsCount = 0;
		riverCellsCount = 0;
		marshCellsCount = 0;
		isAffectedByBiome = false;
		isAffectedByToxicFallout = false;
		isAffectedByBadTemperature = false;
		UpdateViableCells(map, aquaticCells, ref oceanCellsCount, ref riverCellsCount, ref marshCellsCount, ref zoneIsOutdoor, ref zoneIsUnroofed);
		UpdateAffectionIndicators(map, zoneIsOutdoor, zoneIsUnroofed, ref isAffectedByBiome, ref isAffectedByToxicFallout, ref isAffectedByBadTemperature);
		UpdateMaxFishStock(map, oceanCellsCount + riverCellsCount + marshCellsCount, isAffectedByBiome, isAffectedByToxicFallout, isAffectedByBadTemperature, ref maxFishStock);
	}

	public static void UpdateViableCells(Map map, List<IntVec3> aquaticCells, ref int oceanCellsCount, ref int riverCellsCount, ref int marshCellsCount, ref bool zoneIsOutdoor, ref bool zoneIsUnroofed)
	{
		bool flag = map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout);
		foreach (IntVec3 aquaticCell in aquaticCells)
		{
			if (aquaticCell.UsesOutdoorTemperature(map))
			{
				zoneIsOutdoor = true;
			}
			if (!aquaticCell.Roofed(map))
			{
				zoneIsUnroofed = true;
				if (flag)
				{
					continue;
				}
			}
			map.terrainGrid.TerrainAt(aquaticCell);
			if (TerrainCheck.IsWaterOcean(aquaticCell, map))
			{
				oceanCellsCount++;
			}
			else if (TerrainCheck.IsMud(aquaticCell, map))
			{
				marshCellsCount++;
			}
			else if (TerrainCheck.IsWaterNotOceanNotMud(aquaticCell, map))
			{
				riverCellsCount++;
			}
			else if (TerrainCheck.IsFrozenIce(aquaticCell, map))
			{
				riverCellsCount++;
			}
		}
	}

	public static void UpdateAffectionIndicators(Map map, bool zoneIsOutdoor, bool zoneIsUnroofed, ref bool isAffectedByBiome, ref bool isAffectedByToxicFallout, ref bool isAffectedByBadTemperature)
	{
		if (GetBiomeMaxFishStockFactor(map) < 1f)
		{
			isAffectedByBiome = true;
		}
		if (zoneIsUnroofed && map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout))
		{
			isAffectedByToxicFallout = true;
		}
		if (zoneIsOutdoor && map.gameConditionManager.ConditionIsActive(GameConditionDefOf.VolcanicWinter))
		{
			isAffectedByBadTemperature = true;
		}
	}

	public static void UpdateMaxFishStock(Map map, int viableCellsCount, bool isAffectedByBiome, bool isAffectedByToxicFallout, bool isAffectedByBadTemperature, ref int maxFishStock)
	{
		float num = 1f;
		float num2 = 1f;
		if ((float)viableCellsCount < 25f)
		{
			maxFishStock = 0;
			return;
		}
		num2 = GetBiomeMaxFishStockFactor(map);
		if (isAffectedByToxicFallout)
		{
			num -= 0.25f;
		}
		if (isAffectedByBadTemperature)
		{
			num -= 0.25f;
		}
		float f = (float)viableCellsCount / 25f * num2 * num;
		maxFishStock = Mathf.RoundToInt(f);
	}

	public static void UpdateFishSpawnRateFactor(Map map, int oceanCellsCount, int riverCellsCount, int marshCellsCount, bool isAffectedByToxicFallout, bool isAffectedByBadTemperature, ref float spawnRateFactor)
	{
		spawnRateFactor = 0f;
		int num = oceanCellsCount + riverCellsCount + marshCellsCount;
		if (num != 0)
		{
			float biomeFishSpawnRateFactor = GetBiomeFishSpawnRateFactor(map);
			float num2 = (float)num / ((float)oceanCellsCount * 1f + (float)riverCellsCount * 0.75f + (float)marshCellsCount * 0.5f);
			float num3 = 1f;
			if (isAffectedByBadTemperature && map.gameConditionManager.ConditionIsActive(GameConditionDefOf.VolcanicWinter))
			{
				num3 += 0.5f;
			}
			spawnRateFactor = biomeFishSpawnRateFactor * num2 * num3;
		}
	}

	public static float GetBiomeMaxFishStockFactor(Map map)
	{
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.IceSheet || map.TileInfo.PrimaryBiome == BiomeDefOf.SeaIce)
		{
			return 1f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.BorealForest)
		{
			return 0.9f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.Tundra || map.TileInfo.PrimaryBiome == BiomeDefOfLocal.AridShrubland)
		{
			return 0.8f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.Desert)
		{
			return 0.6f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDef.Named("ExtremeDesert"))
		{
			return 0.5f;
		}
		return Mathf.Clamp(map.TileInfo.PrimaryBiome.animalDensity * 0.7f, 0.5f, 1f);
	}

	public static float GetBiomeFishSpawnRateFactor(Map map)
	{
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.BorealForest)
		{
			return 0.4f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.IceSheet || map.TileInfo.PrimaryBiome == BiomeDefOf.SeaIce)
		{
			return 0.5f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.Tundra || map.TileInfo.PrimaryBiome == BiomeDefOfLocal.AridShrubland)
		{
			return 0.6f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDefOf.Desert)
		{
			return 0.8f;
		}
		if (map.TileInfo.PrimaryBiome == BiomeDef.Named("ExtremeDesert"))
		{
			return 0.9f;
		}
		return Mathf.Clamp(2f - map.TileInfo.PrimaryBiome.animalDensity, 0.3f, 0.8f);
	}

	public static string GetSpeciesInZoneText(Map map, int oceanCellsCount, int riverCellsCount, int marshCellsCount)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PawnKindDef_FishSpecies fishSpecies in Util_FishIndustry.GetFishSpeciesList(map.TileInfo.PrimaryBiome))
		{
			if (oceanCellsCount > 0 && fishSpecies.livesInOcean)
			{
				stringBuilder.AppendWithComma(fishSpecies.label);
			}
			else if (riverCellsCount > 0 && fishSpecies.livesInRiver)
			{
				stringBuilder.AppendWithComma(fishSpecies.label);
			}
			else if (marshCellsCount > 0 && fishSpecies.livesInMarsh)
			{
				stringBuilder.AppendWithComma(fishSpecies.label);
			}
		}
		if (stringBuilder.Length == 0)
		{
			stringBuilder.Append("none");
		}
		return stringBuilder.ToString();
	}
}


