using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_GotoPos : JobDriver
{
	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOn(eaterIsKilled);
		this.FailOnDestroyedOrNull(TargetIndex.A);
		this.FailOnDespawnedOrNull(TargetIndex.A);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
		yield return WanderAround(base.TargetA.Cell).FailOnDespawnedOrNull(TargetIndex.A);
		yield return Toils_General.Wait(5);
	}

	public Toil GotoThing(IntVec3 cell, PathEndMode PathEndMode)
	{
		Toil toil = new Toil();
		LocalTargetInfo target = new LocalTargetInfo(cell);
		toil.initAction = delegate
		{
			toil.actor.pather.StartPath(target, PathEndMode);
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	public Toil WanderAround(IntVec3 cell)
	{
		Toil toil = new Toil();
		Pawn pawn = base.pawn;
		IntVec3 target = CellFinder.RandomClosewalkCellNear(base.pawn.Position, pawn.Map, 4);
		toil.initAction = delegate
		{
			base.pawn.CurJob.locomotionUrgency = LocomotionUrgency.Sprint;
			base.pawn.pather.StartPath(target, PathEndMode.OnCell);
			if (base.TargetThingA is Pawn && !(GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), 9999f, (Predicate<Thing>)null, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) is Pawn))
			{
				pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	private bool eaterIsKilled()
	{
		if (!pawn.Dead && !pawn.Downed)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}
}


