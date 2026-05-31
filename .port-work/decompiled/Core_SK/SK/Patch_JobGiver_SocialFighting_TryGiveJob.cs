using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(JobGiver_SocialFighting))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_SocialFighting_TryGiveJob
{
	private static void Postfix(Pawn pawn, ref Job __result)
	{
		if (!pawn.story.traits.HasTrait(TraitDefOfLocal.Masochist) && pawn.health.hediffSet.PainTotal > 0.5f)
		{
			__result = null;
			return;
		}
		Pawn otherPawn = ((MentalState_SocialFighting)pawn.MentalState).otherPawn;
		if (!pawn.story.traits.HasTrait(TraitDefOf.Bloodlust) && otherPawn.health.hediffSet.PainTotal > 0.5f)
		{
			__result = null;
		}
		else if (!MentalState_PleaseJustGiveUpWhenSocialFighting.CanPawnFightWithCurrentHealth(pawn) || !MentalState_PleaseJustGiveUpWhenSocialFighting.CanPawnFightWithCurrentHealth(otherPawn))
		{
			__result = null;
		}
	}
}


