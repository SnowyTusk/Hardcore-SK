using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CompPowerTrader), "CompInspectStringExtra")]
internal class Patch_CompPowerTrader_LowIdle
{
	[HarmonyPrefix]
	public static bool CompInspectStringExtra_Prefix(CompPowerTrader __instance, ref string __result)
	{
		if (__instance.parent.TryGetComp<CompPowerLowIdleDraw>() != null && __instance.parent.TryGetComp<CompPowerLowIdleDraw>().LowPowerMode)
		{
			string text = "PowerNeeded".Translate() + ": " + (0f - __instance.parent.TryGetComp<CompPowerLowIdleDraw>().IdlePower).ToString("#####0") + " W";
			text += " (" + "PowerActiveNeeded".Translate(__instance.Props.PowerConsumption.ToString("#####0")) + ")";
			__result = text + "\n" + Patch_CompPower.CompPower(__instance);
			return false;
		}
		return true;
	}
}


