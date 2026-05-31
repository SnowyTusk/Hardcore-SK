using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(RoomRoleWorker_Classroom))]
[HarmonyPatch("GetScore")]
public class Patch_RoomRoleWorker_Classroom_GetScore
{
	public static void Postfix(ref float __result, Room room)
	{
		if (!ModsConfig.BiotechActive)
		{
			__result = 0f;
			return;
		}
		List<Thing> containedAndAdjacentThings = room.ContainedAndAdjacentThings;
		int num = 0;
		for (int i = 0; i < containedAndAdjacentThings.Count; i++)
		{
			if (containedAndAdjacentThings[i] != null)
			{
				Thing thing = containedAndAdjacentThings[i];
				if (thing.def.IsBed && thing.def.building.bed_humanlike)
				{
					__result = 0f;
					return;
				}
				if (thing.def.building != null && thing.def.building.buildingTags != null && (thing.def.building.buildingTags.Contains("HSK_SchoolDesk") || thing.def.building.buildingTags.Contains("HSK_Blackboard")))
				{
					num++;
				}
			}
		}
		if (__result != 0f && num != 0)
		{
			__result = ((float)num + __result / 8f) * 8f;
		}
		else
		{
			__result = (float)num * 8f;
		}
	}
}


