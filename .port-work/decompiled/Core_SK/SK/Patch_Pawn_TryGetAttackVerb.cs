using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Pawn), "TryGetAttackVerb")]
public static class Patch_Pawn_TryGetAttackVerb
{
	private static void Postfix(ref Pawn __instance, ref Verb __result)
	{
		if ((VEFCompatibility.VerbPatch && __instance.AnimalOrWildMan() && __instance.Faction != null && __instance.Faction.IsPlayer) || (!__instance.AnimalOrWildMan() && (__instance.Faction == null || (__instance.Faction != Faction.OfInsects && __instance.Faction != Find.FactionManager.FirstFactionOfDef(FactionDefOfLocal.Insectoid)))) || (__result != null && !__result.IsMeleeAttack && !(__result.verbProps.range <= 1f)))
		{
			return;
		}
		foreach (Verb allVerb in __instance.verbTracker.AllVerbs)
		{
			if (allVerb.verbProps.range > 1f)
			{
				__result = allVerb;
				break;
			}
		}
	}
}


