using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_CleanFilth : JobDriver
{
	private float cleaningWorkDone;

	private float totalCleaningWorkDone;

	private float totalCleaningWorkRequired;

	private const TargetIndex FilthInd = TargetIndex.A;

	private Filth Filth => (Filth)job.GetTarget(TargetIndex.A).Thing;

	protected StatDef SpeedStat => StatDefOfLocal.CleaningSpeed;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		pawn.ReserveAsManyAsPossible(job.GetTargetQueue(TargetIndex.A), job);
		return true;
	}

	[DebuggerHidden]
	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil initExtractTargetFromQueue = Toils_JobTransforms.ClearDespawnedNullOrForbiddenQueuedTargets(TargetIndex.A);
		yield return initExtractTargetFromQueue;
		yield return Toils_JobTransforms.SucceedOnNoTargetInQueue(TargetIndex.A);
		yield return Toils_JobTransforms.ExtractNextTargetFromQueue(TargetIndex.A);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).JumpIfDespawnedOrNullOrForbidden(TargetIndex.A, initExtractTargetFromQueue).JumpIfOutsideHomeArea(TargetIndex.A, initExtractTargetFromQueue);
		Toil clean = new Toil();
		clean.initAction = delegate
		{
			cleaningWorkDone = 0f;
			totalCleaningWorkDone = 0f;
			totalCleaningWorkRequired = Filth.def.filth.cleaningWorkToReduceThickness * (float)Filth.thickness;
		};
		clean.tickAction = delegate
		{
			Filth filth = Filth;
			float num = ((SpeedStat == null) ? 1f : clean.actor.GetStatValue(SpeedStat));
			cleaningWorkDone += 1f * num;
			totalCleaningWorkDone += 1f * num;
			if (cleaningWorkDone > filth.def.filth.cleaningWorkToReduceThickness)
			{
				filth.ThinFilth();
				cleaningWorkDone = 0f;
				if (filth.Destroyed)
				{
					clean.actor.records.Increment(RecordDefOf.MessesCleaned);
					ReadyForNextToil();
				}
			}
		};
		clean.defaultCompleteMode = ToilCompleteMode.Never;
		clean.WithEffect(EffecterDefOf.Clean, TargetIndex.A);
		clean.WithProgressBar(TargetIndex.A, () => totalCleaningWorkDone / totalCleaningWorkRequired, interpolateBetweenActorAndTarget: true);
		clean.PlaySustainerOrSound(delegate
		{
			ThingDef def = Filth.def;
			return (!def.filth.cleaningSound.NullOrUndefined()) ? def.filth.cleaningSound : SoundDefOf.Interact_CleanFilth;
		});
		clean.JumpIfDespawnedOrNullOrForbidden(TargetIndex.A, initExtractTargetFromQueue);
		clean.JumpIfOutsideHomeArea(TargetIndex.A, initExtractTargetFromQueue);
		yield return clean;
		yield return Toils_Jump.Jump(initExtractTargetFromQueue);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref cleaningWorkDone, "cleaningWorkDone", 0f);
		Scribe_Values.Look(ref totalCleaningWorkDone, "totalCleaningWorkDone", 0f);
		Scribe_Values.Look(ref totalCleaningWorkRequired, "totalCleaningWorkRequired", 0f);
	}
}


