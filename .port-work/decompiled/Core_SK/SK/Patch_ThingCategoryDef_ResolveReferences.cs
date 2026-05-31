using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ThingCategoryDef), "ResolveReferences")]
public static class Patch_ThingCategoryDef_ResolveReferences
{
	private static readonly AccessTools.FieldRef<ThingCategoryDef, List<ThingDef>> sortedChildThingDefsCachedRef = AccessTools.FieldRefAccess<ThingCategoryDef, List<ThingDef>>("sortedChildThingDefsCached");

	public static void Postfix(ThingCategoryDef __instance)
	{
		if (!Controller.Settings.sortFiltersByMarketValue)
		{
			return;
		}
		List<ThingDef> list = sortedChildThingDefsCachedRef.Invoke(__instance);
		if (list != null)
		{
			list = (from t in list
				orderby t.BaseMarketValue descending, t.label
				select t).ToList();
			sortedChildThingDefsCachedRef.Invoke(__instance) = list;
		}
	}
}


