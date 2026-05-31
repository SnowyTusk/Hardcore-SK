using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_RefuelBurner : JobDriver
{
	public const TargetIndex FuelIndex = TargetIndex.A;

	public const TargetIndex BurnerIndex = TargetIndex.B;

	private const int RefuelingDuration = 300;

	public override string GetReport()
	{
		if (pawn.carryTracker.CarriedThing != null)
		{
			return "Carry " + pawn.carryTracker.CarriedThing.Label + " to " + job.GetTarget(TargetIndex.B).Thing.Label;
		}
		return "Gathering fuel for " + job.GetTarget(TargetIndex.B).Thing.Label;
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(TargetIndex.B);
		LocalTargetInfo target2 = job.GetTarget(TargetIndex.A);
		if (p.Reserve(target, job, 1, -1, null, errorOnFailed))
		{
			return p.Reserve(target2, job, 1, -1, null, errorOnFailed);
		}
		return false;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedNullOrForbidden(TargetIndex.B);
		this.FailOnDestroyedNullOrForbidden(TargetIndex.A);
		this.FailOnBurningImmobile(TargetIndex.B);
		this.FailOnBurningImmobile(TargetIndex.A);
		Toil reserve = Toils_Reserve.Reserve(TargetIndex.A);
		yield return reserve;
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.A).FailOnSomeonePhysicallyInteracting(TargetIndex.A);
		yield return Toils_Haul.StartCarryThing(TargetIndex.A, putRemainderInQueue: false, subtractNumTakenFromJobCount: true).FailOnDestroyedNullOrForbidden(TargetIndex.A);
		yield return Toils_Haul.CheckForGetOpportunityDuplicate(reserve, TargetIndex.A, TargetIndex.None);
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch);
		yield return Toils_General.Wait(300).FailOnDestroyedNullOrForbidden(TargetIndex.B).FailOnDestroyedNullOrForbidden(TargetIndex.A)
			.FailOnCannotTouch(TargetIndex.B, PathEndMode.Touch)
			.WithProgressBarToilDelay(TargetIndex.B);
		yield return DepositFuelIntoBurner(TargetIndex.B, TargetIndex.A);
	}

	private Toil DepositFuelIntoBurner(TargetIndex burnerIndex, TargetIndex fuelIndex)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.CurJob;
			Thing thing = curJob.GetTarget(burnerIndex).Thing;
			Thing thing2 = curJob.GetTarget(fuelIndex).Thing;
			CompFueled compFueled = thing.TryGetComp<CompFueled>();
			if (compFueled != null)
			{
				compFueled.RefuelWithThing(thing2.def, thing2.stackCount);
				thing2.Destroy();
			}
			else
			{
				actor.carryTracker.TryDropCarriedThing(actor.Position, ThingPlaceMode.Near, out var _);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}


