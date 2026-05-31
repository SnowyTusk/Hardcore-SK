using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class Job_DoorLockable : JobDriver
{
	public const int lockingDuration = 200;

	private const TargetIndex Lockable = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(TargetIndex.A);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrNull(TargetIndex.A);
		this.FailOnDespawnedOrNull(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.Touch);
		yield return MoteThingy();
		yield return LockThing();
	}

	public Toil LockThing()
	{
		return new Toil
		{
			initAction = delegate
			{
				((LockableDoors)job.targetA.Thing).LockDoors();
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}

	public Toil MoteThingy()
	{
		Toil toil = new Toil();
		bool singleCast = false;
		LockableDoors doors = (LockableDoors)job.targetA.Thing;
		toil.tickAction = delegate
		{
			if (!singleCast)
			{
				if (doors.Locked)
				{
					MoteMaker.ThrowText(doors.TrueCenter() + new Vector3(0f, 0f, 0.5f), base.Map, "UnlockingMote".Translate(), Color.green);
				}
				else
				{
					MoteMaker.ThrowText(doors.TrueCenter() + new Vector3(0f, 0f, 0.5f), base.Map, "LockingMote".Translate(), Color.red);
				}
				singleCast = true;
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = 200;
		toil.WithProgressBar(TargetIndex.A, () => 1f - (float)pawn.jobs.curDriver.ticksLeftThisToil / 200f);
		return toil;
	}
}


