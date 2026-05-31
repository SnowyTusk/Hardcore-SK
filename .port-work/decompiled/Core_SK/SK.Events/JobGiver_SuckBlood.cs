using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobGiver_SuckBlood : ThinkNode_JobGiver
{
	public override float GetPriority(Pawn pawn)
	{
		Need_Food food = pawn.needs.food;
		if (food == null)
		{
			return 0f;
		}
		if (pawn.health == null || pawn.Downed || !pawn.Awake() || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
		{
			return 0f;
		}
		if ((double)food.CurLevel < 0.95)
		{
			return 9.8f;
		}
		return 0f;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.def.GetModExtension<AnimalExtension>() == null)
		{
			return null;
		}
		if (Find.TickManager.TicksGame % 2 != 0)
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
		TraverseParms traverseParms = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, true, false, false);
		traverseParms = TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassDoors, false, false, false);
		JobDef suckBlood = JobDefOfLocal.SuckBlood;
		if (pawn.jobs.curJob == null || (pawn.jobs.curJob.def != suckBlood && pawn.jobs.curJob.checkOverrideOnExpire))
		{
			Pawn pawn2 = BloodUtility.FindBloodyPrey(pawn, traverseParms, 20f);
			if (pawn2 != null)
			{
				using (PawnPath path = pawn.Map.pathFinder.FindPathNow(pawn.Position, (LocalTargetInfo)pawn2, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.PassDoors, false, false, false), (PathFinderCostTuning?)null, PathEndMode.OnCell))
				{
					if (path.FirstBlockingBuilding(out var _, pawn) != null)
					{
						return null;
					}
					Job job = JobMaker.MakeJob(suckBlood);
					job.targetA = pawn2;
					job.maxNumMeleeAttacks = 0;
					job.killIncappedTarget = true;
					job.attackDoorIfTargetLost = false;
					return job;
				}
			}
		}
		return null;
	}
}


