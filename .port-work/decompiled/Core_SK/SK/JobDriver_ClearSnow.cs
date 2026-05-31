using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_ClearSnow : JobDriver
{
	private float workDone;

	private const float ClearWorkPerSnowDepth = 50f;

	private float TotalNeededWork => 50f * base.Map.snowGrid.GetDepth(base.TargetLocA);

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		LocalTargetInfo targetA = base.job.targetA;
		Job job = base.job;
		return p.Reserve(targetA, job, 1, -1, null, errorOnFailed);
	}

	[DebuggerHidden]
	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.Touch);
		Toil clearToil = new Toil();
		clearToil.tickAction = delegate
		{
			float statValue = clearToil.actor.GetStatValue(StatDefOfLocal.CleaningSpeed);
			workDone += statValue;
			if (workDone >= TotalNeededWork)
			{
				base.Map.snowGrid.SetDepth(base.TargetLocA, 0f);
				ReadyForNextToil();
			}
		};
		clearToil.defaultCompleteMode = ToilCompleteMode.Never;
		clearToil.WithEffect(EffecterDefOf.ClearSnow, TargetIndex.A);
		clearToil.PlaySustainerOrSound(() => SoundDefOf.Interact_CleanFilth);
		clearToil.WithProgressBar(TargetIndex.A, () => workDone / TotalNeededWork, interpolateBetweenActorAndTarget: true);
		clearToil.FailOnCannotTouch(TargetIndex.A, PathEndMode.Touch);
		yield return clearToil;
	}
}


