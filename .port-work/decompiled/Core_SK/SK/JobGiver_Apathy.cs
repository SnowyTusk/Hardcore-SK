using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_Apathy : JobGiver_Wander
{
	public JobGiver_Apathy()
	{
		wanderRadius = 10f;
		ticksBetweenWandersRange = new IntRange(100, 200);
		locomotionUrgency = LocomotionUrgency.Walk;
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		return pawn.Position;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		pawn.mindState.nextMoveOrderIsWait = !pawn.mindState.nextMoveOrderIsWait;
		if (pawn.mindState.nextMoveOrderIsWait)
		{
			Job job = JobMaker.MakeJob(JobDefOf.Wait_Wander);
			job.expiryInterval = ticksBetweenWandersRange.RandomInRange;
			return job;
		}
		IntVec3 exactWanderDest = GetExactWanderDest(pawn);
		if (!exactWanderDest.IsValid || Rand.Range(0f, 1f) < 0.5f)
		{
			return null;
		}
		Job job2 = JobMaker.MakeJob(JobDefOf.GotoWander, exactWanderDest);
		job2.locomotionUrgency = locomotionUrgency;
		pawn.Map.pawnDestinationReservationManager.Reserve(pawn, job2, exactWanderDest);
		if (Rand.Range(0f, 1f) < 0.5f)
		{
			locomotionUrgency = LocomotionUrgency.Amble;
		}
		else
		{
			locomotionUrgency = LocomotionUrgency.Walk;
		}
		return job2;
	}
}


