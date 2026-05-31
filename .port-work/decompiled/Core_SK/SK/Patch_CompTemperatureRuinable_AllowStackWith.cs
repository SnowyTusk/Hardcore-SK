using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CompTemperatureRuinable), "AllowStackWith")]
public static class Patch_CompTemperatureRuinable_AllowStackWith
{
	public static bool Prefix(ref bool __result, Thing other)
	{
		if (other == null || !other.HasComp<CompTemperatureRuinable>())
		{
			__result = false;
			return false;
		}
		return true;
	}
}


