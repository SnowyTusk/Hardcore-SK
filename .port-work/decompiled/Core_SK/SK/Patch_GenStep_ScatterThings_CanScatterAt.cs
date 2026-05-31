using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(GenStep_ScatterThings))]
[HarmonyPatch("CanScatterAt")]
public class Patch_GenStep_ScatterThings_CanScatterAt
{
	private static void Postfix(GenStep_ScatterThings __instance, ref bool __result, IntVec3 loc, Map map)
	{
		if (!__result)
		{
			return;
		}
		foreach (IntVec3 item in GenRadial.RadialCellsAround(loc, 4f, useCenter: true))
		{
			if (!item.InBounds(map))
			{
				continue;
			}
			foreach (Thing thing in item.GetThingList(map))
			{
				if (thing.def.HasModExtension<ThingGround>())
				{
					__result = false;
					break;
				}
			}
		}
	}
}


