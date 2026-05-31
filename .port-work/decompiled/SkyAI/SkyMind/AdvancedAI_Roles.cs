using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

public static class AdvancedAI_Roles
{
	private enum WeaponClass
	{
		none,
		melee,
		meleeShield,
		grenadier,
		shieldGrenadier,
		baseDestroyer,
		heavy,
		shortRange,
		middleRange,
		longRange
	}

	private static WeaponClass WeaponType(Pawn pawn)
	{
		ThingWithComps thingWithComps = AdvancedAI.PrimaryWeapon(pawn);
		if (thingWithComps == null)
		{
			return WeaponClass.none;
		}
		if (AdvancedAI.ShieldEquiped(pawn) != null)
		{
			if (!AdvancedAI.IsGrenade(thingWithComps))
			{
				return WeaponClass.meleeShield;
			}
			return WeaponClass.shieldGrenadier;
		}
		if (AdvancedAI.IsGrenade(thingWithComps))
		{
			return WeaponClass.grenadier;
		}
		Verb verb = AdvancedAI.PrimaryVerb(pawn);
		if (verb == null)
		{
			return WeaponClass.none;
		}
		int num = Mathf.RoundToInt(verb.verbProps.range);
		IEnumerable<int> source = Enumerable.Range(58, 80);
		IEnumerable<int> source2 = Enumerable.Range(42, 57);
		IEnumerable<int> source3 = Enumerable.Range(1, 41);
		if (verb.verbProps.ai_IsBuildingDestroyer && num >= 18)
		{
			return WeaponClass.baseDestroyer;
		}
		if (verb.verbProps.ai_AvoidFriendlyFireRadius > 0f && num >= 18)
		{
			return WeaponClass.heavy;
		}
		if (source.Contains(num))
		{
			return WeaponClass.longRange;
		}
		if (source2.Contains(num))
		{
			return WeaponClass.middleRange;
		}
		if (source3.Contains(num))
		{
			return WeaponClass.shortRange;
		}
		return WeaponClass.none;
	}

