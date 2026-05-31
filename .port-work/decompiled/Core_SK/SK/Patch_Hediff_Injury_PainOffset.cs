using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Hediff_Injury))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class Patch_Hediff_Injury_PainOffset
{
	private static bool Prefix(Hediff_Injury __instance, ref float __result)
	{
		if (__instance == null)
		{
			return true;
		}
		if (__instance.Part != null && __instance.pawn.health != null && __instance.Part.def.IsSolid(__instance.Part, __instance.pawn.health.hediffSet.hediffs))
		{
			__result = 0f;
			return false;
		}
		return true;
	}
}


