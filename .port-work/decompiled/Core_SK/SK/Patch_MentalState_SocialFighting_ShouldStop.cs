using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(MentalState_SocialFighting))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class Patch_MentalState_SocialFighting_ShouldStop
{
	private static bool Prefix(MentalState_SocialFighting __instance, ref bool __result)
	{
		if (!__instance.otherPawn.Spawned)
		{
			__result = true;
			return false;
		}
		if (!MentalState_PleaseJustGiveUpWhenSocialFighting.IsOtherPawnSocialFightingWithMe(__instance.pawn, __instance.otherPawn))
		{
			__result = true;
			return false;
		}
		if (__instance.pawn.story.traits.HasTrait(TraitDefOf.Bloodlust) && !__instance.otherPawn.Dead && !__instance.otherPawn.Downed)
		{
			__result = false;
			return false;
		}
		if (__instance.otherPawn.Dead || __instance.otherPawn.Downed)
		{
			__result = true;
			return false;
		}
		if (__instance.Age >= __instance.def.minTicksBeforeRecovery / 2)
		{
			foreach (PawnRelationDef relation in __instance.pawn.GetRelations(__instance.otherPawn))
			{
				if ((relation == PawnRelationDefOf.Lover || relation == PawnRelationDefOf.Fiance || relation == PawnRelationDefOf.Spouse) && __instance.pawn.relations.OpinionOf(__instance.otherPawn) >= 1 && Rand.Value <= 0.85f)
				{
					__result = true;
					return false;
				}
			}
		}
		if (!__instance.pawn.story.traits.HasTrait(TraitDefOfLocal.Masochist) && __instance.pawn.health.hediffSet.PainTotal > 0.6f)
		{
			__result = true;
			return false;
		}
		if (!MentalState_PleaseJustGiveUpWhenSocialFighting.CanPawnFightWithCurrentHealth(__instance.pawn))
		{
			__result = true;
			return false;
		}
		__result = false;
		return false;
	}
}


