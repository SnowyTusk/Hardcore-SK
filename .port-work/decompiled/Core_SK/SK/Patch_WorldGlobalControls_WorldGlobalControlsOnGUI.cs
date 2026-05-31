using HarmonyLib;
using RimWorld.Planet;

namespace SK;

[HarmonyPatch]
[HarmonyPatch(typeof(WorldGlobalControls))]
[HarmonyPatch("WorldGlobalControlsOnGUI")]
public static class Patch_WorldGlobalControls_WorldGlobalControlsOnGUI
{
	public static void Prefix()
	{
		WorldSearchBar.DrawSeachBox();
	}
}


