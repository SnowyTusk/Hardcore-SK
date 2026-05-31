using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_DeployTent : JobDriver
{
	public TargetIndex tIndex = TargetIndex.A;

	public TargetIndex bIndex = TargetIndex.B;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(tIndex);
		LocalTargetInfo target2 = job.GetTarget(bIndex);
		if (p.Reserve(target, job, 1, -1, null, errorOnFailed))
		{
			return p.Reserve(target2, job, 1, -1, null, errorOnFailed);
		}
		return false;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		pawn.jobs.curJob.count = 1;
		this.FailOnDestroyedOrNull(tIndex);
		if (!base.TargetThingA.IsForbidden(pawn))
		{
			this.FailOnForbidden(tIndex);
		}
		yield return Toils_Reserve.Reserve(bIndex);
		Toil toil = Toils_Reserve.Reserve(tIndex);
		yield return toil;
		yield return Toils_Goto.GotoThing(tIndex, PathEndMode.Touch);
		yield return Toils_Haul.StartCarryThing(tIndex);
		if (job.haulOpportunisticDuplicates)
		{
			yield return Toils_Haul.CheckForGetOpportunityDuplicate(toil, tIndex, bIndex);
		}
		Toil toil3 = Toils_Haul.CarryHauledThingToCell(bIndex);
		yield return toil3;
		yield return Toils_Haul.PlaceHauledThingInCell(bIndex, toil3, storageMode: true);
		Toil toil4 = new Toil();
		toil4.defaultCompleteMode = ToilCompleteMode.Delay;
		toil4.defaultDuration = 100;
		toil4.WithProgressBarToilDelay(tIndex);
		toil4.FailOnDespawnedNullOrForbidden(tIndex);
		yield return toil4;
		yield return new Toil
		{
			initAction = delegate
			{
				Pawn pawn = base.pawn;
				pawn.CurJob.targetA.Thing.TryGetComp<CompUsable>().UsedBy(pawn);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


