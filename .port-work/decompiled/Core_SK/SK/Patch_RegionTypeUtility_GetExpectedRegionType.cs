using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(RegionTypeUtility))]
[HarmonyPatch("GetExpectedRegionType")]
public class Patch_RegionTypeUtility_GetExpectedRegionType
{
	public static bool Prefix(ref RegionType __result, ref IntVec3 c, Map map)
	{
		if (!c.InBounds(map))
		{
			__result = RegionType.None;
			return false;
		}
		if (c.GetDoor(map) != null)
		{
			__result = RegionType.Portal;
			return false;
		}
		if (c.GetFence(map) != null)
		{
			__result = RegionType.Fence;
			return false;
		}
		if (c.Walkable(map))
		{
			__result = RegionType.Normal;
			return false;
		}
		List<Thing> thingList = c.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			if (thingList[i].def.Fillage == FillCategory.Full)
			{
				__result = RegionType.None;
				return false;
			}
			if (thingList[i].def.HasModExtension<EmbrasureExtension>())
			{
				__result = RegionType.None;
				return false;
			}
		}
		__result = RegionType.ImpassableFreeAirExchange;
		return false;
	}
}


