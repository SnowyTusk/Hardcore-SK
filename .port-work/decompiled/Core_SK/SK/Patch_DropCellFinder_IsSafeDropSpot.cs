using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(DropCellFinder), "IsSafeDropSpot")]
internal class Patch_DropCellFinder_IsSafeDropSpot
{
	private static void Postfix(ref bool __result, IntVec3 cell, Map map)
	{
		if (__result && map != null && SK_Utility.HasThickRoofOnPosition(cell, map))
		{
			__result = false;
		}
	}
}


