using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_Wander))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_WanderNearDutyLocation_TryGiveJob
{
	private static void Postfix(ref JobGiver_WanderNearDutyLocation __instance, ref Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || __instance == null || pawn.RaceProps.Animal || pawn.RaceProps.intelligence == Intelligence.Animal || (pawn.Faction != null && pawn.Faction.def.techLevel == TechLevel.Animal))
		{
			return;
		}
		Lord lord = pawn.GetLord();
		if (lord != null && lord.LordJob is LordJob_StageAttack)
		{
			return;
		}
		LocalTargetInfo enemyTarget = AdvancedAI.GetEnemyTarget(pawn, checkForLineOfSight: false, checkDutyCell: false);
		PawnDuty duty = pawn.mindState.duty;
		if (pawn.IsPrisoner || pawn.IsSlave || (pawn.Faction != null && !pawn.Faction.HostileTo(Faction.OfPlayer)) || pawn.RaceProps.intelligence != Intelligence.Humanlike || duty == null || duty.def != DutyDefOf.Defend)
		{
			return;
		}
		IntVec3 intVec = ((enemyTarget == null) ? new IntVec3(Mathf.RoundToInt(pawn.Map.Size.x / 2), 0, Mathf.RoundToInt(pawn.Map.Size.z / 2)) : enemyTarget.Cell);
		if (intVec.IsValid)
		{
			bool useFriendlyFire = AdvancedAI.PrimaryIsSiegeWeapon(pawn);
			string result;
			if (!AdvancedAI_CoverUtility.GetCoverPositionFrom(pawn, intVec, 20f, 0f, distanceRequired: true, useCover: false, useLineOfSight: true, useEffectiveRange: false, ignoreCurrentCoverRating: false, checkRegion: false, AdvancedAI_CoverUtility.CoverPositionType.DutyFrontCellsOnly, out var coverPosition))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: DefendAI. Cover position not found. Cover on current position: {coverPosition} from position: {intVec}");
				}
				__result = AdvancedAI_Jobs.GetCoverJob(pawn, pawn.Position, intVec, AdvancedAI.ExpireInterval.normal);
			}
			else if (coverPosition.IsValid && AdvancedAI_CoverUtility.GetCellCoverRatingForPawn(pawn, coverPosition, intVec, distanceRequired: true, useCover: false, useLingOfSight: false, useEffectiveRange: false, useFriendlyFire, ignoreCurrentCoverRating: false, checkRegion: false, out result) > 0f)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: DefendAI. Found cover position: {coverPosition} from position: {intVec}");
				}
				__result = AdvancedAI_Jobs.GetCoverJob(pawn, coverPosition, intVec, AdvancedAI.ExpireInterval.normal);
			}
		}
		else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: DefendAI. focusCell is not valid. Ignore covering.");
		}
	}
}

