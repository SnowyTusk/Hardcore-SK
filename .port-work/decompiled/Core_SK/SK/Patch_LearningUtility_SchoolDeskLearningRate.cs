using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(LearningUtility))]
[HarmonyPatch("SchoolDeskLearningRate")]
public class Patch_LearningUtility_SchoolDeskLearningRate
{
	public static void Postfix(ref float __result, Thing schoolDesk)
	{
		if (schoolDesk.def.building == null || schoolDesk.def.building.buildingTags == null || !schoolDesk.def.building.buildingTags.Contains("HSK_SchoolDesk"))
		{
			return;
		}
		if (!schoolDesk.def.statBases.Where((StatModifier s) => s.stat.defName == "SchoolLearningRateFactor").EnumerableNullOrEmpty())
		{
			__result = schoolDesk.def.statBases.First((StatModifier s) => s.stat.defName == "SchoolLearningRateFactor").value + (float)LearningUtility.ConnectedBlackboards(schoolDesk) * 0.2f;
		}
		else
		{
			__result = 1f + (float)LearningUtility.ConnectedBlackboards(schoolDesk) * 0.2f;
		}
	}
}


