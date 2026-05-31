using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_AIBreaching))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_AIBreaching_TryGiveJob
{
	private const float ReachDestDist = 5f;

	private const int CheckOverrideInterval = 500;

	private const float WanderDuringBusyJobChance = 0.3f;

	private static IntRange WanderTicks = new IntRange(30, 80);

	private static bool Prefix(ref JobGiver_AIBreaching __instance, Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || pawn.RaceProps.Animal || pawn.RaceProps.intelligence == Intelligence.Animal || (pawn.Faction != null && pawn.Faction.def.techLevel == TechLevel.Animal))
		{
			return true;
		}
		IntVec3 cell = pawn.mindState.duty.focus.Cell;
		if (cell.IsValid && (float)cell.DistanceToSquared(pawn.Position) < 25f && cell.GetRoom(pawn.Map) == pawn.GetRoom() && cell.WithinRegions(pawn.Position, pawn.Map, 9, TraverseMode.NoPassClosedDoors))
		{
			pawn.GetLord().Notify_ReachedDutyLocation(pawn);
			__result = null;
			return false;
		}
		Verb verb = BreachingUtility.FindVerbToUseForBreaching(pawn);
		if (verb == null)
		{
			__result = null;
			return false;
		}
		AccessTools.Method(typeof(JobGiver_AIBreaching), "UpdateBreachingTarget", (Type[])null, (Type[])null).Invoke(__instance, new object[2] { pawn, verb });
		BreachingTargetData breachingTarget = pawn.mindState.breachingTarget;
		Lord lord = pawn.GetLord();
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			LordJob lordJob = lord.LordJob;
			bool flag = lord.LordJob is LordJob_StageAttack;
			LordToil curLordToil = lord.CurLordToil;
			bool flag2 = lord.CurLordToil is LordToil_Stage;
			Log.Message($"{pawn} {pawn.Position}: BreachingAI. lord data: lordJob: {lordJob} isStageAttack: {flag} curLordToil: {curLordToil} isStagetToil: {flag2} ticksInToil: {lord.ticksInToil}");
		}
		Job job = AdvancedAI_Jobs.SurvivalDecisions(pawn, cell);
		if (job != null)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: BreachingAI. Start check survival decisions. Focus cell: {cell}");
			}
			__result = job;
			return false;
		}
		if (SkyAiCore.Settings.enableDoctorRole && AdvancedAI.PawnIsDoctor(pawn))
		{
			Job job2 = AdvancedAI_Roles.DoctorRole(pawn, cell, takePosition: true);
			if (job2 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: BreachingAI. Doctor role! Focus cell: {cell}");
				}
				__result = job2;
				return false;
			}
		}
		if (SkyAiCore.Settings.enableLeaderRole && AdvancedAI.PawnIsLeader(pawn))
		{
			Job job3 = AdvancedAI_Roles.LeaderRole(pawn, cell);
			if (job3 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: BreachingAI. Leader role! Focus cell: {cell}");
				}
				__result = job3;
				return false;
			}
		}
		if (SkyAiCore.Settings.enableSniperRole && AdvancedAI.PawnIsSniper(pawn))
		{
			Job job4 = AdvancedAI_Roles.SniperRole(pawn, cell);
			if (job4 != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: BreachingAI. Sniper role! Focus cell: {cell}");
				}
				__result = job4;
				return false;
			}
		}
		if (AdvancedAI.TryToSwitchToSiegeWeapon(pawn))
		{
			verb = AdvancedAI.PrimaryVerb(pawn);
		}
		if (!AdvancedAI.IsSiegeWeapon(AdvancedAI.PrimaryWeapon(pawn)))
		{
			__result = null;
			return false;
		}
		if (breachingTarget == null)
		{
			if (cell.IsValid && pawn.CanReach(cell, PathEndMode.OnCell, Danger.Deadly))
			{
				Job job5 = JobMaker.MakeJob(JobDefOf.Goto, cell, 500, checkOverrideOnExpiry: true);
				BreachingUtility.FinalizeTrashJob(job5);
				__result = job5;
				return false;
			}
			__result = null;
			return false;
		}
		if (!breachingTarget.firingPosition.IsValid)
		{
			__result = null;
			return false;
		}
		Thing target = breachingTarget.target;
		IntVec3 firingPosition = breachingTarget.firingPosition;
		if (verb.IsMeleeAttack)
		{
			Job job6 = JobMaker.MakeJob(JobDefOf.AttackMelee, target, firingPosition);
			job6.verbToUse = verb;
			BreachingUtility.FinalizeTrashJob(job6);
			__result = job6;
			return false;
		}
		bool flag3 = firingPosition.Standable(pawn.Map) && pawn.Map.pawnDestinationReservationManager.CanReserve(firingPosition, pawn);
		Job job7 = JobMaker.MakeJob(JobDefOf.UseVerbOnThing, target, flag3 ? firingPosition : IntVec3.Invalid);
		job7.verbToUse = verb;
		job7.preventFriendlyFire = true;
		BreachingUtility.FinalizeTrashJob(job7);
		__result = job7;
		return false;
	}

	public static Verb FindVerbToUseForBreaching(Pawn pawn)
	{
		CompEquippable compEquippable = pawn.equipment?.PrimaryEq;
		if (compEquippable == null)
		{
			return null;
		}
		Verb primaryVerb = compEquippable.PrimaryVerb;
		if (UsableVerb(primaryVerb) && primaryVerb.verbProps.ai_IsBuildingDestroyer)
		{
			return primaryVerb;
		}
		List<Verb> allVerbs = compEquippable.AllVerbs;
		for (int i = 0; i < allVerbs.Count; i++)
		{
			Verb verb = allVerbs[i];
			if (UsableVerb(verb) && verb.verbProps.ai_IsBuildingDestroyer)
			{
				return verb;
			}
		}
		if (UsableVerb(primaryVerb))
		{
			return primaryVerb;
		}
		return null;
	}

	private static bool UsableVerb(Verb verb)
	{
		if (verb != null && verb.Available())
		{
			return verb.HarmsHealth();
		}
		return false;
	}
}

