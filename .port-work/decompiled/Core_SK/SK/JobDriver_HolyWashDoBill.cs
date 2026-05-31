using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public abstract class JobDriver_HolyWashDoBill : JobDriver
{
	public const TargetIndex tableTI = TargetIndex.A;

	public const TargetIndex objectTI = TargetIndex.B;

	public const TargetIndex haulTI = TargetIndex.C;

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedNullOrForbidden(TargetIndex.A);
		this.FailOnBurningImmobile(TargetIndex.B);
		this.FailOnDestroyedNullOrForbidden(TargetIndex.B);
		this.FailOnBurningImmobile(TargetIndex.B);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.B);
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch);
		yield return Toils_Haul.StartCarryThing(TargetIndex.B);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);
		yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.A, null, storageMode: false);
		yield return DoBill();
		yield return Store();
		yield return Toils_Reserve.Reserve(TargetIndex.C);
		yield return Toils_Haul.CarryHauledThingToCell(TargetIndex.C);
		yield return Toils_Haul.PlaceHauledThingInCell(TargetIndex.C, null, storageMode: false);
		yield return Toils_Reserve.Release(TargetIndex.B);
		yield return Toils_Reserve.Release(TargetIndex.C);
		yield return Toils_Reserve.Release(TargetIndex.A);
	}

	protected abstract Toil DoBill();

	private Toil Store()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Thing resultingThing = curJob.GetTarget(TargetIndex.B).Thing;
			if (curJob.bill.GetStoreMode() != BillStoreModeDefOf.DropOnFloor && StoreUtility.TryFindBestBetterStoreCellFor(resultingThing, actor, actor.Map, StoragePriority.Unstored, actor.Faction, out var foundCell))
			{
				actor.carryTracker.TryStartCarry(resultingThing, 1);
				curJob.SetTarget(TargetIndex.C, foundCell);
				curJob.count = 99999;
			}
			else
			{
				actor.carryTracker.TryStartCarry(resultingThing, 1);
				actor.carryTracker.TryDropCarriedThing(actor.Position, ThingPlaceMode.Near, out resultingThing);
				actor.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
		};
		return toil;
	}

	public override string GetReport()
	{
		if (pawn.jobs.curJob.RecipeDef != null)
		{
			return base.ReportStringProcessed(pawn.jobs.curJob.RecipeDef.jobString);
		}
		return base.GetReport();
	}
}


