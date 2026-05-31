using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_AIGotoNearestHostile))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_AIGotoNearestHostile_TryGiveJob
{
	private static bool Prefix(ref JobGiver_AIGotoNearestHostile __instance, ref Pawn pawn, ref Job __result)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (pawn.RaceProps.Animal || pawn.RaceProps.intelligence == Intelligence.Animal || (pawn.Faction != null && pawn.Faction.def.techLevel == TechLevel.Animal))
		{
			return true;
		}
		float num = float.MaxValue;
		Thing thing = null;
		List<IAttackTarget> potentialTargetsFor = pawn.Map.attackTargetsCache.GetPotentialTargetsFor(pawn);
		for (int i = 0; i < potentialTargetsFor.Count; i++)
		{
			IAttackTarget attackTarget = potentialTargetsFor[i];
			Thing thing2 = attackTarget.Thing;
			if (AdvancedAI.IsActiveTarget(pawn, thing2) && AttackTargetFinder.IsAutoTargetable(attackTarget))
			{
				int num2 = thing2.Position.DistanceToSquared(pawn.Position);
				if ((float)num2 < num && pawn.CanReach(thing2, PathEndMode.OnCell, Danger.Deadly))
				{
					num = num2;
					thing = thing2;
				}
			}
		}
		if (thing != null)
		{
			IntVec3 dest = IntVec3.Invalid;
			if (AdvancedAI.PrimaryWeapon(pawn) != null && AdvancedAI.PrimaryWeaponRange(pawn) > 5f)
			{
				float effectiveRange = AdvancedAI.EffectiveRange(pawn);
				bool coverRequired = AdvancedAI_CoverUtility.IsCovered(pawn, thing.Position, distanceRequired: true, useCover: false, lineOfsight: true);
				AdvancedAI.TryFindShootingPosition(pawn, AdvancedAI.PrimaryVerb(pawn), coverRequired, effectiveRange, out dest, out var _);
			}
			if (dest.IsValid && pawn.Position != dest)
			{
				Job job = JobMaker.MakeJob(JobDefOf.Goto, dest);
				job.checkOverrideOnExpire = true;
				job.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
				job.locomotionUrgency = AdvancedAI.ResolveCombatLocomotion(pawn, thing);
				__result = job;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: AIGotoNearestHostile. Job target: {thing} Goto destination: {dest}");
				}
				return false;
			}
			Job job2 = JobMaker.MakeJob(JobDefOf.Goto, thing);
			job2.checkOverrideOnExpire = true;
			job2.expiryInterval = AdvancedAI.Interval(AdvancedAI.ExpireInterval.normal);
			job2.locomotionUrgency = AdvancedAI.ResolveCombatLocomotion(pawn, thing);
			job2.collideWithPawns = true;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: AIGotoNearestHostile. Job target: {thing} Goto: {thing.Position}");
			}
			__result = job2;
			return false;
		}
		__result = null;
		return false;
	}
}

