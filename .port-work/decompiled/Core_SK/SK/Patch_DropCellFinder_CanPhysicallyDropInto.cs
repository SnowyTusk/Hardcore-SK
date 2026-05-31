using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(DropCellFinder), "CanPhysicallyDropInto")]
internal class Patch_DropCellFinder_CanPhysicallyDropInto
{
	private static void Postfix(ref bool __result, IntVec3 c, Map map)
	{
		if (__result && map != null && SK_Utility.HasThickRoofOnPosition(c, map))
		{
			__result = false;
		}
	}
}


