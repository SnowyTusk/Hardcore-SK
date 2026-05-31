using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public class JobDriver_AITend : JobDriver
{
	private bool usesMedicine;

	private const int BaseTendDuration = 600;

	private const int TicksBetweenSelfTendMotes = 100;

	public static int maxDelay = 60;

	public static int delay = 0;

	public static bool enemyNearby = false;

	protected Thing MedicineUsed => job.targetB.Thing;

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

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref usesMedicine, "usesMedicine", defaultValue: false);
	}

	public override void Notify_Starting()
	{
		base.Notify_Starting();
		usesMedicine = MedicineUsed != null;
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		if (Patient != null && Patient != pawn && !pawn.Reserve(Patient, job, 1, -1, null, errorOnFailed: false))
		{
			if (SkyAiCore.Settings.debugLog)
			{
				Log.Message($"{pawn} {pawn.Position}: AITend job. TryMakePreToilReservations: Patient reservation: {Patient} failed. Job failed.");
			}
			return false;
		}
		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
		this.FailOn(() => enemyNearby);
		AddEndCondition(delegate
		{
			if (EnemyNearby(pawn, 35f))
			{
				enemyNearby = false;
				return JobCondition.Succeeded;
			}
			return AdvancedAI_TendUtility.HasHediffsNeedingTend(Patient) ? JobCondition.Ongoing : JobCondition.Succeeded;
		});
		this.FailOnAggroMentalState(TargetIndex.A);
		Toil takeMedicine = TakeMedicineFromInventory(Patient, MedicineUsed);
		yield return takeMedicine;
		PathEndMode interactionCell = ((Patient == pawn) ? PathEndMode.OnCell : PathEndMode.InteractionCell);
		Toil gotoToil = Toils_Goto.GotoThing(TargetIndex.A, interactionCell);
		yield return gotoToil;
		Toil toil = Toils_General.Wait((int)(1f / pawn.GetStatValue(StatDefOf.MedicalTendSpeed) * 600f)).FailOnCannotTouch(TargetIndex.A, interactionCell).WithProgressBarToilDelay(TargetIndex.A)
			.PlaySustainerOrSound(SoundDefOf.Interact_Tend);
		int type = 2;
		PawnPosture posture = AdvancedAI.LayingOnGround(type);
		if (Patient != null && pawn != Patient && !Patient.Downed)
		{
			toil.initAction = delegate
			{
				if (pawn.Position.z > Patient.Position.z || pawn.Position.z < Patient.Position.z)
				{
					Patient.Rotation = Rot4.West;
				}
				Patient.jobs.posture = posture;
			};
		}
		if (SkyAiCore.Settings.layingOnGroundOnSelfTend && pawn == Patient)
		{
			toil.initAction = delegate
			{
				pawn.Rotation = Rot4.West;
				pawn.jobs.posture = posture;
			};
		}
		toil.activeSkill = () => SkillDefOf.Medicine;
		toil.tickAction = delegate
		{
			if (pawn.IsHashIntervalTick(100) && !pawn.Position.Fogged(pawn.Map))
			{
				FleckMaker.ThrowMetaIcon((pawn == Patient) ? pawn.Position : Patient.Position, pawn.Map, FleckDefOf.HealingCross);
			}
		};
		yield return toil;
		yield return FinalizeTend(Patient);
		if (usesMedicine)
		{
			Toil toil2 = new Toil();
			toil2.initAction = delegate
			{
				if (MedicineUsed.DestroyedOrNull())
				{
					JumpToToil(takeMedicine);
				}
			};
			yield return toil2;
		}
		yield return Toils_Jump.Jump(gotoToil);
	}

	public override void Notify_DamageTaken(DamageInfo dinfo)
	{
		base.Notify_DamageTaken(dinfo);
		if (dinfo.Def.ExternalViolenceFor(pawn) && pawn == Patient)
		{
			pawn.jobs.CheckForJobOverride(0f);
		}
	}

	public static Toil TakeMedicineFromInventory(Pawn patient, Thing thing)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.GetActor();
			if (thing == null || actor.carryTracker.CarriedThing == null)
			{
				thing = AdvancedAI_TendUtility.StartCarryMedicine(actor, patient, takeMedicine: true);
				actor.CurJob.SetTarget(TargetIndex.B, thing);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil FinalizeTend(Pawn patient)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Medicine medicine = (Medicine)actor.CurJob.targetB.Thing;
			if (actor.carryTracker.CarriedThing == null)
			{
				medicine = (Medicine)AdvancedAI_TendUtility.StartCarryMedicine(actor, patient, takeMedicine: true);
			}
			float num = (patient.RaceProps.Animal ? 175f : 500f);
			float num2 = medicine?.def.MedicineTendXpGainFactor ?? 0.5f;
			actor.skills.Learn(SkillDefOf.Medicine, num * num2);
			TendUtility.DoTend(actor, patient, medicine);
			if (SkyAiCore.Settings.debugLog)
			{
				Log.Message($"{actor} {actor.Position}: AITend job. FinalizeTend. DoTend.");
			}
			HediffDef hediffDef = AdvancedAI_TendUtility.CureDef(actor.Faction);
			if (SkyAiCore.Settings.enemyDoctorWillAddСonsciousnessBuff && hediffDef != null && !patient.health.hediffSet.HasHediff(hediffDef) && !patient.RaceProps.Animal)
			{
				patient.health.AddHediff(hediffDef);
			}
			if (medicine != null && medicine.Destroyed)
			{
				actor.CurJob.SetTarget(TargetIndex.B, LocalTargetInfo.Invalid);
			}
			if (actor.carryTracker.CarriedThing != null && !actor.carryTracker.innerContainer.TryTransferToContainer(actor.carryTracker.CarriedThing, actor.inventory.innerContainer))
			{
				actor.carryTracker.TryDropCarriedThing(actor.Position, actor.carryTracker.CarriedThing.stackCount, ThingPlaceMode.Near, out var _);
			}
			if (toil.actor.CurJob.endAfterTendedOnce)
			{
				actor.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}

