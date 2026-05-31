using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch]
public class Patch_CompPower
{
	[HarmonyReversePatch(/*Could not decode attribute arguments.*/)]
	[HarmonyPatch(typeof(CompPower), "CompInspectStringExtra")]
	public static string CompPower(CompPower __instance)
	{
		return __instance.CompInspectStringExtra();
	}
}


