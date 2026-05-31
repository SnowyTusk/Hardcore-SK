using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_Absorb : JobDriver
{
	private float ticksToeffect;

	private const float BaseticksToeffect = 350f;

	private Corpse corpse => job.GetTarget(TargetIndex.A).Thing as Corpse;

	public Corpse corpseWithThing => job.GetTarget(TargetIndex.B).Thing as Corpse;

	private Plant plant => job.GetTarget(TargetIndex.A).Thing as Plant;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		TargetIndex ti;
		Thing target;
		if (corpseWithThing != null)
		{
			ti = TargetIndex.B;
			target = pawn.jobs.curJob.GetTarget(ti).Thing;
		}
		else
		{
			ti = TargetIndex.A;
			target = pawn.jobs.curJob.GetTarget(ti).Thing;
		}
		this.FailOn(eaterIsKilled);
		this.FailOnDestroyedOrNull(ti);
		this.FailOnDespawnedOrNull(ti);
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (!pawn.Map.reservationManager.CanReserve(pawn, target))
			{
				pawn.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				pawn.Map.reservationManager.Reserve(pawn, pawn.CurJob, target);
			}
			if (pawn.Faction != null && pawn.Faction != Faction.OfPlayer && pawn.Map.areaManager.Home[pawn.Position])
			{
				pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOfLocal.HungerState);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		yield return toil;
		yield return Toils_Goto.GotoThing(ti, PathEndMode.Touch);
		yield return Toils_General.Wait(60);
		if (corpse != null && corpse.GetRotStage() == RotStage.Fresh)
		{
			float durationMultiplier = 1f / pawn.GetStatValue(StatDefOf.EatingSpeed);
			yield return Toils_Ingest.ChewIngestible(pawn, durationMultiplier, ti).FailOnDespawnedOrNull(ti).FailOnCannotTouch(ti, PathEndMode.Touch);
			yield return Toils_Ingest.FinalizeIngest(pawn, ti);
			yield break;
		}
		if (plant != null)
		{
			float durationMultiplier2 = 1f / pawn.GetStatValue(StatDefOf.EatingSpeed);
			yield return Toils_Ingest.ChewIngestible(pawn, durationMultiplier2, ti).FailOnDespawnedOrNull(ti).FailOnCannotTouch(ti, PathEndMode.Touch);
			yield return Toils_Ingest.FinalizeIngest(pawn, ti);
			yield break;
		}
		Toil toil2 = new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		toil2.tickAction = doChewThing;
		toil2.WithEffect(EffecterDefOfLocal.EatMeat, ti);
		toil2.FailOnCannotTouch(ti, PathEndMode.Touch);
		toil2.EndOnDespawnedOrNull(ti);
		toil2.defaultCompleteMode = ToilCompleteMode.Never;
		yield return toil2;
	}

	private bool eaterIsKilled()
	{
		if (!pawn.Dead && !pawn.Downed)
		{
			return pawn.HitPoints == 0;
		}
		return true;
	}

	private void doChewThing()
	{
		ticksToeffect -= 1f;
		if (!(ticksToeffect <= 0f))
		{
			return;
		}
		ticksToeffect = 350f;
		Thing targetThingA = base.TargetThingA;
		if (targetThingA == null || !SK_Utility.NoNearPlayer(pawn, pawn.Position, pawn.Map, 10f))
		{
			pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
		}
		else if (targetThingA is Filth)
		{
			float curLevel = pawn.needs.food.CurLevel + Rand.Range(0.29f, 0.51f);
			pawn.needs.food.CurLevel = curLevel;
			if ((double)Rand.Value > 0.85)
			{
				targetThingA.DeSpawn();
				pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
		}
		else if (targetThingA.def.stackLimit <= 1)
		{
			int num = Rand.Range(1, 2);
			if (targetThingA.MaxHitPoints > 100)
			{
				num = targetThingA.MaxHitPoints / 100 * num;
			}
			float curLevel2 = pawn.needs.food.CurLevel + Rand.Range(0.04f, 0.09f);
			pawn.needs.food.CurLevel = curLevel2;
			if (!targetThingA.Destroyed)
			{
				targetThingA.TakeDamage(new DamageInfo(DamageDefOf.Deterioration, (float)num, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			}
			else
			{
				pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
		}
		else if (targetThingA.def.stackLimit > 1)
		{
			int num2 = (int)Math.Round((float)targetThingA.def.stackLimit * 0.01f / ((float)targetThingA.MaxHitPoints * 0.01f));
			if (num2 < 1)
			{
				num2 = 1;
			}
			if (num2 > 4)
			{
				num2 = 4;
			}
			if (num2 > 1)
			{
				num2 = Rand.RangeInclusive(1, num2);
			}
			if (num2 == 1 && (double)Rand.Value > 0.25)
			{
				num2 = 0;
			}
			if (num2 >= targetThingA.stackCount && !targetThingA.Destroyed)
			{
				targetThingA.Destroy();
			}
			else if (num2 > 0)
			{
				_ = 0;
				List<ThingDef> list = new List<ThingDef>();
				int count = Mathf.Min(targetThingA.stackCount, num2);
				list.Add(targetThingA.def);
				targetThingA.SplitOff(count);
			}
			float curLevel3 = pawn.needs.food.CurLevel + Rand.Range(0.29f, 0.51f);
			pawn.needs.food.CurLevel = curLevel3;
		}
	}

	public override string GetReport()
	{
		if (corpse != null)
		{
			return base.ReportStringProcessed(JobDefOf.Ingest.reportString);
		}
		return base.GetReport();
	}
}


