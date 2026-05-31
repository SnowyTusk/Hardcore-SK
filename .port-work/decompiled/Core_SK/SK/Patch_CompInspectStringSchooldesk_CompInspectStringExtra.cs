using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CompInspectStringSchooldesk))]
[HarmonyPatch("CompInspectStringExtra")]
public class Patch_CompInspectStringSchooldesk_CompInspectStringExtra
{
	public static bool Prefix(CompInspectStringSchooldesk __instance, ref string __result)
	{
		float num = LearningUtility.SchoolDeskLearningRate(__instance.parent);
		__result = (((double)num != 1.0) ? (__instance.Props.inspectString + ": " + num.ToStringPercent()) : null);
		return false;
	}
}


