using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class WorkGiver_FishingPier : WorkGiver_Scanner
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(Util_FishIndustry.FishingPierDef);

	public override PathEndMode PathEndMode => PathEndMode.OnCell;

	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is Building_FishingPier))
		{
			return false;
		}
		Building_FishingPier building_FishingPier = t as Building_FishingPier;
		if (building_FishingPier.IsBurning() || !building_FishingPier.allowFishing)
		{
			return false;
		}
		if (!Util_Zone_Fishing.IsAquaticTerrain(building_FishingPier.Map, building_FishingPier.fishingSpotCell))
		{
			return false;
		}
		if (!pawn.CanReserveAndReach(building_FishingPier, PathEndMode, Danger.Some))
		{
			return false;
		}
		if (building_FishingPier.fishStock <= 0)
		{
			return false;
		}
		return true;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		new Job();
		Building_FishingPier building_FishingPier = t as Building_FishingPier;
		if (building_FishingPier.allowUsingCorn && !HasFoodToAttractFishes(pawn))
		{
			Predicate<Thing> predicate = (Thing cornStack) => !cornStack.IsForbidden(pawn.Faction) && cornStack.stackCount >= 20;
			TraverseParms traverseParms = TraverseParms.For(pawn, Danger.Some, TraverseMode.ByPawn, false, false, false);
			Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(Util_FishIndustry.FishingBaitDef), PathEndMode.ClosestTouch, traverseParms, 9999f, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
			if (thing != null)
			{
				Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, thing);
				job.count = 20;
				return job;
			}
		}
		return JobMaker.MakeJob(Util_FishIndustry.FishAtFishingPierJobDef, building_FishingPier, building_FishingPier.fishingSpotCell);
	}

	public bool HasFoodToAttractFishes(Pawn fisher)
	{
		foreach (Thing item in fisher.inventory.innerContainer)
		{
			if (item.def == Util_FishIndustry.FishingBaitDef && item.stackCount >= 5)
			{
				return true;
			}
		}
		return false;
	}
}


