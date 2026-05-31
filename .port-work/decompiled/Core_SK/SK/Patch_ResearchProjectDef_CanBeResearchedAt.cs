using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ResearchProjectDef), "CanBeResearchedAt", new Type[]
{
	typeof(Building_ResearchBench),
	typeof(bool)
})]
internal static class Patch_ResearchProjectDef_CanBeResearchedAt
{
	internal static void Postfix(ResearchProjectDef __instance, ref bool __result, Building_ResearchBench bench, bool ignoreResearchBenchPowerStatus)
	{
		if (__result || !__instance.HasModExtension<AdvancedResearchExtension>())
		{
			return;
		}
		List<ThingDef> requiredResearchBuildings = __instance.GetModExtension<AdvancedResearchExtension>().requiredResearchBuildings;
		if (requiredResearchBuildings.NullOrEmpty() || !requiredResearchBuildings.Contains(bench.def))
		{
			return;
		}
		__result = true;
		if (__instance.requiredResearchFacilities.NullOrEmpty())
		{
			return;
		}
		CompAffectedByFacilities affectedByFacilities = bench.TryGetComp<CompAffectedByFacilities>();
		if (affectedByFacilities == null)
		{
			__result = false;
		}
		List<Thing> linkedFacilitiesListForReading = affectedByFacilities.LinkedFacilitiesListForReading;
		int i;
		for (i = 0; i < __instance.requiredResearchFacilities.Count; i++)
		{
			if (linkedFacilitiesListForReading.Find((Thing x) => x.def == __instance.requiredResearchFacilities[i] && affectedByFacilities.IsFacilityActive(x)) == null)
			{
				__result = false;
			}
		}
	}
}


