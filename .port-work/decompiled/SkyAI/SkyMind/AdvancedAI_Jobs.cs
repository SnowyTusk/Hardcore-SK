using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using SK;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_Jobs
{
	public static Job MainPassBlockerJob(Pawn pawn, Thing blocker, IntVec3 cellBeforeBlocker, Verb verb)
	{
		if (AdvancedAI.DangerousNonLOSTarget(pawn, (Building)blocker) || (blocker != null && AdvancedAI.CellReservedForMainBlow(pawn).Contains(cellBeforeBlocker)))
		{
			if (!pawn.CanReserveAndReach(blocker, PathEndMode.ClosestTouch, Danger.Deadly))
			{
				blocker = AdvancedAI.MeleeTrashBuilding(blocker.Position, pawn, 16f, 0f);
			}
			if (blocker != null)
			{
				if (SkyAiCore.SelectedPawnDebug(pawn))
				{
					if (SkyAiCore.Settings.debugLog)
					{
						Log.Message($"{pawn} {pawn.Position}: Siege AI. MainPassBlockerJob. newMainTarget3: {blocker} {blocker.Position} cellBeforeBlocker: {cellBeforeBlocker}");
					}
					if (SkyAiCore.Settings.debugTargets)
					{
						Log.Message($"{pawn} {pawn.Position} Siege AI. MainPassBlockerJob. attack building6: {blocker} : {blocker.Position} cellBeforeBlocker: {cellBeforeBlocker}");
						pawn.Map.debugDrawer.FlashCell(blocker.Position, 0.45f, "M7", SkyAiCore.Settings.flashCellDelay);
					}
				}
				if (!pawn.CanReserve(blocker))
				{
					return WaitNearJob(pawn, pawn.Position);
				}
				Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, blocker);
				job.ignoreDesignations = true;
				job.expiryInterval = AdvancedAI.CombatInterval(pawn, blocker.Position);
				job.checkOverrideOnExpire = true;
				return job;
			}
		}
		else if (blocker != null)
		{
			if (blocker is Building building && verb != null && cellBeforeBlocker.DistanceTo(blocker.Position) <= verb.verbProps.minRange)
			{
				IntRange distance = new IntRange(Mathf.RoundToInt(AdvancedAI.MinDistance(pawn, verb)), Mathf.Max(25, Mathf.RoundToInt(AdvancedAI.EffectiveRange(pawn))));
				IntVec3 intVec = AdvancedAI.NewCellPositionNearBuilding(pawn, building, verb, distance, coverRequired: false);
				if (intVec.IsValid)
				{
					if (!pawn.CanReserve(intVec) || intVec == pawn.Position)
					{
						return WaitNearJob(pawn, pawn.Position);
					}
					if (SkyAiCore.SelectedPawnDebug(pawn) && SkyAiCore.Settings.debugPath)
					{
						Log.Message($"{pawn} {pawn.Position}: Siege AI. MainPassBlockerJob. Destroyer Goto1 to {intVec}");
						pawn.Map.debugDrawer.FlashCell(cellBeforeBlocker, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
					}
					Job job2 = JobMaker.MakeJob(JobDefOf.Goto, intVec);
					job2.expiryInterval = AdvancedAI.CombatInterval(pawn, building.Position);
					job2.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
					job2.checkOverrideOnExpire = true;
					job2.collideWithPawns = true;
					return job2;
				}
				if (!pawn.CanReserve(cellBeforeBlocker) || cellBeforeBlocker == pawn.Position)
				{
					return WaitNearJob(pawn, pawn.Position);
				}
				if (SkyAiCore.SelectedPawnDebug(pawn) && SkyAiCore.Settings.debugPath)
				{
					Log.Message($"{pawn} {pawn.Position}: Siege AI. MainPassBlockerJob. Destroyer Goto2 to {cellBeforeBlocker}");
					pawn.Map.debugDrawer.FlashCell(cellBeforeBlocker, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
				}
				Job job3 = JobMaker.MakeJob(JobDefOf.Goto, cellBeforeBlocker);
				job3.expiryInterval = AdvancedAI.CombatInterval(pawn, cellBeforeBlocker);
				job3.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
				job3.checkOverrideOnExpire = true;
				job3.collideWithPawns = true;
				return job3;
			}
			Job job4 = PassBlockerJob(pawn, blocker, cellBeforeBlocker, verb);
			if (job4 != null)
			{
				if (!pawn.CanReserve(blocker))
				{
					return WaitNearJob(pawn, pawn.Position);
				}
				if (SkyAiCore.SelectedPawnDebug(pawn))
				{
					if (SkyAiCore.Settings.debugTargets)
					{
						Log.Message($"{pawn} {pawn.Position}: Siege AI. MainPassBlockerJob. PassBlockerJob on {blocker}");
						pawn.Map.debugDrawer.FlashCell(blocker.Position, 0.5f, "M1", SkyAiCore.Settings.flashCellDelay);
					}
					if (SkyAiCore.Settings.debugPath)
					{
						Log.Message($"{pawn} {pawn.Position}: Siege AI. MainPassBlockerJob. PassBlockerJob on {cellBeforeBlocker}");
						pawn.Map.debugDrawer.FlashCell(cellBeforeBlocker, 0.35f, null, SkyAiCore.Settings.flashCellDelay);
					}
				}
				return job4;
			}
		}
		return null;
	}

	public static Job PassBlockerJob(Pawn pawn, Thing blocker, IntVec3 cellBeforeBlocker, Verb verb)
	{
		bool flag = SkyAiCore.Settings.canMineMineables;
		bool flag2 = SkyAiCore.Settings.canMineNonMineables;
		if (StatDefOf.MiningSpeed.Worker.IsDisabledFor(pawn))
		{
			flag = false;
			flag2 = false;
		}
		if (blocker.def.mineable)
		{
			if (flag)
			{
				return MineOrWaitJob(pawn, blocker, cellBeforeBlocker);
			}
			return MeleeOrWaitJob(pawn, blocker, cellBeforeBlocker);
		}
		if (verb != null && verb.IsMeleeAttack && verb.verbProps.range > 8f && verb.verbProps.ai_IsBuildingDestroyer && AdvancedAI.CanSetFireOnTarget(pawn, blocker))
		{
			if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Siege AI. PassBlockerJob. Blocker pos: {blocker.Position} cellBeforeBlocker: {cellBeforeBlocker} dist: {cellBeforeBlocker.DistanceTo(blocker.Position)} min: {AdvancedAI.MinDistance(pawn, verb)} result: {cellBeforeBlocker.DistanceTo(blocker.Position) > AdvancedAI.MinDistance(pawn, verb)}");
			}
			Job job = JobMaker.MakeJob(verb.verbProps.ai_IsWeapon ? JobDefOf.AttackStatic : JobDefOf.UseVerbOnThing);
			job.targetA = blocker;
			job.verbToUse = verb;
			if (verb.verbProps.ai_IsWeapon)
			{
				job.endIfCantShootTargetFromCurPos = true;
			}
			job.expiryInterval = AdvancedAI.CombatInterval(pawn, blocker.Position);
			return job;
		}
		if (flag2)
		{
			return MineOrWaitJob(pawn, blocker, cellBeforeBlocker);
		}
		return MeleeOrWaitJob(pawn, blocker, cellBeforeBlocker);
	}

	public static Job MeleeOrWaitJob(Pawn pawn, Thing blocker, IntVec3 cellBeforeBlocker)
	{
		List<IntVec3> list = AdvancedAI.CellReservedForMainBlow(pawn);
		if (blocker != null && (AdvancedAI.DangerousNonLOSTarget(pawn, (Building)blocker) || (!list.NullOrEmpty() && list.Count > 0 && list.Contains(blocker.Position))))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn) && list.Contains(blocker.Position))
			{
				Log.Message($"{pawn} {pawn.Position}: reservedCells not null. Count: {list.Count}");
			}
			Building building = AdvancedAI.MeleeTrashBuilding(blocker.Position, pawn, 20f, 3f);
			if (building != null)
			{
				if (!pawn.CanReserve(building))
				{
					return WaitNearJob(pawn, pawn.Position);
				}
				Job job = JobMaker.MakeJob(JobDefOf.AttackMelee, building);
				job.ignoreDesignations = true;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job.checkOverrideOnExpire = true;
				return job;
			}
		}
		if (!pawn.CanReserve(blocker))
		{
			return WaitNearJob(pawn, cellBeforeBlocker);
		}
		Job job2 = JobMaker.MakeJob(JobDefOf.AttackMelee, blocker);
		job2.ignoreDesignations = true;
		job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
		job2.checkOverrideOnExpire = true;
		return job2;
	}

	private static Job MineOrWaitJob(Pawn pawn, Thing blocker, IntVec3 cellBeforeBlocker)
	{
		List<IntVec3> list = AdvancedAI.CellReservedForMainBlow(pawn);
		if (blocker != null && (AdvancedAI.DangerousNonLOSTarget(pawn, (Building)blocker) || (!list.NullOrEmpty() && list.Count > 0 && list.Contains(blocker.Position))))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn) && list.Contains(blocker.Position))
			{
				Log.Message($"{pawn} {pawn.Position}: reservedCells not null. Count: {list.Count}");
			}
			Building building = AdvancedAI.MeleeTrashBuilding(blocker.Position, pawn, 20f, 3f);
			if (building != null)
			{
				if (!pawn.CanReserve(building))
				{
					return WaitNearJob(pawn, pawn.Position);
				}
				Job job = JobMaker.MakeJob(JobDefOf.Mine, building);
				job.ignoreDesignations = true;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job.checkOverrideOnExpire = true;
				return job;
			}
		}
		if (!pawn.CanReserve(blocker))
		{
			return WaitNearJob(pawn, cellBeforeBlocker);
		}
		Job job2 = JobMaker.MakeJob(JobDefOf.Mine, blocker);
		job2.ignoreDesignations = true;
		job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
		job2.checkOverrideOnExpire = true;
		return job2;
	}

	private static Job WaitNearJob(Pawn pawn, IntVec3 cellBeforeBlocker)
	{
		if (!AdvancedAI.DangerousNonLOSTarget(pawn, cellBeforeBlocker, out var _))
		{
			IntVec3 intVec = CellFinder.RandomClosewalkCellNear(cellBeforeBlocker, pawn.Map, 10);
			if (intVec == pawn.Position)
			{
				return JobMaker.MakeJob(JobDefOf.Wait, 40, checkOverrideOnExpiry: true);
			}
			return JobMaker.MakeJob(JobDefOf.Goto, intVec, AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow), checkOverrideOnExpiry: true);
		}
		return JobMaker.MakeJob(JobDefOf.Wait, 80, checkOverrideOnExpiry: true);
	}

	public static Job GetCoverOrMeleeJob(Pawn pawn, Verb verb, Thing blocker, IntVec3 cellBeforeBlocker)
	{
		if (!AdvancedAI.DangerousNonLOSTarget(pawn, cellBeforeBlocker, out var _) && AdvancedAI_CoverUtility.CoverRequired(pawn, cellBeforeBlocker, 2f, 3))
		{
			if (AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, cellBeforeBlocker, Mathf.RoundToInt(Mathf.Max(10f, verb.verbProps.range * 0.5f)), 3f, distanceRequired: true, useCover: false, useLineOfSight: true, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out var coverPosition))
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using GetCoverOrMeleeJob going to coverJob on: {coverPosition}");
					pawn.Map.debugDrawer.FlashCell(coverPosition, 0.45f, "ELC", SkyAiCore.Settings.flashCellDelay);
				}
				if (coverPosition.IsValid)
				{
					return GetCoverJob(pawn, coverPosition, cellBeforeBlocker, AdvancedAI.ExpireInterval.fast);
				}
			}
		}
		else if (blocker != null)
		{
			Job job = MeleeOrWaitJob(pawn, blocker, cellBeforeBlocker);
			if (job != null && blocker != null)
			{
				if (SkyAiCore.Settings.debugTargets && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} from using GetCoverOrMeleeJob going melee attack");
					pawn.Map.debugDrawer.FlashCell(cellBeforeBlocker, 0.45f, "ELM", SkyAiCore.Settings.flashCellDelay);
				}
				return job;
			}
		}
		return null;
	}

	public static Job GetCoverJob(Pawn pawn, IntVec3 position, IntVec3 focusCell, AdvancedAI.ExpireInterval interval, bool ignoreFocusCellMinDistance = false, bool isReserved = false, bool useCheckOverrideOnExpire = true)
	{
		if (pawn.kindDef.aiAvoidCover)
		{
			return null;
		}
		if (isReserved)
		{
			ignoreFocusCellMinDistance = true;
		}
		if (!focusCell.IsValid)
		{
			LocalTargetInfo enemyTarget = AdvancedAI.GetEnemyTarget(pawn, checkForLineOfSight: false, checkDutyCell: true);
			if (enemyTarget != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Cover job decisions. FocusCell is not valid. GetEnemyTarget. New target is: {enemyTarget} {enemyTarget.Cell}");
				}
				focusCell = enemyTarget.Cell;
			}
		}
		float num = (focusCell.IsValid ? pawn.Position.DistanceTo(focusCell) : 0f);
		if (!ignoreFocusCellMinDistance)
		{
			float num2 = AdvancedAI.PrimaryWeaponRange(pawn);
			float num3 = 55f;
			if (AdvancedAI.IsRaidLeaderOrSquadCommander(pawn) && num2 < num3)
			{
				num2 = Math.Max(num3, num2);
			}
			bool flag = num2 < num;
			if (flag)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Cover job decisions. Too long distance to focus cell. Return. Range/MinRange: {num2}/{num3} longDistanceToFocusCell: {flag}");
				}
				return null;
			}
		}
		bool flag2 = AdvancedAI_CoverUtility.IsCovered(pawn, focusCell);
		int num4 = (int)AccessTools.Field(typeof(Pawn_PathFollower), "lastMovedTick").GetValue(pawn.pather);
		bool flag3 = Find.TickManager.TicksGame - num4 <= 300;
		bool flag4 = AdvancedAI.IsDangerousCoverPosition(pawn, position);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Cover job decisions. isCovered: {flag2} movedRecently: {Find.TickManager.TicksGame - num4}/{300}/{flag3} IsDangerousPosition: {flag4} focuscell: {focusCell} My distance to focus cell: {num}");
		}
		if (pawn.Position != position && !flag4)
		{
			Job job = JobMaker.MakeJob(JobDefOf.Goto, position);
			job.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
			job.canUseRangedWeapon = true;
			if (useCheckOverrideOnExpire)
			{
				job.checkOverrideOnExpire = true;
				job.expiryInterval = AdvancedAI.CombatInterval(pawn, focusCell, num);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Cover job. Moving to position {position} focuscell: {focusCell} my distance to new position: {pawn.Position.DistanceTo(position)} Distance from pos to focus cell: {position.DistanceTo(focusCell)}");
			}
			return job;
		}
		if (isReserved && AdvancedAI_CoverUtility.IsCovered(pawn, focusCell, distanceRequired: true, useCover: false))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: is reserved and waiting in covered position. shouldNotBeReserved?");
			}
			CompDoctorRole comp = pawn.GetComp<CompDoctorRole>();
			if (comp == null || comp.treatmentType != CompDoctorRole.TreatmentType.remote || (comp.Patient != null && (comp.Patient == null || AdvancedAI.IsActivePawn(comp.Patient))))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: is reserved and waiting in covered position.");
				}
				if (pawn.Position == position)
				{
					Job job2 = JobMaker.MakeJob(JobDefOf.Wait, position);
					job2.canUseRangedWeapon = true;
					job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
					job2.checkOverrideOnExpire = true;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Cover job. Already covered reserved for treatment. Wait on: {position} focuscell: {focusCell} distance: {position.DistanceTo(focusCell)} IsDangerousPosition: {flag4}");
					}
					return job2;
				}
				Job job3 = JobMaker.MakeJob(JobDefOf.Goto, position);
				job3.canUseRangedWeapon = true;
				job3.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job3.checkOverrideOnExpire = true;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Cover job. Move to reserved for treatment position: {position} focuscell: {focusCell} distance: {position.DistanceTo(focusCell)} IsDangerousPosition: {flag4}");
				}
				return job3;
			}
		}
		if (AdvancedAI.CellAlreadyOccupied(pawn, pawn.Position))
		{
			IntVec3 intVec = CellFinder.RandomClosewalkCellNear(pawn.Position, pawn.Map, 3, (IntVec3 cell) => cell.Standable(pawn.Map) && !cell.ContainsStaticFire(pawn.Map));
			Job job4 = JobMaker.MakeJob(JobDefOf.Goto, intVec);
			job4.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
			job4.canUseRangedWeapon = true;
			if (useCheckOverrideOnExpire)
			{
				job4.checkOverrideOnExpire = true;
				job4.expiryInterval = AdvancedAI.CombatInterval(pawn, focusCell, num);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Cover job. Somebody bothers me. Moving to near position {intVec}");
			}
			return job4;
		}
		if (!flag4)
		{
			if (position == pawn.Position)
			{
				if (pawn.Position.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(pawn.Position, pawn, pawn.Drafted))
				{
					Job job5 = JobMaker.MakeJob(JobDefOf.Wait_Combat, position);
					job5.canUseRangedWeapon = true;
					job5.expiryInterval = AdvancedAI.Interval(interval);
					job5.checkOverrideOnExpire = true;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Cover job. Already covered on: {position} focuscell: {focusCell} distance: {position.DistanceTo(focusCell)} IsDangerousPosition: {flag4}");
					}
					return job5;
				}
				return null;
			}
			Job job6 = JobMaker.MakeJob(JobDefOf.Goto, position);
			job6.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
			job6.canUseRangedWeapon = true;
			if (useCheckOverrideOnExpire)
			{
				job6.checkOverrideOnExpire = true;
				job6.expiryInterval = AdvancedAI.CombatInterval(pawn, focusCell, num);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Cover job. Moving to position: {position} IsDangerousPosition: {flag4}");
			}
			return job6;
		}
		if (pawn.Position.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(pawn.Position, pawn, pawn.Drafted))
		{
			Job job7 = JobMaker.MakeJob(JobDefOf.Wait_Combat, pawn.Position);
			job7.canUseRangedWeapon = true;
			job7.expiryInterval = AdvancedAI.Interval(interval);
			job7.checkOverrideOnExpire = true;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Cover job on current position: {pawn.Position} focuscell: {focusCell} distance: {pawn.Position.DistanceTo(focusCell)} IsDangerousPosition: {flag4}");
			}
			return job7;
		}
		return null;
	}

	public static Job EscapeExplosionJob(Pawn pawn)
	{
		if ((int)pawn.RaceProps.intelligence < 2)
		{
			return null;
		}
		if (pawn.mindState.knownExploder == null)
		{
			return null;
		}
		if (!pawn.mindState.knownExploder.Spawned)
		{
			pawn.mindState.knownExploder = null;
			return null;
		}
		if (PawnUtility.PlayerForcedJobNowOrSoon(pawn))
		{
			return null;
		}
		Thing knownExploder = pawn.mindState.knownExploder;
		if ((float)(pawn.Position - knownExploder.Position).LengthHorizontalSquared > 81f)
		{
			return null;
		}
		if (!RCellFinder.TryFindDirectFleeDestination(knownExploder.Position, 9f, pawn, out var result))
		{
			return null;
		}
		if (result.Equals(pawn.Position))
		{
			return null;
		}
		Job job = JobMaker.MakeJob(JobDefOf.Goto, result);
		LocomotionUrgency locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
		job.locomotionUrgency = locomotionUrgency;
		return job;
	}

	public static Job GetTendJob(Pawn pawn, IntVec3 position, Pawn patient)
	{
		if (!AdvancedAI.IsActivePawn(pawn))
		{
			return null;
		}
		if (AdvancedAI.IsValidLoc(position))
		{
			IntVec3 result = position;
			if (patient != null && position == patient.Position)
			{
				AdvancedAI.TryFindGoodAdjacentSpotToTouch(pawn, position, out result);
			}
			if (pawn.Position != result)
			{
				Job tendJob = JobMaker.MakeJob(JobDefOfAI.AITend, patient);
				CompDoctorRole compDoctorRole = pawn.TryGetComp<CompDoctorRole>();
				bool flag = compDoctorRole != null && compDoctorRole.treatmentType == CompDoctorRole.TreatmentType.standart;
				if (!pawn.jobs.jobQueue.Any((QueuedJob q) => q.job == tendJob) && flag)
				{
					if ((SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn)) || SkyAiCore.SelectedPawnDebug(patient))
					{
						Log.Message($"{pawn} {pawn.Position} is Doctor. Patient: {patient} on distance. Add jobQueue.EnqueueLast: JobDefOfAI.AITend");
					}
					pawn.jobs.ClearQueuedJobs();
					pawn.jobs.jobQueue.EnqueueLast(tendJob);
				}
				Job job = JobMaker.MakeJob(JobDefOf.Goto, result);
				job.checkOverrideOnExpire = true;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Tend job. Moving to position {result} for treatment. My distance to cell: {pawn.Position.DistanceTo(result)}");
				}
				return job;
			}
		}
		if (patient != null && patient != pawn)
		{
			if (AdvancedAI_TendUtility.HasHediffsNeedingTend(patient) && pawn.CanReserve(patient, 1, -1, null, ignoreOtherReservations: true))
			{
				if (!AdvancedAI.IsValidLoc(position))
				{
					Thing thing = AdvancedAI_TendUtility.StartCarryMedicine(pawn, patient, takeMedicine: false);
					if (thing != null)
					{
						if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(patient)))
						{
							Log.Message($"{pawn} {pawn.Position}: Tend job. Position is not valid. Tend patient: {patient} with medicine: {thing}");
						}
						return JobMaker.MakeJob(JobDefOfAI.AITend, patient, thing);
					}
					if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(patient)))
					{
						Log.Message($"{pawn} {pawn.Position}: Tend job. Position is not valid. Tend patient without medicine: {patient}");
					}
					return JobMaker.MakeJob(JobDefOfAI.AITend, patient);
				}
				Thing thing2 = AdvancedAI_TendUtility.StartCarryMedicine(pawn, patient, takeMedicine: false);
				if (thing2 != null)
				{
					if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(patient)))
					{
						Log.Message($"{pawn} {pawn.Position}: Tend job. Position is valid. Tend patient: {patient} with medicine: {thing2}");
					}
					return JobMaker.MakeJob(JobDefOfAI.AITend, patient, thing2);
				}
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(patient)))
				{
					Log.Message($"{pawn} {pawn.Position}: Tend job. Position is valid. Tend patient without medicine: {patient}");
				}
				return JobMaker.MakeJob(JobDefOfAI.AITend, patient);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Tend job. Can't start tend bcs already hase same job or failed to reserve patient: {patient}");
			}
		}
		if (AdvancedAI_TendUtility.IsReadyForSelfTend(pawn) && !AdvancedAI_TendUtility.HasAlreadyStartTendJob(pawn, checkBuffJob: false) && AdvancedAI_TendUtility.HasHediffsNeedingTend(pawn))
		{
			Job job2 = JobMaker.MakeJob(JobDefOfAI.AITend, pawn);
			if (job2 != null)
			{
				job2.reactingToMeleeThreat = true;
				job2.canUseRangedWeapon = true;
				job2.endAfterTendedOnce = true;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Tend job. Tend self on: {position}");
				}
				return job2;
			}
			return null;
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Tend job. Waiting for self tend on: {pawn.Position}");
		}
		Job job3 = JobMaker.MakeJob(JobDefOf.Wait_Combat, pawn.Position);
		job3.canUseRangedWeapon = true;
		job3.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
		job3.checkOverrideOnExpire = true;
		return job3;
	}

	public static Job GetTreatmentReservationJob(Pawn pawn)
	{
		Pawn pawn2 = AdvancedAI_TendUtility.ClosestDoctor(pawn);
		if (pawn2 != null)
		{
			CompDoctorRole compDoctorRole = pawn2.TryGetComp<CompDoctorRole>();
			if (compDoctorRole != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Reservation Job. Trying to reserve doctor {pawn2}.");
				}
				if (compDoctorRole.Patient != null && compDoctorRole.Patient == pawn)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Reservation Job. Already reserved doctor: {pawn2}. TreatmentType: {compDoctorRole.GetTreatmentType}");
					}
					return GetTreatmentJob(pawn);
				}
				if (!compDoctorRole.Reserved)
				{
					pawn2.TryGetComp<CompDoctorRole>().patient = pawn;
					pawn2.TryGetComp<CompDoctorRole>().treatmentType = CompDoctorRole.TreatmentType.remote;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Reservation Job. Reserve {pawn2} success. TreatmentType: {compDoctorRole.GetTreatmentType}");
					}
					return GetTreatmentJob(pawn);
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Reservation Job. Problem with doctor reservation.");
				}
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Reservation Job return null.");
		}
		return null;
	}

	public static Job GetTreatmentJob(Pawn pawn)
	{
		Pawn pawn2 = AdvancedAI_TendUtility.ClosestDoctor(pawn);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Treatment Job. Check for doctor first!");
		}
		if (pawn2 != null)
		{
			try
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Treatment Job. Closest doctor found: {pawn2} {pawn2.Position}");
				}
				AdvancedAI.TryFindGoodAdjacentSpotToTouch(pawn, pawn2.Position, out var result);
				if (pawn.Position != result)
				{
					IntVec3 cell = AdvancedAI.GetEnemyTarget(pawn2, checkForLineOfSight: false, checkDutyCell: true).Cell;
					if (pawn2.pather.MovingNow && (!AdvancedAI_CoverUtility.IsCovered(pawn2, cell) || pawn.Position.DistanceTo(pawn.mindState.duty.focus.Cell) > 70f))
					{
						int num = Mathf.RoundToInt(pawn2.Position.DistanceTo(pawn.Position) + 1f);
						if (!AdvancedAI_CoverUtility.GetCoverCloserToAllyFrom(pawn2, pawn2.Position, num, distanceRequired: true, useRandValue: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: true, out var coverPosition, pawn) && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: Treatment Job. GetCoverCloserToAllyFrom failed. doctor meeting position: {coverPosition}");
						}
						if (pawn2.jobs.curJob != null)
						{
							pawn2.jobs.StopAll();
							pawn2.jobs.ClearQueuedJobs();
						}
						if ((SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn)) || SkyAiCore.SelectedPawnDebug(pawn2))
						{
							Log.Message($"{pawn} {pawn.Position}: Treatment Job. Force move doctor to doctorCoverPosition: {coverPosition}");
						}
						Job coverJob = GetCoverJob(pawn2, coverPosition, cell, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance: true, isReserved: true);
						if (coverJob != null)
						{
							pawn2.jobs.StartJob(coverJob, JobCondition.InterruptForced);
						}
					}
					else if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn2, cell, 10f, 0f, distanceRequired: true, useCover: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out result) && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Treatment Job. GetCoverPositionFrom failed. doctorPosition: {result}");
					}
					if (pawn.CurJob != null)
					{
						pawn.jobs.StopAll();
						pawn.jobs.ClearQueuedJobs();
					}
					Job job = JobMaker.MakeJob(JobDefOf.Goto, result);
					job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Treatment Job. Moving to position {result} for treatment. Doctor: {pawn2} my distance to doctor: {pawn.Position.DistanceTo(pawn2.Position)} doctorCoverPosition: {result}");
					}
					return job;
				}
				Job job2 = JobMaker.MakeJob(JobDefOf.Wait_Combat, pawn.Position);
				job2.canUseRangedWeapon = true;
				job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.slow);
				job2.checkOverrideOnExpire = true;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: Treatment Job. Waiting for medical help on: {pawn.Position}");
				}
				return job2;
			}
			catch (Exception arg)
			{
				Log.Error($"{pawn} {pawn.Position} : GetTreatmentJob: part exception: {arg}");
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Treatment Job. For some reason return null.");
		}
		return null;
	}

	public static Job GetEvacuateLeavingJob(Pawn pawn, IntVec3 exitSpot, bool useExitMap, bool resqueClosestAlly, bool carryAllyCorpse)
	{
		if (SK_Utility.isMechanical(pawn) || AdvancedAI.HasFobbidenFaction(pawn))
		{
			return null;
		}
		if (pawn.Faction != null && !pawn.Faction.IsPlayer && !pawn.Faction.def.autoFlee && pawn.Faction.neverFlee)
		{
			return null;
		}
		if (AdvancedAI.UnableMoveFast(pawn))
		{
			return null;
		}
		if (pawn.RaceProps.intelligence != Intelligence.Humanlike)
		{
			return null;
		}
		if (pawn.CurJobDef == JobDefOf.Steal)
		{
			return null;
		}
		if (resqueClosestAlly || !exitSpot.IsValid)
		{
			return null;
		}
		if (AdvancedAI.IsUniquePawn(pawn) || AdvancedAI.IsRaidLeaderOrSquadCommander(pawn))
		{
			return null;
		}
		if (useExitMap && pawn.CurJob != null && !pawn.CurJob.exitMapOnArrival)
		{
			AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: false);
		}
		Pawn pawn2 = null;
		Corpse corpse = null;
		int num = 10;
		List<IntVec3> list = AdvancedAI.LeavingFromCells(pawn, 10);
		for (int i = 0; i < list.Count; i++)
		{
			if (i == 0)
			{
				num = 4;
			}
			if (i == 1)
			{
				num = 7;
			}
			if (i == 2)
			{
				num = 10;
			}
			if (i > 2)
			{
				num = 15;
			}
			List<IntVec3> list2 = (from c in GenRadial.RadialCellsAround(list[i], num, useCenter: true)
				where c.InBounds(pawn.Map)
				select c).ToList();
			for (int num2 = 0; num2 < list2.Count(); num2++)
			{
				foreach (Thing thing in list2[num2].GetThingList(pawn.Map))
				{
					if (thing is Corpse { InnerPawn: not null } corpse2 && corpse2.InnerPawn.Faction != null && corpse2.InnerPawn.Faction == pawn.Faction && pawn.CanReserve(corpse2))
					{
						corpse = corpse2;
					}
					if (thing is Pawn pawn3 && pawn3 != null && pawn3.Downed && pawn3.Faction != null && pawn3.Faction == pawn.Faction && pawn.CanReserve(pawn3))
					{
						pawn2 = pawn3;
						break;
					}
				}
			}
		}
		if (pawn2 != null)
		{
			Job job = JobMaker.MakeJob(JobDefOf.Steal);
			job.targetA = pawn2;
			job.targetB = exitSpot;
			job.count = 1;
			job.exitMapOnArrival = true;
			job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Evacuate Leaving Job. Evacuating: {pawn2}");
			}
			return job;
		}
		if (carryAllyCorpse && corpse != null)
		{
			Job job2 = JobMaker.MakeJob(JobDefOf.Steal);
			job2.targetA = corpse;
			job2.targetB = exitSpot;
			job2.count = 1;
			job2.exitMapOnArrival = true;
			job2.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Evacuate Leaving Job. Evacuating with corse: {corpse}");
			}
			return job2;
		}
		return null;
	}

	public static Job EvacuateSpecialPawnJob(Pawn pawn, Pawn patient)
	{
		if (SK_Utility.isMechanical(pawn) || AdvancedAI.HasFobbidenFaction(pawn))
		{
			return null;
		}
		if (pawn.RaceProps.intelligence != Intelligence.Humanlike)
		{
			return null;
		}
		if (AdvancedAI.UnableMoveFast(pawn))
		{
			return null;
		}
		if (pawn.CurJobDef == JobDefOf.Steal)
		{
			return null;
		}
		if (AdvancedAI.HarmedRecently(pawn) && pawn.Position.DistanceTo(patient.Position) >= 4f)
		{
			return null;
		}
		if (!pawn.CanReserveAndReach(patient, PathEndMode.ClosestTouch, Danger.Deadly))
		{
			return null;
		}
		if (!AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out var spot, digOnCantReachMapEdge: false))
		{
			return null;
		}
		if (AdvancedAI.IsUniquePawn(pawn) || AdvancedAI.IsRaidLeaderOrSquadCommander(pawn))
		{
			return null;
		}
		AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: false);
		Job job = JobMaker.MakeJob(JobDefOf.Steal);
		job.targetA = patient;
		job.targetB = spot;
		job.count = 1;
		job.exitMapOnArrival = true;
		job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Evacuate special pawn Job. Evacuating : {patient}");
		}
		return job;
	}

	public static Job EvacuateNearestAllyJob(Pawn pawn, float resqueAllyDistance)
	{
		if (SK_Utility.isMechanical(pawn) || AdvancedAI.HasFobbidenFaction(pawn))
		{
			return null;
		}
		if (pawn.RaceProps.intelligence != Intelligence.Humanlike)
		{
			return null;
		}
		if (pawn.CurJobDef == JobDefOf.Steal)
		{
			return null;
		}
		if (AdvancedAI.UnableMoveFast(pawn))
		{
			return null;
		}
		if (AdvancedAI.IsUniquePawn(pawn) || AdvancedAI.IsRaidLeaderOrSquadCommander(pawn))
		{
			return null;
		}
		if (!AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out var spot, digOnCantReachMapEdge: false))
		{
			return null;
		}
		Pawn pawn2 = (Pawn)GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.Touch, TraverseParms.For(pawn, Danger.Deadly, TraverseMode.ByPawn, false, false, false), resqueAllyDistance, (Predicate<Thing>)isDownedPawn, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false);
		if (pawn2 != null)
		{
			AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee: false);
			Job job = JobMaker.MakeJob(JobDefOf.Steal);
			job.targetA = pawn2;
			job.targetB = spot;
			job.count = 1;
			job.exitMapOnArrival = true;
			job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: Evacuate Nearest Ally Job. Evacuating: {pawn2}");
			}
			return job;
		}
		return null;
		bool isDownedPawn(Thing t)
		{
			Pawn pawn3 = t as Pawn;
			if (pawn3.Downed && pawn3.Faction != null && !pawn3.Faction.IsPlayer && pawn3.Faction == pawn.Faction)
			{
				return pawn.CanReserve(t);
			}
			return false;
		}
	}

	public static Job GetExitJob(Pawn pawn, bool resqueClosestAlly, bool carryAllyCorpse, bool panicFlee)
	{
		if (SK_Utility.isMechanical(pawn) || AdvancedAI.HasFobbidenFaction(pawn))
		{
			return null;
		}
		if (panicFlee && pawn.Faction != null && !pawn.Faction.IsPlayer && !pawn.Faction.def.autoFlee && pawn.Faction.neverFlee)
		{
			return null;
		}
		if (AdvancedAI.IsUniquePawn(pawn))
		{
			return null;
		}
		if (AdvancedAI.HasExitJob(pawn))
		{
			return null;
		}
		if ((pawn.guest != null && pawn.guest.IsPrisoner) || pawn.IsPrisoner || pawn.IsSlave || pawn.Downed)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: is guest and tried to leave from the map. Action prohibited, it could break quests or hospitality AI.");
			}
			return null;
		}
		if (!AdvancedAI_ExitSpotUtility.TryPerfectExitSpot(pawn, out var spot))
		{
			return null;
		}
		pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee);
		AdvancedAI_LordUtility.PawnAddExitLord(pawn, panicFlee);
		if (resqueClosestAlly)
		{
			Job evacuateLeavingJob = GetEvacuateLeavingJob(pawn, spot, useExitMap: false, resqueClosestAlly, carryAllyCorpse);
			if (evacuateLeavingJob != null)
			{
				return evacuateLeavingJob;
			}
		}
		if (pawn.CurJob != null && !pawn.CurJob.exitMapOnArrival)
		{
			pawn.CurJob.Clear();
		}
		Job job = JobMaker.MakeJob(JobDefOf.Goto, spot);
		job.locomotionUrgency = (SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
		job.exitMapOnArrival = true;
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Leave Job.");
		}
		return job;
	}

	public static Job StealToInventoryJob(Pawn pawn)
	{
		bool flag = AdvancedAI.InDangerousCombat(pawn, 30f);
		bool checkRegions = GenAI.InDangerousCombat(pawn);
		List<Thing> list = AdvancedAI.ThingsToSteal(pawn, flag ? 10f : 3f, checkRegions, sort: false);
		list.SortBy((Thing d) => AdvancedAI.GetValue(d) * Mathf.Sqrt(pawn.Position.DistanceTo(d.Position)));
		CompInventory val = ((Thing)pawn).TryGetComp<CompInventory>();
		if (val != null && MassUtility.EncumbrancePercent(pawn) < 0.9f)
		{
			Thing thing = null;
			foreach (Thing item in list)
			{
				if (item != null && !AdvancedAI.PositionUnderCrossfire(pawn, item.Position, null, onlyForRanged: false, useHeavySearch: false) && pawn.CanReach(pawn, PathEndMode.ClosestTouch, Danger.Deadly) && pawn.CanReserve(item))
				{
					thing = item;
					break;
				}
			}
			if (thing != null)
			{
				int count = 0;
				if (val.CanFitInInventory(thing.def, out count, false, false))
				{
					Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, thing);
					job.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
					job.count = count;
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: Steal to Inventory Job. Stealing: {thing}");
					}
					return job;
				}
			}
		}
		return null;
	}

	public static Job TakeThingsOfGroupJob(Pawn pawn, ThingRequestGroup thingRequestGroup, float radius)
	{
		if (AdvancedAI.HasCarryThing(pawn))
		{
			return null;
		}
		if (AdvancedAI.EngagedEnemyRecently(pawn))
		{
			return null;
		}
		CompInventory comp = ((ThingWithComps)pawn).GetComp<CompInventory>();
		float radius2 = (AdvancedAI.InDangerousCombat(pawn, 30f) ? 7f : radius);
		CompDoctorRole compDoctorRole = pawn.TryGetComp<CompDoctorRole>();
		if (compDoctorRole != null)
		{
			Thing thing = AdvancedAI_TendUtility.MedicineInInventory(pawn);
			if (thing != null && thing.stackCount >= 15)
			{
				return null;
			}
			if (!compDoctorRole.DoctorHasMedicine)
			{
				radius2 = 20f;
			}
		}
		if (comp != null)
		{
			Thing thing2 = AdvancedAI.ClosestThing(pawn, thingRequestGroup, radius2);
			if (thing2 != null)
			{
				int b = 0;
				if (comp.CanFitInInventory(thing2.def, out b, false, false))
				{
					Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, thing2);
					job.expiryInterval = 300;
					job.checkOverrideOnExpire = true;
					job.count = Mathf.Min(thing2.stackCount, b);
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: TakeThingsOfGroup Job. Take: {thing2}");
					}
					return job;
				}
			}
		}
		return null;
	}

	public static Job UseCombatEnhancingDrugJob(Pawn pawn, bool onlyIfInDanger)
	{
		if (pawn.IsTeetotaler())
		{
			return null;
		}
		if (AdvancedAI.EngagedEnemyRecently(pawn))
		{
			return null;
		}
		if (AdvancedAI.TakeCombatEnhancingDrugRecently(pawn))
		{
			return null;
		}
		Thing thing = pawn.inventory.FindCombatEnhancingDrug();
		if (thing == null)
		{
			return null;
		}
		if (onlyIfInDanger)
		{
			Lord lord = pawn.GetLord();
			if (lord == null)
			{
				if (!AdvancedAI.HarmedRecently(pawn))
				{
					return null;
				}
			}
			else
			{
				int num = 0;
				int num2 = Mathf.Clamp(lord.ownedPawns.Count / 2, 1, 4);
				for (int i = 0; i < lord.ownedPawns.Count; i++)
				{
					if (AdvancedAI.HarmedRecently(lord.ownedPawns[i]))
					{
						num++;
						if (num >= num2)
						{
							break;
						}
					}
				}
				if (num < num2)
				{
					return null;
				}
			}
		}
		Job job = JobMaker.MakeJob(JobDefOf.Ingest, thing);
		job.count = 1;
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: Use CombatEnhancingDrug Job. Use: {thing}");
		}
		return job;
	}

	public static Job LordFollowJob(Pawn follower, float radius, int expireInterval, bool excludeDoctors, bool necessarilyRangedFollowee, bool excludeLeaders)
	{
		Pawn followeeFromLord = AdvancedAI_FollowUtility.GetFolloweeFromLord(follower, excludeDoctors, necessarilyRangedFollowee);
		if (followeeFromLord == null)
		{
			return null;
		}
		if (!AdvancedAI_FollowUtility.FarEnoughAndPossibleToStartJob(follower, followeeFromLord, radius))
		{
			IntVec3 intVec = RCellFinder.RandomWanderDestFor(follower, follower.Position, 3f, null, PawnUtility.ResolveMaxDanger(follower, Danger.Some));
			if ((double)Rand.Value > 0.5 && intVec.IsValid && follower.Position != intVec)
			{
				Job job = JobMaker.MakeJob(JobDefOf.GotoWander, intVec);
				job.locomotionUrgency = LocomotionUrgency.Walk;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
				job.checkOverrideOnExpire = true;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(follower))
				{
					Log.Message($"{follower} {follower.Position}: LordFollowJob. Go to wonder on pos {intVec}.");
				}
				return job;
			}
			Job job2 = JobMaker.MakeJob(JobDefOf.Wait, follower.Position);
			job2.canUseRangedWeapon = true;
			job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
			job2.checkOverrideOnExpire = true;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(follower))
			{
				Log.Message($"{follower} {follower.Position}: LordFollowJob. Wait on current position.");
			}
			return job2;
		}
		Job job3 = JobMaker.MakeJob(JobDefOf.FollowClose, followeeFromLord);
		job3.expiryInterval = expireInterval;
		job3.checkOverrideOnExpire = true;
		job3.followRadius = radius;
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(follower))
		{
			Log.Message($"{follower} {follower.Position}: LordFollowJob. Start to follow: {followeeFromLord} {followeeFromLord.Position}");
		}
		return job3;
	}

	public static Job WaitSquadCoverJob(Pawn pawn, IntVec3 focusCell, RaidData raidData)
	{
		if (AdvancedAI_SquadUtility.ShouldWaitCoverJob(pawn, focusCell, raidData))
		{
			bool useLineOfSight = GenSight.LineOfSight(pawn.Position, focusCell, pawn.Map);
			int num = AdvancedAI.CalculateDistance(pawn, focusCell, 4, 14);
			if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, num, 0f, distanceRequired: true, useCover: true, useLineOfSight, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out var coverPosition))
			{
				if (pawn.Position.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(pawn.Position, pawn, pawn.Drafted))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: WaitSquadCoverJob. Moving too fast. Wait combat job on current position.");
					}
					Job job = JobMaker.MakeJob(JobDefOf.Wait_Combat, pawn.Position);
					job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
					job.checkOverrideOnExpire = true;
					return job;
				}
				IntVec3 intVec = RCellFinder.RandomWanderDestFor(pawn, pawn.Position, 4f, null, Danger.None);
				if (intVec.IsValid && pawn.Position != intVec)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: WaitSquadCoverJob. Moving too fast. Wander around for a time.");
					}
					Job job2 = JobMaker.MakeJob(JobDefOf.GotoWander, intVec);
					job2.locomotionUrgency = LocomotionUrgency.Walk;
					job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
					job2.checkOverrideOnExpire = true;
					return job2;
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: WaitSquadCoverJob. Moving too fast. Wait-idle on current position.");
				}
				Job job3 = JobMaker.MakeJob(JobDefOf.Wait, pawn.Position);
				job3.canUseRangedWeapon = true;
				job3.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
				job3.checkOverrideOnExpire = true;
				return job3;
			}
			Job coverJob = GetCoverJob(pawn, coverPosition, focusCell, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance: true);
			if (coverJob != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: WaitSquadCoverJob. Moving too fast. Wait cover job on: {coverPosition}");
				}
				return coverJob;
			}
		}
		return null;
	}

	public static Job StealDecisions(Pawn pawn, bool useLeaveJob)
	{
		AdvancedAI_Classes.StealDebug(pawn);
		if (SkyAiCore.Settings.enableStealingMode && pawn.Faction != null && !pawn.Faction.Hidden && pawn.Faction.def.humanlikeFaction && (int)pawn.RaceProps.intelligence >= 2 && !AdvancedAI.HasFobbidenFaction(pawn) && pawn.Faction.HostileTo(Faction.OfPlayer))
		{
			bool flag = AdvancedAI.InDangerousCombat(pawn, 35f);
			Job job = StealToInventoryJob(pawn);
			if (job != null)
			{
				return job;
			}
			if (useLeaveJob)
			{
				RCellFinder.TryFindBestExitSpot(pawn, out var spot);
				if (spot.IsValid && AdvancedAI.TryFindBestItemToSteal(pawn.Position, pawn.Map, flag ? 18f : 4f, out var item, pawn))
				{
					if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} StealDecisions. TryFindBestItemToSteal on: {item.Position}");
						pawn.Map.debugDrawer.FlashCell(item.Position, 0.85f, null, SkyAiCore.Settings.flashCellDelay);
						pawn.Map.debugDrawer.FlashCell(spot, 0.45f, null, SkyAiCore.Settings.flashCellDelay);
					}
					Job job2 = JobMaker.MakeJob(JobDefOf.Steal);
					job2.targetA = item;
					job2.targetB = spot;
					job2.exitMapOnArrival = true;
					job2.locomotionUrgency = AdvancedAI.ResolveLocomotion(pawn);
					job2.count = Mathf.Min(item.stackCount, (int)(pawn.GetStatValue(StatDefOf.CarryingCapacity) / item.def.VolumePerUnit));
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: StealDecisions. Steal: {item}");
					}
					return job2;
				}
			}
		}
		return null;
	}

	public static Job SurvivalDecisions(Pawn pawn, IntVec3 focusCell)
	{
		bool flag = false;
		if (pawn.Faction != null && !pawn.Faction.IsPlayer && !pawn.Faction.Hidden && pawn.Faction.def.humanlikeFaction)
		{
			if (AdvancedAI.AlmostNotCapableToFight(pawn))
			{
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Almost not capable to fight. Leave map.");
				}
				return GetExitJob(pawn, resqueClosestAlly: false, carryAllyCorpse: false, panicFlee: true);
			}
			if (SkyAiCore.Settings.enemiesWillApplyFirstAid)
			{
				if (AdvancedAI_TendUtility.IsReservedForTreatment(pawn, useForRemoteTreatment: false, waitDoctor: true))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. GetTreatmentReservationJob?");
					}
					Job treatmentReservationJob = GetTreatmentReservationJob(pawn);
					if (treatmentReservationJob != null)
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. go to GetTreatmentReservationJob1.");
						}
						return treatmentReservationJob;
					}
				}
				if (AdvancedAI_TendUtility.RequireTreatment(pawn, out var injurySeverity))
				{
					if (AdvancedAI.CanMove(pawn))
					{
						bool flag2 = AdvancedAI.InDangerousCombat(pawn, 35f);
						if (AdvancedAI_TendUtility.IsReservedForTreatment(pawn, useForRemoteTreatment: true))
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. IsReservedForTreatment by Doctor and try to cover first.");
							}
							if (focusCell.IsValid)
							{
								if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, 8f, 0f, distanceRequired: true, useCover: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out var coverPosition))
								{
									coverPosition = pawn.Position;
								}
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. IsReservedForTreatment by Doctor and going to cover on: {coverPosition}");
								}
								return GetCoverJob(pawn, coverPosition, focusCell, AdvancedAI.ExpireInterval.fast, ignoreFocusCellMinDistance: true, isReserved: true);
							}
						}
						if (injurySeverity == AdvancedAI_TendUtility.InjurySeverity.minor && !AdvancedAI.IsHealthStabilized(pawn))
						{
							flag = true;
							if (SkyAiCore.Settings.enableDoctorRole && !AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetTreatmentReservationJob.");
								}
								Job treatmentReservationJob2 = GetTreatmentReservationJob(pawn);
								if (treatmentReservationJob2 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetTreatmentReservationJob2.");
									}
									return treatmentReservationJob2;
								}
							}
							if (!flag2 || AdvancedAI.IsCloseToCollapse(pawn))
							{
								if (AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true) && (AdvancedAI.InjuriesCount(pawn) <= 2 || !AdvancedAI.IsInDangerHealthReasons(pawn)))
								{
									if (focusCell.IsValid)
									{
										if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, 22f, 4f, distanceRequired: true, useCover: true, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out var coverPosition2))
										{
											coverPosition2 = pawn.Position;
										}
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)} GetTendJob on coverPosition: {coverPosition2}");
										}
										return GetTendJob(pawn, coverPosition2, null);
									}
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)} Focus cell is not valid. GetTendJob on current position.");
									}
									return GetTendJob(pawn, pawn.Position, null);
								}
								if (AdvancedAI.IsCloseToCollapse(pawn))
								{
									if (SkyAiCore.Settings.enableDoctorRole)
									{
										if (!AdvancedAI_TendUtility.IsReservedForTreatment(pawn) && SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(3) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
										{
											if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
											{
												Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetExitJob.");
											}
											return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: true, panicFlee: true);
										}
									}
									else if (SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(5) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
									{
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: Minor. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetExitJob.");
										}
										return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: true, panicFlee: true);
									}
								}
							}
						}
						if (injurySeverity >= AdvancedAI_TendUtility.InjurySeverity.severe && !AdvancedAI.IsHealthStabilized(pawn))
						{
							flag = true;
							if (SkyAiCore.Settings.enableDoctorRole)
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetTreatmentReservationJob1.");
								}
								Job treatmentReservationJob3 = GetTreatmentReservationJob(pawn);
								if (treatmentReservationJob3 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. GetTreatmentReservationJob2.");
									}
									return treatmentReservationJob3;
								}
							}
							if (!flag2 || AdvancedAI.IsCloseToCollapse(pawn))
							{
								if (AdvancedAI.IsValidLoc(focusCell) && AdvancedAI_CoverUtility.IsCovered(pawn, focusCell))
								{
									bool onlyIfInDanger = !AdvancedAI.IsInDangerHealthReasons(pawn);
									if (UseCombatEnhancingDrugJob(pawn, onlyIfInDanger) != null)
									{
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Using drugs!");
										}
										return UseCombatEnhancingDrugJob(pawn, onlyIfInDanger);
									}
								}
								if (!AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
								{
									if (AdvancedAI.IsInDangerHealthReasons(pawn))
									{
										if (SkyAiCore.Settings.enableDoctorRole)
										{
											if (!AdvancedAI_TendUtility.IsReservedForTreatment(pawn) && SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(4) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
											{
												if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
												{
													Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Can't UseFirstAidSkills and no any available doctors. GetExitJob.");
												}
												return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
											}
										}
										else if (SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(3) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
										{
											if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
											{
												Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Can't UseFirstAidSkills and no doctors. GetExitJob.");
											}
											return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
										}
									}
								}
								else if (AdvancedAI.InjuriesCount(pawn) <= 2 || !AdvancedAI.IsInDangerHealthReasons(pawn))
								{
									if (focusCell.IsValid)
									{
										IntVec3 coverPosition3;
										if (AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
										{
											if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, 35f, 15f, distanceRequired: true, useCover: true, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out coverPosition3))
											{
												coverPosition3 = pawn.Position;
											}
											if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
											{
												Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. CanUseFirstAidSkills. GetTendJob on coverPosition: {coverPosition3}");
											}
											return GetTendJob(pawn, coverPosition3, null);
										}
										if (Rand.Chance(0.6f))
										{
											if (!AdvancedAI_CoverUtility.GetCoverCloserToAllyFrom(pawn, focusCell, 37f, distanceRequired: true, useRandValue: false, useLineOfSight: true, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: true, out coverPosition3))
											{
												coverPosition3 = pawn.Position;
											}
										}
										else if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, 35f, 15f, distanceRequired: true, useCover: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.BehindCellsOnly, out coverPosition3))
										{
											coverPosition3 = pawn.Position;
										}
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. CanUseFirstAidSkills. GetCoverJob on coverPosition: {coverPosition3}");
										}
										return GetCoverJob(pawn, coverPosition3, focusCell, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance: true, isReserved: true);
									}
									if (AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
									{
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. CanUseFirstAidSkills. Focus cell not found. GetTendJob on current position.");
										}
										return GetTendJob(pawn, pawn.Position, null);
									}
								}
							}
							if (AdvancedAI.IsInDangerHealthReasons(pawn))
							{
								if (SkyAiCore.Settings.enableDoctorRole)
								{
									if (!AdvancedAI_TendUtility.IsReservedForTreatment(pawn) && SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(5) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
									{
										if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
										{
											Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. No any available doctor. GetExitJob.");
										}
										return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
									}
								}
								else if (SkyAiCore.Settings.enemiesEscapeChanceWounded && pawn.IsHashIntervalTick(5) && !AdvancedAI_TendUtility.AnyAllyDoctorNearby(pawn, 2f, checkMedicineAvailable: true) && Rand.Chance(AdvancedAI_TraitUtility.FleeChance(pawn)))
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Doctors not found. GetExitJob.");
									}
									return GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: false, panicFlee: true);
								}
							}
						}
					}
					else
					{
						flag = true;
						if (!pawn.Downed)
						{
							if (!AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true) || injurySeverity >= AdvancedAI_TendUtility.InjurySeverity.severe)
							{
								Job treatmentReservationJob4 = GetTreatmentReservationJob(pawn);
								if (treatmentReservationJob4 != null)
								{
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Can't move! Need help. GetTreatmentReservationJob.");
									}
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. go to GetTreatmentReservationJob75.");
									}
									return treatmentReservationJob4;
								}
							}
							if (AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions. Injury: {injurySeverity}. CloseToCollapse: {AdvancedAI.IsCloseToCollapse(pawn)}. Can't move! Need help.");
								}
								return GetTendJob(pawn, pawn.Position, null);
							}
						}
					}
				}
				if (flag && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					if (AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true))
					{
						if (!AdvancedAI.InDangerousCombat(pawn, 35f))
						{
							Log.Message($"{pawn} {pawn.Position}: Houston we have a problem. I am wounded, can self tend and not in combat, but pass all treatment jobs.");
						}
					}
					else if (!AdvancedAI.InDangerousCombat(pawn, 35f))
					{
						Log.Message($"{pawn} {pawn.Position}: Houston we have a problem. I am wounded, and can't self tend, not in close combat and no doctor found. Pass all treatment jobs.");
					}
				}
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			AdvancedAI_TendUtility.RequireTreatment(pawn, out var injurySeverity2);
			Log.Message($"{pawn} {pawn.Position}: SurvivalDecisions returns null. Injury: {injurySeverity2} CanUseMedSkill: {AdvancedAI_TendUtility.CanUseFirstAidSkills(pawn, selfTend: true)} inDangerousCombat: {AdvancedAI.InDangerousCombat(pawn, 30f)}");
		}
		return null;
	}

	public static Job KiteMechanic(Pawn pawn, Pawn enemy)
	{
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null && (raidData.raidStage == RaidData.RaidStage.start || raidData.raidStage == RaidData.RaidStage.gathering))
		{
			return null;
		}
		Verb verb = AdvancedAI.PrimaryVerb(pawn);
		if (AdvancedAI.EnemyTooClose(pawn, enemy, 0.5f, out var rangeToEnemy))
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: KiteMechanic. Enemy too close. Range: {rangeToEnemy}! Change the position!");
			}
			if (rangeToEnemy <= 30f && pawn.Position.CloseToEdge(pawn.Map, 20))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: KiteMechanic. Enemy too close. Range: {rangeToEnemy} and i close to edge. Leave map.");
				}
				return GetExitJob(pawn, resqueClosestAlly: false, carryAllyCorpse: false, panicFlee: false);
			}
			float num = rangeToEnemy / verb.verbProps.range;
			int num2 = Mathf.RoundToInt(AdvancedAI.EffectiveRange(pawn));
			int num3 = Mathf.RoundToInt(Mathf.Lerp(num2, verb.verbProps.range, num));
			IntRange intRange = new IntRange(num2, num3);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: KiteMechanic. SniperWeaponRange: {intRange} t: {num} e: {num2} l: {num3}");
			}
			if (AdvancedAI_CoverUtility.GetSniperCoverPosition(pawn, enemy.Position, intRange, distanceRequired: true, useRandValue: false, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: true, inRandomOrder: false, checkRegion: false, out var coverPosition))
			{
				if (SkyAiCore.Settings.debugPath && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: KiteMechanic. GetSniperCoverPosition on: {coverPosition}");
					pawn.Map.debugDrawer.FlashCell(coverPosition, 0.85f, null, SkyAiCore.Settings.flashCellDelay);
				}
				return GetCoverJob(pawn, coverPosition, enemy.Position, AdvancedAI.ExpireInterval.fast, ignoreFocusCellMinDistance: false, isReserved: false, useCheckOverrideOnExpire: false);
			}
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: KiteMechanic. Enemy too close. Range: {rangeToEnemy}. Not found new position. Leave map?!");
			}
			return GetCoverJob(pawn, coverPosition, enemy.Position, AdvancedAI.ExpireInterval.fast);
		}
		return null;
	}
}

