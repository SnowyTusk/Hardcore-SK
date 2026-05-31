using System.Collections.Generic;
using System.Diagnostics;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_RepairTent : JobDriver
{
	private const TargetIndex BuildingInd = TargetIndex.A;

	private const TargetIndex ClothInd = TargetIndex.B;

	private const int TicksDuration = 1000;

	private Thing Cloth => job.GetTarget(TargetIndex.B).Thing;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(TargetIndex.A);
		LocalTargetInfo target2 = job.GetTarget(TargetIndex.B);
		if (p.Reserve(target, job, 1, -1, null, errorOnFailed))
		{
			return p.Reserve(target2, job, 1, -1, null, errorOnFailed);
		}
		return false;
	}

	[DebuggerHidden]
	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.B);
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.Touch).FailOnDespawnedNullOrForbidden(TargetIndex.B).FailOnSomeonePhysicallyInteracting(TargetIndex.B);
		yield return Toils_Haul.StartCarryThing(TargetIndex.B);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
		Toil toil = new Toil().FailOnDespawnedOrNull(TargetIndex.A);
		toil.defaultDuration = 15 * base.TargetB.Thing.stackCount;
		toil.WithEffect(EffecterDefOf.ConstructDirt, TargetIndex.A);
		toil.WithProgressBarToilDelay(TargetIndex.A);
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		yield return toil;
		yield return new Toil
		{
			initAction = delegate
			{
				base.TargetA.Thing.HitPoints = base.TargetA.Thing.HitPoints + Cloth.stackCount;
				if (base.TargetA.Thing.HitPoints > base.TargetA.Thing.MaxHitPoints)
				{
					base.TargetA.Thing.HitPoints = base.TargetA.Thing.MaxHitPoints;
				}
				Cloth.Destroy();
			}
		};
	}
}


