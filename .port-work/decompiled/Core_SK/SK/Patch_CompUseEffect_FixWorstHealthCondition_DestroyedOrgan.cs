using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CompUseEffect_FixWorstHealthCondition), "DoEffect")]
public static class Patch_CompUseEffect_FixWorstHealthCondition_DestroyedOrgan
{
	private static List<string> sourceDefs = new List<string> { "ConsciousnessSource", "BloodPumpingSource", "BreathingSource", "BloodFiltrationLiver", "BloodFiltrationKidney", "MetabolismSource" };

	[HarmonyPrefix]
	public static bool PrioritizeDestroyedOrgans(CompUseEffect_FixWorstHealthCondition __instance, Pawn usedBy)
	{
		BodyPartRecord bodyPartRecord = FindMissingOrgan(usedBy);
		if (bodyPartRecord != null)
		{
			AccessTools.Method(typeof(HealthUtility), "Cure", new Type[2]
			{
				typeof(BodyPartRecord),
				typeof(Pawn)
			}, (Type[])null).Invoke(null, new object[2] { bodyPartRecord, usedBy });
			return false;
		}
		return true;
	}

	private static BodyPartRecord FindMissingOrgan(Pawn pawn)
	{
		BodyPartRecord bodyPartRecord = null;
		foreach (Hediff_MissingPart missingPartsCommonAncestor in pawn.health.hediffSet.GetMissingPartsCommonAncestors())
		{
			BodyPartTagDef bodyPartTagDef = missingPartsCommonAncestor.Part.def.tags.Find((BodyPartTagDef x) => sourceDefs.Contains(x.defName));
			if (bodyPartTagDef != null && (bodyPartRecord == null || sourceDefs.IndexOf(bodyPartTagDef.defName) < sourceDefs.IndexOf(bodyPartRecord.def.tags.Find((BodyPartTagDef x) => sourceDefs.Contains(x.defName)).defName)))
			{
				bodyPartRecord = missingPartsCommonAncestor.Part;
			}
		}
		return bodyPartRecord;
	}
}


