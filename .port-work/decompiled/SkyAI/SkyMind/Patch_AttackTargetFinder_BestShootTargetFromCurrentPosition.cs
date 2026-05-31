using System;
using HarmonyLib;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(AttackTargetFinder), "BestShootTargetFromCurrentPosition")]
public class Patch_AttackTargetFinder_BestShootTargetFromCurrentPosition
{
	private static bool Prefix(ref IAttackTarget __result, IAttackTargetSearcher searcher, TargetScanFlags flags, Predicate<Thing> validator = null, float minDistance = 0f, float maxDistance = 9999f)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (searcher.CurrentEffectiveVerb == null)
		{
			Log.Error("BestShootTargetFromCurrentPosition with " + searcher.ToStringSafe() + " who has no attack verb.");
			__result = null;
			return false;
		}
		__result = AttackTargetFinder.BestAttackTarget(searcher, flags, (Thing x) => AdvancedAI.ExtraTargetValidator(searcher.Thing, x), AdvancedAI.MinDistance(searcher.Thing), Mathf.Min(maxDistance, AdvancedAI.PrimaryWeaponRange(searcher.Thing)), default(IntVec3), float.MaxValue, canBashDoors: false, canTakeTargetsCloserThanEffectiveMinRange: false);
		return false;
	}
}

