using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch(typeof(Building_WorkTable), "UsableForBillsAfterFueling")]
internal static class Patch_Building_WorkTable_UsableForBillsAfterFueling
{
	private static bool Prefix(Building_WorkTable __instance, ref bool __result)
	{
		CompFlickable comp = __instance.GetComp<CompFlickable>();
		if (comp != null && !comp.SwitchIsOn)
		{
			__result = false;
			return false;
		}
		return true;
	}
}


