using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public static class GenClusterPlantReproduction
{
	public static void TryGetRandomClusterSpawnCell(ThingDef_ClusterPlant plantDef, int newDesiredClusterSize, bool checkTemperature, Map map, out IntVec3 spawnCell)
	{
		spawnCell = IntVec3.Invalid;
		if (!CellFinderLoose.TryGetRandomCellWith(delegate(IntVec3 cell)
		{
			if (!IsValidPositionToGrowPlant(plantDef, map, cell, checkTemperature))
			{
				return false;
			}
			return IsClusterAreaClear(plantDef, newDesiredClusterSize, map, cell) ? true : false;
		}, map, 1000, out spawnCell))
		{
			spawnCell = IntVec3.Invalid;
		}
	}

	public static ClusterPlant TryGrowCluster(Cluster cluster, bool checkTemperature = true)
	{
		if (cluster.actualSize >= cluster.desiredSize)
		{
			return null;
		}
		IntVec3 spawnCell = IntVec3.Invalid;
		TryGetRandomSpawnCellNearCluster(cluster, checkTemperature, out spawnCell);
		if (spawnCell.IsValid)
		{
			ClusterPlant obj = ThingMaker.MakeThing(cluster.plantDef) as ClusterPlant;
			GenSpawn.Spawn(obj, spawnCell, cluster.Map);
			obj.cluster = cluster;
			cluster.NotifyPlantAdded();
			if (cluster.plantDef.isSymbiosisPlant)
			{
				spawnCell.GetFirstThing(cluster.Map, cluster.plantDef.symbiosisPlantDefSource)?.Destroy();
			}
			return obj;
		}
		return null;
	}

	public static void TryGetRandomSpawnCellNearCluster(Cluster cluster, bool checkTemperature, out IntVec3 spawnCell)
	{
		spawnCell = IntVec3.Invalid;
		float maxSpawnDistance = GenRadial.RadiusOfNumCells(cluster.actualSize + 1);
		maxSpawnDistance += 2f;
		Predicate<IntVec3> validator = delegate(IntVec3 cell)
		{
			if (!cell.InHorDistOf(cluster.Position, maxSpawnDistance))
			{
				return false;
			}
			Room room = cluster.GetRoom();
			Room room2 = cell.GetRoom(cluster.Map);
			return room2 != null && room2 == room && IsValidPositionToGrowPlant(cluster.plantDef, cluster.Map, cell, checkTemperature);
		};
		if (!CellFinder.TryFindRandomCellNear(cluster.Position, cluster.Map, (int)maxSpawnDistance, validator, out spawnCell))
		{
			spawnCell = IntVec3.Invalid;
		}
	}

	public static ClusterPlant TrySpawnNewClusterAwayFrom(Cluster cluster)
	{
		IntVec3 spawnCell = IntVec3.Invalid;
		int randomInRange = cluster.plantDef.clusterSizeRange.RandomInRange;
		TryGetRandomSpawnCellAwayFromCluster(cluster, randomInRange, out spawnCell);
		if (spawnCell.IsValid)
		{
			return Cluster.SpawnNewClusterAt(cluster.Map, spawnCell, cluster.plantDef, randomInRange);
		}
		return null;
	}

	public static void TryGetRandomSpawnCellAwayFromCluster(Cluster cluster, int newDesiredClusterSize, out IntVec3 spawnCell)
	{
		spawnCell = IntVec3.Invalid;
		float exclusivityRadius = Cluster.GetExclusivityRadius(cluster.plantDef, newDesiredClusterSize);
		float newClusterMinDistance = cluster.exclusivityRadius + exclusivityRadius;
		float newClusterMaxDistance = 2f * newClusterMinDistance;
		Predicate<IntVec3> validator = delegate(IntVec3 cell)
		{
			if (cell.InHorDistOf(cluster.Position, newClusterMinDistance))
			{
				return false;
			}
			if (!cell.InHorDistOf(cluster.Position, newClusterMaxDistance))
			{
				return false;
			}
			if (cell.GetRoom(cluster.Map) != cluster.GetRoom())
			{
				return false;
			}
			if (!IsValidPositionToGrowPlant(cluster.plantDef, cluster.Map, cell))
			{
				return false;
			}
			return IsClusterAreaClear(cluster.plantDef, newDesiredClusterSize, cluster.Map, cell) ? true : false;
		};
		if (!CellFinder.TryFindRandomCellNear(cluster.Position, cluster.Map, (int)newClusterMaxDistance, validator, out spawnCell))
		{
			spawnCell = IntVec3.Invalid;
		}
	}

	public static bool IsClusterAreaClear(ThingDef_ClusterPlant plantDef, int newDesiredClusterSize, Map map, IntVec3 position)
	{
		float exclusivityRadius = Cluster.GetExclusivityRadius(plantDef, newDesiredClusterSize);
		foreach (Thing item in map.listerThings.ThingsOfDef(ThingDefOfLocal.Cluster))
		{
			Cluster cluster = item as Cluster;
			if (cluster.plantDef == plantDef && cluster.Position.InHorDistOf(position, cluster.exclusivityRadius + exclusivityRadius))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsValidPositionToGrowPlant(ThingDef_ClusterPlant plantDef, Map map, IntVec3 position, bool checkTemperature = true)
	{
		if (!position.InBounds(map))
		{
			return false;
		}
		if (plantDef.isSymbiosisPlant)
		{
			if (position.GetFirstThing(map, plantDef.symbiosisPlantDefSource) != null)
			{
				return true;
			}
			return false;
		}
		if (position.GetEdifice(map) != null || position.GetCover(map) != null)
		{
			return false;
		}
		if (!ClusterPlant.CanTerrainSupportPlantAt(plantDef, map, position))
		{
			return false;
		}
		if (checkTemperature && !ClusterPlant.IsTemperatureConditionOkAt(plantDef, map, position))
		{
			return false;
		}
		if (!ClusterPlant.IsLightConditionOkAt(plantDef, map, position))
		{
			return false;
		}
		Thing thing = map.thingGrid.ThingAt(position, ThingCategory.Plant);
		if (thing != null && !(thing is Cluster))
		{
			return false;
		}
		List<Thing> list = map.thingGrid.ThingsListAt(position);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing2 = list[i];
			if (!(thing2 is Cluster))
			{
				if (thing2.def.BlocksPlanting())
				{
					return false;
				}
				if (thing2.def.category == ThingCategory.Plant || thing2.def.category == ThingCategory.Item || thing2.def.category == ThingCategory.Pawn)
				{
					return false;
				}
			}
		}
		if (!PlantUtility.SnowAllowsPlanting(position, map))
		{
			return false;
		}
		return true;
	}

	public static ClusterPlant TrySpawnNewSymbiosisCluster(Cluster cluster)
	{
		if (cluster.symbiosisCluster == null)
		{
			foreach (IntVec3 item in GenRadial.RadialCellsAround(cluster.Position, cluster.plantDef.clusterSpawnRadius, useCenter: false).InRandomOrder())
			{
				if (item.InBounds(cluster.Map) && item.GetFirstThing(cluster.Map, cluster.plantDef) is ClusterPlant clusterPlant)
				{
					clusterPlant.Destroy();
					ClusterPlant clusterPlant2 = Cluster.SpawnNewClusterAt(cluster.Map, item, cluster.plantDef.symbiosisPlantDefEvolution, cluster.plantDef.symbiosisPlantDefEvolution.clusterSizeRange.RandomInRange);
					cluster.NotifySymbiosisClusterAdded(clusterPlant2.cluster);
					return clusterPlant2;
				}
			}
		}
		return null;
	}
}


