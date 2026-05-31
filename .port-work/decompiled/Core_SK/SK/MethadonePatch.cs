using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch]
public static class MethadonePatch
{
	[HarmonyPatch(/*Could not decode attribute arguments.*/)]
	[HarmonyPostfix]
	public static void InhibitWithdrawal(ref int __result, Hediff_Addiction __instance)
	{
		if (__instance.pawn.health.hediffSet.HasHediff(HediffDefOfLocal.MethadoneHigh))
		{
			__result = 0;
		}
	}
}


