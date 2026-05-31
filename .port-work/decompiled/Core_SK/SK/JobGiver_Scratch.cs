using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_Scratch : ThinkNode_JobGiver
{
	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.def.GetModExtension<DomesticCatExtension>() == null)
		{
			return null;
		}
		if (pawn.Map.fogGrid.IsFogged(pawn.Position))
		{
			return null;
		}
		if (!pawn.Position.InBounds(pawn.Map))
		{
			return null;
		}
		Thing thing = GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(ThingDefOfLocal.ScratchingPole), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 20f, (Predicate<Thing>)null, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (thing != null)
		{
			return JobMaker.MakeJob(JobDefOfLocal.ScratchTarget, thing);
		}
		IEnumerable<Building> source = from t in pawn.Map.listerBuildings.AllBuildingsColonistOfClass<Building>()
			where t.def.useHitPoints && t.TryGetComp<CompFueled>() == null && SK_Utility.PawnWillObeyZone(pawn, t) && pawn.CanReach(t, PathEndMode.Touch, Danger.Some)
			select t;
		if (!source.Any())
		{
			return null;
		}
		thing = source.RandomElement();
		return JobMaker.MakeJob(JobDefOfLocal.ScratchTarget, thing);
	}
}


