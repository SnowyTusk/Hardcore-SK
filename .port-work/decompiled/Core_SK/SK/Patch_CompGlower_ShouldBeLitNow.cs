using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CompGlower))]
[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public class Patch_CompGlower_ShouldBeLitNow
{
	private static bool Prefix(CompGlower __instance, ref bool __result)
	{
		if (!__instance.parent.Spawned)
		{
			return true;
		}
		if (__instance is CompGlowerToggleable { Lit: false })
		{
			__result = false;
			return false;
		}
		CompFueled compFueled = __instance.fueledComp();
		if (compFueled != null && !compFueled.IsWorking)
		{
			__result = false;
			return false;
		}
		return true;
	}
}


