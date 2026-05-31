using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_Kill : JobDriver
{
	private int numMeleeAttacksLanded;

	public TargetIndex tIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil followAndAttack = new Toil();
		followAndAttack.tickAction = delegate
		{
			Pawn actor = followAndAttack.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(tIndex).Thing;
			Pawn pawn = thing as Pawn;
			if (base.pawn.Faction != Faction.OfPlayer)
			{
				actor.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOfLocal.HungerState);
			}
			if (thing != actor.pather.Destination.Thing || (!base.pawn.pather.Moving && !base.pawn.Position.AdjacentTo8WayOrInside(thing)))
			{
				actor.pather.StartPath(thing, PathEndMode.Touch);
			}
			else if (base.pawn.Position.AdjacentTo8WayOrInside(thing))
			{
				if (thing is Pawn && pawn.Downed && !curJob.killIncappedTarget)
				{
					EndJobWith(JobCondition.Succeeded);
				}
				if (actor.meleeVerbs.TryMeleeAttack(thing))
				{
					numMeleeAttacksLanded++;
					if (numMeleeAttacksLanded >= curJob.maxNumMeleeAttacks)
					{
						EndJobWith(JobCondition.Succeeded);
					}
				}
			}
		};
		followAndAttack.defaultCompleteMode = ToilCompleteMode.Never;
		followAndAttack.EndOnDespawnedOrNull(tIndex, JobCondition.Succeeded);
		followAndAttack.FailOn(hunterIsKilled);
		yield return followAndAttack;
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


