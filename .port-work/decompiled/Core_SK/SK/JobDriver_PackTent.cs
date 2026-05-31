using System.Collections.Generic;
using System.Diagnostics;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_PackTent : JobDriver
{
	private TargetIndex tIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(tIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	[DebuggerHidden]
	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(tIndex);
		yield return Toils_Goto.GotoThing(tIndex, PathEndMode.Touch);
		Toil toil = new Toil();
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = 110;
		toil.WithProgressBarToilDelay(tIndex);
		toil.FailOnDespawnedNullOrForbidden(tIndex);
		yield return toil;
		yield return new Toil
		{
			initAction = delegate
			{
				Pawn pawn = base.pawn;
				pawn.CurJob.targetA.Thing.TryGetComp<CompPackTent>().UsedBy(pawn);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


