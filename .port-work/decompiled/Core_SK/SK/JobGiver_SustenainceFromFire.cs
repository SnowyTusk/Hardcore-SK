using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_SustenainceFromFire : ThinkNode_JobGiver
{
	public override float GetPriority(Pawn pawn)
	{
		if (pawn?.needs?.food?.CurLevelPercentage <= ((pawn == null) ? ((float?)null) : (pawn.needs?.food?.PercentageThreshHungry + 0.1f)))
		{
			return 9.5f;
		}
		return 0f;
	}

	public static Thing FindClosestFlammableThing(Pawn pawn, float distance)
	{
		IEnumerable<Thing> enumerable = pawn.Map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(pawn.Position, distance) && t.FlammableNow && !t.IsBurning() && SK_Utility.PawnWillObeyZone(pawn, t) && !Find.CurrentMap.terrainGrid.TerrainAt(t.Position).extinguishesFire);
		return GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, enumerable, PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, (Predicate<Thing>)null, (Func<Thing, float>)null);
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.def.GetModExtension<FireAnimalExtension>() == null)
		{
			return null;
		}
		Map map = pawn.Map;
		if (map == null || map.fogGrid.IsFogged(pawn.Position) || !pawn.Position.InBounds(map))
		{
			return null;
		}
		if (map.thingGrid.ThingsListAtFast(pawn.Position).Any((Thing f) => f is Fire))
		{
			IntVec3 intVec = CellFinder.RandomClosewalkCellNear(pawn.Position, map, 5, (IntVec3 v) => v.IsValid && v.Standable(map));
			return JobMaker.MakeJob(JobDefOf.Goto, intVec);
		}
		Job job = FindOrStartFire(pawn, 20f);
		if (job != null)
		{
			return job;
		}
		Job job2 = FindOrStartFire(pawn, 100f);
		if (job2 != null)
		{
			return job2;
		}
		return null;
	}

	private static Job FindOrStartFire(Pawn pawn, float dist)
	{
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(ThingDefOf.Fire), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), dist, (Predicate<Thing>)null, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null)
		{
			IntVec3 intVec = CellFinder.RandomClosewalkCellNear(thing.Position, pawn.Map, 5, (IntVec3 v) => v.IsValid && v.Standable(pawn.Map));
			if (thing.Position == pawn.Position)
			{
				return JobMaker.MakeJob(JobDefOf.Goto, intVec);
			}
			return JobMaker.MakeJob(JobDefOfLocal.DrawEnergyFromFire, thing);
		}
		if (((double)pawn.Map.weatherManager.RainRate < 0.5 && !pawn.Position.Roofed(pawn.Map)) || pawn.Position.Roofed(pawn.Map))
		{
			Thing thing2 = FindClosestFlammableThing(pawn, dist);
			if (thing2 != null)
			{
				return JobMaker.MakeJob(JobDefOfLocal.IgniteFire, thing2);
			}
		}
		return null;
	}
}


