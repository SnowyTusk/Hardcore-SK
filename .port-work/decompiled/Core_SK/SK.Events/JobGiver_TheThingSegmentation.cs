using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobGiver_TheThingSegmentation : ThinkNode_JobGiver
{
	public const int SEARCH_DISTANCE = 225;

	protected override Job TryGiveJob(Pawn pawn)
	{
		IntVec3 position = pawn.Position;
		if (!pawn.Map.fogGrid.IsFogged(position))
		{
			TraverseParms traverseParams = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, true, false, false);
			JobDef segmentation = JobDefOfLocal.Segmentation;
			if (pawn.jobs.curJob == null || (pawn.jobs.curJob.def != segmentation && pawn.jobs.curJob.checkOverrideOnExpire))
			{
				Corpse corpse = FindMeatyCorpse(pawn, traverseParams);
				if (corpse != null && corpse.InnerPawn.def.race.Humanlike)
				{
					return JobMaker.MakeJob(segmentation, corpse);
				}
			}
			return null;
		}
		return null;
	}

	public static Pawn FindMeatyPrey(Pawn pawn, TraverseParms traverseParams)
	{
		ThingRequest thingRequest = ThingRequest.ForGroup(ThingRequestGroup.Pawn);
		Predicate<Thing> predicate = (Thing p) => isPossiblePrey(p as Pawn, pawn);
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.Touch, traverseParams, 100f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) as Pawn;
	}

	public static Corpse FindMeatyCorpse(Pawn pawn, TraverseParms traverseParams)
	{
		ThingRequest thingRequest = ThingRequest.ForGroup(ThingRequestGroup.Corpse);
		Predicate<Thing> predicate = (Thing corpse) => pawn.Map.reservationManager.CanReserve(pawn, corpse);
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.Touch, traverseParams, 100f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) as Corpse;
	}

	private static bool isPossiblePrey(Pawn prey, Pawn hunter)
	{
		if (hunter != prey)
		{
			return isNearby(hunter, prey);
		}
		return false;
	}

	private static bool isNearby(Pawn pawn, Thing thing)
	{
		return (pawn.Position - thing.Position).LengthHorizontalSquared <= 225;
	}
}


