using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK.Events;

internal class JobDriver_CrushDoor : JobDriver
{
	private int numMeleeAttacksLanded;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil toil = Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
		toil.FailOnDestroyedOrNull(TargetIndex.B);
		yield return toil;
		yield return BashIt();
	}

	public Toil BashIt()
	{
		Toil bashIt = new Toil();
		bashIt.tickAction = delegate
		{
			Pawn actor = bashIt.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(TargetIndex.B).Thing;
			if (actor.meleeVerbs.TryMeleeAttack(thing))
			{
				numMeleeAttacksLanded++;
				if (numMeleeAttacksLanded >= curJob.maxNumMeleeAttacks)
				{
					EndJobWith(JobCondition.Succeeded);
				}
			}
		};
		bashIt.defaultCompleteMode = ToilCompleteMode.Never;
		bashIt.EndOnDespawnedOrNull(TargetIndex.B, JobCondition.Succeeded);
		bashIt.FailOn(hunterIsKilled);
		return bashIt;
	}

	private bool hunterIsKilled()
	{
		if (!pawn.Dead)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}
}


