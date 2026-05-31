using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_IngestDrugFeast : JobDriver_Feast
{
	public List<ThingDef> detectedDefList;

	private Thing Food => job.GetTarget(TargetIndex.A).Thing;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		List<Toil> list = new List<Toil>();
		Building_Table building_Table = base.TargetThingA as Building_Table;
		bool flag = false;
		if (!pawn.Position.InHorDistOf(building_Table.Position, 7f))
		{
			list.Add(ToilGetWanderCell(building_Table.Position));
			base.Map.pawnDestinationReservationManager.Reserve(pawn, pawn.CurJob, pawn.CurJob.targetB.Cell);
			list.Add(Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell));
			list.Add(ToilReleaseCell());
		}
		List<Thing> list2 = (from Thing c in base.Map.listerThings.AllThings
			where c.def.ingestible != null && c.def.ingestible.drugCategory == DrugCategory.Social
			select c).ToList();
		if (list2.Count > 0)
		{
			Predicate<Thing> predicate = (Thing t) => pawn.CanReserve(t) && !t.IsForbidden(pawn);
			Thing thing = GenClosest.ClosestThing_Global_Reachable(building_Table.Position, building_Table.Map, (IEnumerable<Thing>)list2, PathEndMode.OnCell, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 15f, predicate, (Func<Thing, float>)null);
			if (thing != null)
			{
				flag = true;
				job.SetTarget(TargetIndex.A, thing);
				job.count = 1;
				list.Add(Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.A));
				list.Add(Toils_Ingest.PickupIngestible(TargetIndex.A, pawn));
				list.Add(Toils_Ingest.CarryIngestibleToChewSpot(pawn, TargetIndex.A));
				list.Add(Toils_Ingest.FindAdjacentEatSurface(TargetIndex.B, TargetIndex.A));
				float durationMultiplier = 1f;
				list.Add(Toils_Ingest.ChewIngestible(pawn, durationMultiplier, TargetIndex.A, TargetIndex.B).FailOn((Toil x) => !Food.Spawned && (pawn.carryTracker == null || pawn.carryTracker.CarriedThing != Food)));
				list.Add(Toils_Ingest.FinalizeIngest(pawn, TargetIndex.A));
			}
		}
		ThingDef thingDef = null;
		thingDef = ((!flag) ? ThingDefOfLocal.Mote_DrugUnavailable : ThingDefOfLocal.Mote_DrugAvailable);
		Mote obj = (Mote)ThingMaker.MakeThing(thingDef);
		obj.Attach(pawn);
		GenSpawn.Spawn(obj, pawn.Position, pawn.Map);
		return list;
	}
}


