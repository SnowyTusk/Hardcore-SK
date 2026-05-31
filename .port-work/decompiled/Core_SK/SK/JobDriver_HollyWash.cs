using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class JobDriver_HollyWash : JobDriver_HolyWashDoBill
{
	private FieldInfo ApparelWornByCorpseInt = typeof(Apparel).GetField("wornByCorpseInt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private float workCycle;

	private float workCycleProgress;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override Toil DoBill()
	{
		Pawn actor = GetActor();
		Job curJob = actor.jobs.curJob;
		Thing objectThing = curJob.GetTarget(TargetIndex.B).Thing;
		Building_WorkTable tableThing = curJob.GetTarget(TargetIndex.A).Thing as Building_WorkTable;
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			curJob.bill.Notify_DoBillStarted(actor);
			workCycleProgress = (workCycle = Math.Max(curJob.bill.recipe.workAmount, 10f));
		};
		toil.tickAction = delegate
		{
			if (objectThing == null || objectThing.Destroyed)
			{
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			workCycleProgress -= actor.GetStatValue(StatDefOf.WorkToMake);
			tableThing.UsedThisTick();
			if (workCycleProgress <= 0f)
			{
				SkillDef workSkill = curJob.RecipeDef.workSkill;
				if (workSkill != null)
				{
					SkillRecord skill = actor.skills.GetSkill(workSkill);
					if (skill != null)
					{
						_ = (float)skill.Level / 20f;
						skill.Learn(0.11f * curJob.RecipeDef.workSkillLearnFactor);
					}
				}
				PawnUtility.GainComfortFromCellIfPossible(actor, 0);
				if (objectThing is Apparel obj)
				{
					ApparelWornByCorpseInt.SetValue(obj, false);
				}
				List<Thing> ingredients = new List<Thing> { objectThing };
				curJob.bill.Notify_IterationCompleted(actor, ingredients);
				workCycleProgress = workCycle;
				ReadyForNextToil();
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Never;
		toil.WithEffect(() => curJob.bill.recipe.effectWorking, TargetIndex.A);
		toil.PlaySustainerOrSound(() => toil.actor.CurJob.bill.recipe.soundWorking);
		toil.WithProgressBar(TargetIndex.A, () => (float)objectThing.HitPoints / (float)objectThing.MaxHitPoints, interpolateBetweenActorAndTarget: false, 0.5f);
		toil.FailOn((Func<bool>)delegate
		{
			IBillGiver billGiver = curJob.GetTarget(TargetIndex.A).Thing as IBillGiver;
			return curJob.bill.suspended || curJob.bill.DeletedOrDereferenced || (billGiver != null && !billGiver.CurrentlyUsableForBills());
		});
		return toil;
	}
}


