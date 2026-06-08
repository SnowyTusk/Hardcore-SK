using HarmonyLib;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(DeepResourceGrid), "GetCellExtraColor")]
internal class Patch_DeepResourceGrid_GetCellExtraColor
{
	private unsafe static bool Prefix(DeepResourceGrid __instance, ref Color __result, int index)
	{
		if (__instance == null)
		{
			return true;
		}
		Map value = Traverse.Create((object)__instance).Field("map").GetValue<Map>();
		if (value?.cellIndices == null)
		{
			return true;
		}
		IntVec3 c = value.cellIndices.IndexToCell(index);
		int num = __instance.CountAt(c);
		ThingDef thingDef = __instance.ThingDefAt(c);
		if (thingDef == null || !(thingDef.graphicData?.color).HasValue)
		{
			return true;
		}
		Color color = thingDef.graphicData.color;
		float a = Mathf.Lerp(0.15f, 0.45f, (float)num / (float)thingDef.deepCountPerCell);
		Color color2 = new Color(color.r, color.g, color.b, a);
		__result = color2;
		return false;
	}
}


