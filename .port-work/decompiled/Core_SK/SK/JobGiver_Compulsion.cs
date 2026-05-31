using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_Compulsion : ThinkNode_JobGiver
{
	protected bool IgnoreForbid(Pawn pawn)
	{
		return pawn.InMentalState;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (Rand.Range(0f, 1f) < 0.5f)
		{
			List<Thing> filthInHomeArea = pawn.Map.listerFilthInHomeArea.FilthInHomeArea;
			Thing closestFilth = GetClosestFilth(pawn, filthInHomeArea);
			if (CanClean(pawn, closestFilth))
			{
				return JobMaker.MakeJob(JobDefOf.Clean, closestFilth);
			}
		}
		if (Rand.Range(0f, 1f) < 0.5f)
		{
			Predicate<Thing> predicate = (Thing t) => !t.IsForbidden(pawn) && HaulAIUtility.PawnCanAutomaticallyHaulFast(pawn, t, forced: true);
			Thing thing = GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, (IEnumerable<Thing>)pawn.Map.listerHaulables.ThingsPotentiallyNeedingHauling(), PathEndMode.OnCell, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, predicate, (Func<Thing, float>)null);
			if (thing != null)
			{
				return HaulAIUtility.HaulToStorageJob(pawn, thing, forced: false);
			}
		}
		return null;
	}

	private Thing GetClosestFilth(Pawn pawn, List<Thing> filth)
	{
		Thing result = null;
		int num = int.MaxValue;
		foreach (Thing item in filth)
		{
			int num2 = IntVec3Utility.ManhattanDistanceFlat(pawn.PositionHeld, item.PositionHeld);
			if (num2 < num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private bool CanClean(Pawn pawn, Thing t)
	{
		if (t is Filth filth && pawn.Map.areaManager.Home[filth.Position])
		{
			return pawn.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Deadly);
		}
		return false;
	}
}


