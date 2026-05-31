using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(LearningUtility))]
[HarmonyPatch("LearningRateFactor")]
public class Patch_LearningUtility_LearningRateFactor
{
	public static void Postfix(ref float __result, Pawn pawn)
	{
		Job curJob = pawn.CurJob;
		float num = pawn.GetStatValue(StatDefOf.LearningRateFactor);
		if ((curJob.targetA.HasThing && curJob.targetA.Thing.def == ThingDefOf.SchoolDesk) || (curJob.targetA.HasThing && curJob.targetA.Thing.def != null && curJob.targetA.Thing.def.building != null && curJob.targetA.Thing.def.building.buildingTags != null && curJob.targetA.Thing.def.building.buildingTags.Contains("HSK_SchoolDesk")))
		{
			num *= LearningUtility.SchoolDeskLearningRate(curJob.targetA.Thing);
		}
		__result = num;
	}
}


