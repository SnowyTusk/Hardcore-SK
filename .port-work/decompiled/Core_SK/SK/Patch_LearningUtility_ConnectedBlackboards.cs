using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(LearningUtility))]
[HarmonyPatch("ConnectedBlackboards")]
public class Patch_LearningUtility_ConnectedBlackboards
{
	public static bool Prefix(ref int __result, Thing desk)
	{
		int num = 0;
		CompAffectedByFacilities compAffectedByFacilities = desk.TryGetComp<CompAffectedByFacilities>();
		if (compAffectedByFacilities != null)
		{
			foreach (Thing item in compAffectedByFacilities.LinkedFacilitiesListForReading)
			{
				if (item.def == ThingDefOf.Blackboard || (item.def.building != null && item.def.building.buildingTags.Contains("HSK_Blackboard")))
				{
					num++;
					if (num >= 3)
					{
						break;
					}
				}
			}
		}
		__result = num;
		return false;
	}
}


