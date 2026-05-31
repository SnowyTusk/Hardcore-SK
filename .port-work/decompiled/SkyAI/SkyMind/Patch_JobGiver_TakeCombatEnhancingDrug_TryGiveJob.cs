using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

[HarmonyPatch(typeof(JobGiver_TakeCombatEnhancingDrug))]
[HarmonyPatch("TryGiveJob")]
public class Patch_JobGiver_TakeCombatEnhancingDrug_TryGiveJob
{
	private static void Postfix(ref JobGiver_TakeCombatEnhancingDrug __instance, ref Pawn pawn, ref Job __result)
	{
		if (!SkyAiCore.Settings.debugDisableSkyAI && __result != null && __result.targetA != null && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: TakeCombatEnhancingDrug. Job target: {__result.targetA}");
		}
	}
}

