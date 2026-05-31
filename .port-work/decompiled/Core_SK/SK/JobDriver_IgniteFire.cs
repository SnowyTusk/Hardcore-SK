using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_IgniteFire : JobDriver
{
	public TargetIndex tIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(tIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Goto.Goto(tIndex, PathEndMode.Touch).FailOnDespawnedOrNull(tIndex);
		yield return Ignite(base.TargetThingA);
	}

	private Toil Ignite(Thing target)
	{
		return new Toil
		{
			initAction = delegate
			{
				Pawn instigator = pawn;
				if (target.FlammableNow && !target.IsBurning() && target.Position != pawn.Position)
				{
					if (target.CanEverAttachFire())
					{
						target.TryAttachFire(1f, instigator);
					}
					else
					{
						FireUtility.TryStartFireIn(target.Position, target.Map, 1f, instigator);
					}
					PawnUtility.ForceWait(instigator, 250, target);
				}
			},
			defaultCompleteMode = ToilCompleteMode.Delay,
			defaultDuration = 250
		};
	}
}


