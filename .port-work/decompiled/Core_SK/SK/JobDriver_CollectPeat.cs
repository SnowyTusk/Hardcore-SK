using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_CollectPeat : JobDriver
{
	public const TargetIndex CellInd = TargetIndex.A;

	public int totalWork;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return pawn.Reserve(job.GetTarget(TargetIndex.A), job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnBurningImmobile(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A);
		yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.Touch);
		yield return CollectPeat(DesignationDefOfLocal.CollectPeat.GetModExtension<DesignatorExtension>().workToCollect);
	}

	public Toil CollectPeat(int ticksToCollect)
	{
		IntVec3 targetCell = job.targetA.Cell;
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			pawn.jobs.curDriver.ticksLeftThisToil = Mathf.RoundToInt((float)ticksToCollect / pawn.GetStatValue(StatDefOfLocal.CollectingSpeed));
			totalWork = pawn.jobs.curDriver.ticksLeftThisToil;
			Pawn actor = toil.actor;
			if (actor.skills != null)
			{
				actor.skills.Learn(SkillDefOf.Mining, 0.03f);
			}
		};
		toil.tickAction = delegate
		{
			DesignationDef collectPeat = DesignationDefOfLocal.CollectPeat;
			if (--pawn.jobs.curDriver.ticksLeftThisToil < 0)
			{
				Designation designation = base.Map.designationManager.DesignationAt(targetCell, collectPeat);
				if (designation != null)
				{
					base.Map.designationManager.RemoveDesignation(designation);
				}
				List<ThingDefCountClass> products = collectPeat.GetModExtension<DesignatorExtension>().products;
				if (products != null)
				{
					foreach (ThingDefCountClass item in products)
					{
						Thing thing = ThingMaker.MakeThing(item.thingDef);
						thing.stackCount = item.count;
						GenPlace.TryPlaceThing(thing, targetCell, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
					}
				}
				ReadyForNextToil();
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Never;
		toil.FailOnCellMissingDesignation(TargetIndex.A, DesignationDefOfLocal.CollectPeat);
		toil.WithEffect(() => EffecterDefOfLocal.CutStone, TargetIndex.A);
		toil.PlaySustainerOrSound(() => DefDatabase<SoundDef>.GetNamedSilentFail("Harvest_Standard"));
		toil.WithProgressBar(TargetIndex.A, () => 1f - (float)pawn.jobs.curDriver.ticksLeftThisToil / (float)totalWork);
		return toil;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref totalWork, "totalWork", 0);
	}
}


