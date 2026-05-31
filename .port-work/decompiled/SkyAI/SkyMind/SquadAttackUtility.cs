using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

public static class SquadAttackUtility
{
	public static int CountReachableAdjacentCells(SquadAttackGrid grid, Building b)
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			IntVec3 c = b.Position + GenAdj.CardinalDirections[i];
			if (c.InBounds(grid.Map) && grid.ReachableGrid[c])
			{
				num++;
			}
		}
		return num;
	}

	public static bool ShouldAttackBuilding(SquadAttackData data, Thing thing, Faction sourceFaction)
	{
		if (thing is Building building)
		{
			if (data.dest.DistanceTo(building.Position) > data.dest.DistanceTo(data.start))
			{
				return false;
			}
			if (!TrashUtility.ShouldTrashBuilding(building) || !building.def.useHitPoints || !building.def.IsEdifice() || building.def.IsFrame || (!building.def.mineable && !building.Faction.HostileTo(sourceFaction) && (building.Faction != null || !BuildingBlocksPath(building.Map, building.Position))))
			{
				return false;
			}
		}
		return true;
	}

	public static bool BuildingBlocksPath(Map map, IntVec3 c)
	{
		Building edifice = c.GetEdifice(map);
		if (edifice == null || !edifice.def.building.ai_neverTrashThis)
		{
			if (!c.Impassable(map))
			{
				return c.GetDoor(map) != null;
			}
			return true;
		}
		return false;
	}

	public static bool IsWorthAttackBuilding(SquadAttackData data, SquadAttackGrid grid, Building b, Faction sourceFaction)
	{
		if (!ShouldAttackBuilding(data, b, sourceFaction))
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"Return false: {b} {b.Position}. Bcs of ShouldAttackBuilding false.");
			}
			return false;
		}
		if (!AnyAdjacentImpassibleOnPath(b.Map, grid.AttackGrid, b.Position))
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"Return false: {b} {b.Position}. Bcs of AnyAdjacentImpassibleOnPath false.");
			}
			return false;
		}
		int num = CountReachableAdjacentCells(grid, b);
		if (num <= 0)
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"Return false: {b} {b.Position}. Bcs of CountReachableAdjacentCells false. num: {num}");
			}
			return false;
		}
		float dist;
		int num2 = PathNodesCountFromTheSidesOfBuilding(data, grid, b, sourceFaction, out dist);
		int num3 = ((b.Map.IsPlayerHome && b.Map.areaManager.Home[b.Position]) ? Mathf.RoundToInt(dist * 3f) : Mathf.RoundToInt(dist * 6f));
		if (num2 <= num3)
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"Return false: {b} {b.Position}. Bcs of PathNodesCountFromTheSidesOfBuilding false. num2: {num2}/{num3}");
			}
			return false;
		}
		if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
		{
			Log.Message($"Added building: {b} {b.Position}. Result true.");
		}
		return true;
	}

	public static bool ImpassableBuilding(IntVec3 c, Map map, Faction f)
	{
		Building firstBuilding = c.GetFirstBuilding(map);
		if (firstBuilding != null && firstBuilding != null)
		{
			if (firstBuilding.def.passability == Traversability.Impassable)
			{
				return true;
			}
			if (firstBuilding.def.IsDoor && firstBuilding.Faction != null && firstBuilding.Faction.HostileTo(f))
			{
				return true;
			}
		}
		return false;
	}

	public static List<IntVec3> OppositeSideCells(Building building, IntVec3 closestCell, int count)
	{
		List<IntVec3> list = new List<IntVec3>();
		Vector3 vector = (building.Position - closestCell).ToVector3();
		if (vector.z > 0f)
		{
			for (int i = 1; i <= count; i++)
			{
				list.Add(new IntVec3(building.Position.x, 0, building.Position.z + i));
			}
			return list;
		}
		if (vector.z < 0f)
		{
			for (int j = 1; j <= count; j++)
			{
				list.Add(new IntVec3(building.Position.x, 0, building.Position.z - j));
			}
			return list;
		}
		if (vector.x > 0f)
		{
			for (int k = 1; k <= count; k++)
			{
				list.Add(new IntVec3(building.Position.x + k, 0, building.Position.z));
			}
			return list;
		}
		if (vector.x < 0f)
		{
			for (int l = 1; l <= count; l++)
			{
				list.Add(new IntVec3(building.Position.x - l, 0, building.Position.z));
			}
			return list;
		}
		return list;
	}

	public static int PathNodesCountFromTheSidesOfBuilding(SquadAttackData data, SquadAttackGrid grid, Building building, Faction sourceFaction, out float dist)
	{
		dist = 0f;
		IEnumerable<IntVec3> source = from c in GenAdjFast.AdjacentCellsCardinal(building.Position)
			where c.InBounds(building.Map) && c != building.Position && standable(c)
			select c;
		if (source.Count() <= 0)
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"PathNodesCountFromTheSidesOfBuilding. {building} {building.Position} check: false. data.start: {data.start} data.dest: {data.dest} standableAdjCells.Count() <= 0");
			}
			return 0;
		}
		source.TryMaxBy((IntVec3 c) => c.DistanceTo(data.dest), out var value);
		IntVec3 intVec = (from cell in OppositeSideCells(building, value, 10)
			where cell.InBounds(building.Map) && standable(cell)
			select cell).FirstOrDefault();
		if (!intVec.IsValid || !grid.AttackGrid[intVec])
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"PathNodesCountFromTheSidesOfBuilding. {building} {building.Position} check: false. data.start: {data.start} data.dest: {data.dest} closestCell: {value} farthestCell: {intVec} farthestCell cell invalid or not within attack grid.");
			}
			return 0;
		}
		if (data.dest.DistanceTo(intVec) >= data.dest.DistanceTo(value))
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($" {building} {building.Position} check: false. data.start: {data.start} data.dest: {data.dest} closestCell: {value} farthestCell: {intVec} farthestCell more further than closest.");
			}
			return 0;
		}
		TraverseMode traverseMode = TraverseMode.NoPassClosedDoors;
		if (!building.Map.reachability.CanReach(value, intVec, PathEndMode.OnCell, traverseMode))
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($" {building} {building.Position} check: false. data.start: {data.start} data.dest: {data.dest} closestCell: {value} farthestCell: {intVec} canReach failed.");
			}
			return 200;
		}
		PawnPath pawnPath = building.Map.pathFinder.FindPathNow(value, (LocalTargetInfo)intVec, TraverseParms.For(traverseMode, Danger.Deadly, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell);
		if (!pawnPath.Found)
		{
			if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
			{
				Log.Message($"PathNodesCountFromTheSidesOfBuilding. {building} {building.Position} check: false. data.start: {data.start} data.dest: {data.dest} closestCell: {value} farthestCell: {intVec} Path not found.");
			}
			return 200;
		}
		int count = pawnPath.NodesReversed.Count;
		pawnPath.ReleaseToPool();
		if (SkyAiCore.Settings.debugAttackGridBuildingTargets)
		{
			Log.Message($"PathNodesCountFromTheSidesOfBuilding. {building} {building.Position} check: {count > 0}. data.start: {data.start} data.dest: {data.dest} closestCell: {value} farthestCell: {intVec} nodesCount: {count}");
		}
		dist = value.DistanceTo(intVec);
		return count;
		bool standable(IntVec3 c)
		{
			if (c.Standable(building.Map))
			{
				return !ImpassableBuilding(c, building.Map, sourceFaction);
			}
			return false;
		}
	}

	private static bool AnyAdjacentImpassibleOnPath(Map map, BoolGrid grid, IntVec3 position)
	{
		for (int i = 0; i < 8; i++)
		{
			IntVec3 c = position + GenAdj.AdjacentCellsAround[i];
			if (c.InBounds(map) && grid[c] && BuildingBlocksPath(map, c))
			{
				return true;
			}
		}
		return false;
	}

	public static Verb FindVerbToUseForSiege(Pawn pawn)
	{
		CompEquippable compEquippable = pawn.equipment?.PrimaryEq;
		if (compEquippable == null)
		{
			return null;
		}
		Verb primaryVerb = compEquippable.PrimaryVerb;
		if (UsableVerb(primaryVerb) && primaryVerb.verbProps.ai_IsBuildingDestroyer)
		{
			return primaryVerb;
		}
		List<Verb> allVerbs = compEquippable.AllVerbs;
		for (int i = 0; i < allVerbs.Count; i++)
		{
			Verb verb = allVerbs[i];
			if (UsableVerb(verb) && verb.verbProps.ai_IsBuildingDestroyer)
			{
				return verb;
			}
		}
		if (UsableVerb(primaryVerb))
		{
			return primaryVerb;
		}
		return null;
	}

	private static bool UsableVerb(Verb verb)
	{
		if (verb != null && verb.Available())
		{
			return verb.HarmsHealth();
		}
		return false;
	}
}

