using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public class JobDriver_AddConsciousnessBuff : JobDriver
{
	private const int BaseTendDuration = 600;

	private const int TicksBetweenSelfTendMotes = 100;

	public static int maxDelay = 60;

	public static int delay = 0;

	public static bool enemyNearby;

	protected Pawn Patient => (Pawn)job.targetA.Thing;

	public static bool EnemyNearby(Pawn pawn, float distance)
	{
		delay++;
		if (delay >= maxDelay)
		{
			enemyNearby = AdvancedAI.ActiveThreat(pawn, distance, checkPotencialFriendlyFire: false, IsInTarget: false, useShootline: true, calculateEnemyRange: true, closestEnemyFirst: true, useLeanShootingSourcesCheck: true, checkNearbyCells: true, out var _, out var _);
			delay = 0;
			return enemyNearby;
		}
		return enemyNearby;
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedOrNull(TargetIndex.A);
		this.FailOnBurningImmobile(TargetIndex.A);
		this.FailOn(() => enemyNearby);
		AddEndCondition(delegate
		{
			if (EnemyNearby(pawn, 35f))
			{
				enemyNearby = false;
				return JobCondition.Succeeded;
			}
			return AdvancedAI_TendUtility.RequireConsciousnessBuff(pawn, Patient) ? JobCondition.Ongoing : JobCondition.Succeeded;
		});
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.InteractionCell);
		Toil toil = Toils_General.Wait((int)(1f / pawn.GetStatValue(StatDefOf.MedicalTendSpeed) * 600f)).FailOnCannotTouch(TargetIndex.A, PathEndMode.InteractionCell).WithProgressBarToilDelay(TargetIndex.A)
			.PlaySustainerOrSound(SoundDefOf.Interact_Tend);
		toil.initAction = delegate
		{
			HediffDef hediffDef = AdvancedAI_TendUtility.CureDef(toil.actor.Faction);
			if (hediffDef != null && !Patient.health.hediffSet.HasHediff(hediffDef))
			{
				Patient.health.AddHediff(hediffDef);
			}
		};
		toil.activeSkill = () => SkillDefOf.Medicine;
		toil.tickAction = delegate
		{
			if (pawn.IsHashIntervalTick(100) && !pawn.Position.Fogged(pawn.Map))
			{
				FleckMaker.ThrowMetaIcon((pawn == Patient) ? pawn.Position : Patient.Position, pawn.Map, FleckDefOf.HealingCross);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		yield return toil;
	}

	public override void Notify_DamageTaken(DamageInfo dinfo)
	{
		base.Notify_DamageTaken(dinfo);
		if (dinfo.Def.ExternalViolenceFor(pawn))
		{
			pawn.jobs.CheckForJobOverride(0f);
		}
	}
}

