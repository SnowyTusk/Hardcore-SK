using Verse;

namespace SK;

public static class TerrainCheck
{
	public static bool IsWater(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (!terrainDef.HasTag("Water"))
		{
			return terrainDef == TerrainDefOfLocal.Marsh;
		}
		return true;
	}

	public static bool IsSand(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		return map.terrainGrid.TerrainAt(position).HasTag("Sand");
	}

	public static bool IsIce(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		return map.terrainGrid.TerrainAt(position).HasTag("Ice");
	}

	public static bool IsFrozenIce(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		return map.terrainGrid.TerrainAt(position).HasTag("Frozen");
	}

	public static bool IsBeachOrFlooded(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (!terrainDef.HasTag("Flooded"))
		{
			return terrainDef.HasTag("Beach");
		}
		return true;
	}

	public static bool IsAquaticTerrainNotFloodedOrBeach(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (!IsWater(position, map))
		{
			return IsFrozenIce(position, map);
		}
		return true;
	}

	public static bool IsAquaticTerrainNotIce(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (!IsWater(position, map))
		{
			return IsBeachOrFlooded(position, map);
		}
		return true;
	}

	public static bool IsAquaticTerrain(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (!IsAquaticTerrainNotFloodedOrBeach(position, map))
		{
			return IsBeachOrFlooded(position, map);
		}
		return true;
	}

	public static bool IsWaterNotOcean(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (IsWater(position, map))
		{
			return !IsWaterOcean(position, map);
		}
		return false;
	}

	public static bool IsWaterNotOceanNotMud(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (IsWater(position, map) && !IsWaterOcean(position, map))
		{
			return !IsMud(position, map);
		}
		return false;
	}

	public static bool IsWaterOcean(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (terrainDef != TerrainDefOfLocal.WaterOceanShallow)
		{
			return terrainDef == TerrainDefOfLocal.WaterOceanDeep;
		}
		return true;
	}

	public static bool IsMud(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(position);
		if (terrainDef != TerrainDefOfLocal.Mud)
		{
			return terrainDef == TerrainDefOfLocal.MarshyTerrain;
		}
		return true;
	}

	public static bool IsMudAndWaterNotOcean(IntVec3 position, Map map)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		map.terrainGrid.TerrainAt(position);
		if (!IsWaterNotOcean(position, map))
		{
			return IsMud(position, map);
		}
		return true;
	}

	public static bool IsWaterWithinBounds(ThingDef def, IntVec3 position, Map map)
	{
		if (IsWaterNotOcean(position, map) && !map.thingGrid.CellContains(position, def))
		{
			return !position.CloseToEdge(map, 5);
		}
		return false;
	}

	public static bool IsLandNearWater(IntVec3 position, Map map, float radius)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(position, radius, useCenter: true))
		{
			if (item.InBounds(map) && !IsWater(item, map))
			{
				return true;
			}
		}
		return false;
	}

	public static bool NearWater(IntVec3 loc, Map map, float radius)
	{
		bool result = false;
		foreach (IntVec3 item in GenRadial.RadialCellsAround(loc, radius, useCenter: true))
		{
			if (IsWater(item, map))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool TerrainRad(IntVec3 c, Map map)
	{
		if (c.GetTerrain(map) != TerrainDefOfLocal.Crashland_Wasteland && !c.GetTerrain(map).HasTag("Water"))
		{
			return true;
		}
		return false;
	}
}