	public static Job DoctorRole(Pawn pawn, IntVec3 focusCell, bool takePosition)
	{
		if (AdvancedAI.HasSiegeBuilderJob(pawn))
		{
			return null;
		}
		CompDoctorRole comp = pawn.GetComp<CompDoctorRole>();
		if (comp != null && !comp.DoctorIsBusy)
		{
			Pawn patient = comp.Patient;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn) && patient != null)
			{
				Log.Message($"{pawn} {pawn.Position}: DoctorRole. Start to check for patient: {patient} on {patient.Position} ");
			}
			if (patient != null && patient != pawn && AdvancedAI.IsInCloseWithTarget(pawn, patient))
			{
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(patient)))
				{
					Log.Message($"{pawn} {pawn.Position}: DoctorRole. GetTendJob1 with {patient}");
				}
				return AdvancedAI_Jobs.GetTendJob(pawn, IntVec3.Invalid, patient);
			}
			Pawn pawn2 = AdvancedAI_TendUtility.InjuriedAllyPawn(pawn);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				if (pawn2 != null)
				{
					Log.Message($"{pawn} {pawn.Position}: DoctorRole. Found accessible injuredPatient: {pawn2}");
				}
				else
				{
					Log.Message($"{pawn} {pawn.Position}: DoctorRole. Any accessible (w/o danger combat) injured allies not found.");
				}
			}
			try
			{
				if (pawn2 != null && pawn2 != pawn && !AdvancedAI_TendUtility.ReservedByAnotherDoctor(pawn, pawn2) && comp.DoctorHasMedicine)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: DoctorRole. Check for reservation... {pawn2}");
					}
					if ((!comp.Reserved && comp.Patient == null) || (comp.Patient != null && comp.Patient == pawn2))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: DoctorRole. Is InjuriedPatient too far? And should use standart medical treatment?: {AdvancedAI_TendUtility.PawnShouldUseStandartMedicalTreatment(pawn2, focusCell)} TreatmentType: {comp.GetTreatmentType} ");
						}
						if (comp.GetTreatmentType == CompDoctorRole.TreatmentType.standart)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
							{
								Log.Message($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient found: {pawn2} on {pawn2.Position} using treatmentType: {comp.GetTreatmentType} ");
							}
							IntVec3 coverPosition = IntVec3.Invalid;
							int num = Mathf.RoundToInt(pawn2.Position.DistanceTo(pawn.Position) + 1f);
							if (!pawn2.RaceProps.Animal && !AdvancedAI_CoverUtility.GetCoverCloserToAllyFrom(pawn2, pawn2.Position, num, distanceRequired: true, useRandValue: false, useLineOfSight: false, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: true, out coverPosition, pawn))
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient cover position is not valid");
								}
								coverPosition = pawn2.Position;
							}
							if (!coverPosition.IsValid)
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient position is not valid");
								}
								coverPosition = pawn2.Position;
							}
							if (AdvancedAI.CanMove(pawn2) && (double)pawn2.GetStatValue(StatDefOf.MoveSpeed) >= 2.4)
							{
								if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(pawn2)))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient {pawn2} forced start job. Moving to injuredPatientCoverPosition: {coverPosition} treatmentType: {comp.GetTreatmentType}");
								}
								Job coverJob = AdvancedAI_Jobs.GetCoverJob(pawn2, coverPosition, IntVec3.Invalid, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance: true, isReserved: true);
								if (coverJob != null)
								{
									pawn2.jobs.StartJob(coverJob, JobCondition.InterruptForced);
								}
							}
							else
							{
								coverPosition = pawn2.Position;
								Job coverJob2 = AdvancedAI_Jobs.GetCoverJob(pawn2, coverPosition, IntVec3.Invalid, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance: true, isReserved: true);
								if (coverJob2 != null)
								{
									pawn2.jobs.StartJob(coverJob2, JobCondition.InterruptForced);
								}
							}
							try
							{
								comp.patient = pawn2;
								comp.treatmentType = CompDoctorRole.TreatmentType.standart;
								if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(pawn2)))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. GetTendJob2 with injuredPatient {pawn2} on pos: {coverPosition}");
								}
								return AdvancedAI_Jobs.GetTendJob(pawn, coverPosition, pawn2);
							}
							catch (Exception arg)
							{
								Log.Error($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient end part exception: {arg}");
							}
						}
					}
				}
			}
			catch (Exception arg2)
			{
				Log.Error($"{pawn} {pawn.Position}: DoctorRole. InjuredPatient part exception: {arg2}");
			}
			try
			{
				if (SkyAiCore.Settings.enemyDoctorWillApplyFirstAidToDownedAllies)
				{
					Pawn pawn3 = AdvancedAI_TendUtility.IncapableAllyPawn(pawn);
					if (pawn3 != null && pawn3 != pawn && !AdvancedAI_TendUtility.ReservedByAnotherDoctor(pawn, pawn3))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: DoctorRole. Check for reservation... {pawn3}");
						}
						if ((!comp.Reserved && comp.Patient == null) || comp.Patient == pawn3)
						{
							try
							{
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. IncapablePatient found: {pawn3} on {pawn3.Position} ");
								}
								comp.patient = pawn3;
								comp.treatmentType = CompDoctorRole.TreatmentType.standart;
								if (AdvancedAI_TendUtility.RequireConsciousnessBuff(pawn, pawn3))
								{
									Job result = JobMaker.MakeJob(JobDefOfAI.AddConsciousnessBuff, pawn3);
									if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
									{
										Log.Message($"{pawn} {pawn.Position}: DoctorRole. AddConsciousnessBuff job. Moving to incapable pawn: {pawn3} on {pawn3.Position} for buff incapable patient.");
									}
									return result;
								}
								if (comp.DoctorHasMedicine)
								{
									if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(pawn3)))
									{
										Log.Message($"{pawn} {pawn.Position}: DoctorRole. GetTendJob5 with incapablePatient {pawn3} on {pawn3.Position}");
									}
									return AdvancedAI_Jobs.GetTendJob(pawn, IntVec3.Invalid, pawn3);
								}
								if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
								{
									Log.Message($"{pawn} {pawn.Position}: DoctorRole. Can't tend incapable patient: {pawn3} on {pawn3.Position} without medicine.");
								}
							}
							catch (Exception arg3)
							{
								Log.Error($"{pawn} {pawn.Position}: DoctorRole. IncapablePatient end part exception: {arg3}");
							}
						}
					}
				}
			}
			catch (Exception arg4)
			{
				Log.Error($"{pawn} {pawn.Position}: DoctorRole. IncapablePatient part exception: {arg4}");
			}
			IntVec3 intVec = (takePosition ? AdvancedAI.GetFocusCell(pawn, focusCell, takePosition) : focusCell);
			if (takePosition && comp.Patient == null && AdvancedAI.DutyHasAttackSubNodes(pawn, checkEnemyTarget: false) && AdvancedAI.IsValidLoc(intVec))
			{
				int num2 = AdvancedAI.CalculateDistance(pawn, intVec, 2, 9);
				if (AdvancedAI_SquadUtility.IsStartingRaidStage(pawn) || pawn.Position.DistanceTo(intVec) > 80f)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: DoctorRole. Distant to focusCell is too long or in the starting raid stage. Doctor start to follow closest lord pawn with radius: {num2}");
					}
					return AdvancedAI_Jobs.LordFollowJob(pawn, num2, 180, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
				}
				if (AdvancedAI_CoverUtility.GetDoctorCoverPosition(pawn, intVec, out var coverPosition2))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position}: DoctorRole. I'am free and going to cover: {coverPosition2} with focusCell: {intVec}");
					}
					bool ignoreFocusCellMinDistance = AdvancedAI.PrimaryVerb(pawn) != null && AdvancedAI.PrimaryVerb(pawn).IsMeleeAttack;
					Job coverJob3 = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition2, intVec, AdvancedAI.ExpireInterval.fast, ignoreFocusCellMinDistance);
					if (coverJob3 != null)
					{
						return coverJob3;
					}
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: DoctorRole. Start to follow closest lord pawn with radius: {num2}");
				}
				return AdvancedAI_Jobs.LordFollowJob(pawn, num2, 140, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
			}
		}
		return null;
	}

	public static Job LeaderRole(Pawn pawn, IntVec3 focusCell)
	{
		if (AdvancedAI.HasSiegeBuilderJob(pawn))
		{
			return null;
		}
		if (!AdvancedAI.HasDefendDuty(pawn) && AdvancedAI.IsValidLoc(AdvancedAI.GetFocusCell(pawn, focusCell, tryToGetValidFocusCell: true)))
		{
			SquadData squadData = AdvancedAI_SquadUtility.PawnSquadData(pawn);
			if ((squadData != null && squadData.squadEnteredSiegeCombat) || (squadData == null && !AdvancedAI_SquadUtility.IsStartingRaidStage(pawn)))
			{
				bool ignoreFocusCellMinDistance = true;
				if (!AdvancedAI_CoverUtility.GetLeaderCoverPosition(pawn, focusCell, out var coverPosition))
				{
					ignoreFocusCellMinDistance = false;
					if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, AdvancedAI.CalculateDistance(pawn, focusCell, 4, 19), 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out coverPosition))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: LeaderRole. GetCoverPositionFrom failed. Leader is free and start to follow closest lord pawn.");
						}
						return AdvancedAI_Jobs.LordFollowJob(pawn, 4f, 140, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
					}
				}
				Job coverJob = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, focusCell, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance);
				if (coverJob != null)
				{
					return coverJob;
				}
			}
			int num = AdvancedAI.CalculateDistance(pawn, focusCell, 2, 9);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: LeaderRole. GetLeaderCoverPosition. Cover job not available. Leader start to follow closest lord pawn with radius: {num} EnteredSiegeCombat: {squadData.squadEnteredSiegeCombat}");
			}
			return AdvancedAI_Jobs.LordFollowJob(pawn, num, 140, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
		}
		return null;
	}

	public static Job SquadCommanderRole(Pawn pawn, IntVec3 focusCell)
	{
		if (AdvancedAI.HasSiegeBuilderJob(pawn))
		{
			return null;
		}
		if (!AdvancedAI.HasDefendDuty(pawn) && AdvancedAI.IsValidLoc(AdvancedAI.GetFocusCell(pawn, focusCell, tryToGetValidFocusCell: true)))
		{
			SquadData squadData = AdvancedAI_SquadUtility.PawnSquadData(pawn);
			if ((squadData != null && squadData.squadEnteredSiegeCombat) || (squadData == null && !AdvancedAI_SquadUtility.IsStartingRaidStage(pawn)))
			{
				bool ignoreFocusCellMinDistance = true;
				if (!AdvancedAI_CoverUtility.GetLeaderCoverPosition(pawn, focusCell, out var coverPosition))
				{
					ignoreFocusCellMinDistance = false;
					if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, focusCell, AdvancedAI.CalculateDistance(pawn, focusCell, 4, 19), 0f, distanceRequired: true, useCover: true, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.Normal, out coverPosition))
					{
						if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
						{
							Log.Message($"{pawn} {pawn.Position}: SquadCommanderRole. GetCoverPositionFrom failed. Squad commander is free and start to follow closest lord pawn.");
						}
						return AdvancedAI_Jobs.LordFollowJob(pawn, 4f, 140, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
					}
				}
				Job coverJob = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, focusCell, AdvancedAI.ExpireInterval.normal, ignoreFocusCellMinDistance);
				if (coverJob != null)
				{
					return coverJob;
				}
			}
			int num = AdvancedAI.CalculateDistance(pawn, focusCell, 2, 9);
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: SquadCommanderRole. GetLeaderCoverPosition failed. Cover job not available. Squad commander start to follow closest lord pawn with radius: {num}. EnteredSiegeCombat: {squadData.squadEnteredSiegeCombat}");
			}
			return AdvancedAI_Jobs.LordFollowJob(pawn, num, 140, excludeDoctors: true, necessarilyRangedFollowee: false, excludeLeaders: true);
		}
		return null;
	}

	public static Job SniperRole(Pawn pawn, IntVec3 focusCell)
	{
		if (AdvancedAI.HasSiegeBuilderJob(pawn))
		{
			return null;
		}
		if (pawn.IsHashIntervalTick(3) && AdvancedAI.SniperIsAlone(pawn))
		{
			return AdvancedAI_Jobs.GetExitJob(pawn, SkyAiCore.Settings.enableRescueAlliesMode, carryAllyCorpse: true, panicFlee: false);
		}
		if (!AdvancedAI.HasDefendDuty(pawn))
		{
			IntVec3 focusCell2 = AdvancedAI.GetFocusCell(pawn, focusCell, tryToGetValidFocusCell: true);
			if (AdvancedAI.IsValidLoc(focusCell2))
			{
				IntRange intRange = AdvancedAI.PrimaryEffectiveWeaponRange(pawn, 0.55f);
				bool inRandomOrder = AdvancedAI.GetEnemyTarget(pawn, checkForLineOfSight: true, checkDutyCell: false) != null;
				if (AdvancedAI_CoverUtility.GetSniperCoverPosition(pawn, focusCell2, intRange, distanceRequired: true, useRandValue: false, useLineOfSight: true, useEffectiveRange: true, ignoreCurrentCoverRating: false, inRandomOrder, checkRegion: false, out var coverPosition))
				{
					return AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, focusCell2, AdvancedAI.ExpireInterval.normal);
				}
			}
		}
		return null;
	}
}

