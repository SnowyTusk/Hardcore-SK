using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_UseSignalFire : JobDriver
{
	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.InteractionCell).FailOn((Toil to) => !((Building_SignalFire)to.actor.jobs.curJob.GetTarget(TargetIndex.A).Thing).CanUseSignalFireNow);
		yield return new Toil
		{
			initAction = delegate
			{
				Pawn pawn = base.pawn;
				if (((Building_SignalFire)pawn.jobs.curJob.GetTarget(TargetIndex.A).Thing).CanUseSignalFireNow)
				{
					pawn.jobs.curJob.commTarget.TryOpenComms(pawn);
				}
			}
		};
	}
}


