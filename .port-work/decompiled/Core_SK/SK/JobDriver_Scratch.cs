using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_Scratch : JobDriver
{
	public TargetIndex tIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Goto.Goto(tIndex, PathEndMode.Touch).FailOnDespawnedOrNull(tIndex);
		yield return Scratch(base.TargetThingA).FailOnDespawnedOrNull(tIndex);
	}

	private Toil Scratch(Thing target)
	{
		return new Toil
		{
			initAction = delegate
			{
				if (target.HitPoints > 20 && target.def != ThingDefOfLocal.ScratchingPole)
				{
					target.HitPoints -= 2;
				}
			},
			defaultCompleteMode = ToilCompleteMode.Delay,
			defaultDuration = 300
		};
	}
}


