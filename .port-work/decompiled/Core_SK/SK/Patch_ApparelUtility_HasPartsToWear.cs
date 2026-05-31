using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ApparelUtility))]
[HarmonyPatch("HasPartsToWear")]
internal static class Patch_ApparelUtility_HasPartsToWear
{
	private static bool Prefix(ref bool __result, Pawn p, ThingDef apparel)
	{
		__result = HasPartsToWear(p, apparel);
		return false;
	}

	public static bool HasPartsToWear(Pawn p, ThingDef apparel)
	{
		List<Hediff> hediffs = p.health.hediffSet.hediffs;
		bool flag = false;
		for (int i = 0; i < hediffs.Count; i++)
		{
			if (hediffs[i] is Hediff_MissingPart)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		IEnumerable<BodyPartRecord> notMissingParts = GetNotMissingParts(p.health.hediffSet);
		List<BodyPartGroupDef> groups = apparel.apparel.bodyPartGroups;
		int i2 = 0;
		while (i2 < groups.Count)
		{
			if (notMissingParts.Any((BodyPartRecord x) => x.IsInGroup(groups[i2])))
			{
				return true;
			}
			int num = i2 + 1;
			i2 = num;
		}
		return false;
	}

	public static IEnumerable<BodyPartRecord> GetNotMissingParts(HediffSet hediffSet)
	{
		List<BodyPartRecord> allPartsList = hediffSet.pawn.def.race.body.AllParts;
		for (int i = 0; i < allPartsList.Count; i++)
		{
			BodyPartRecord bodyPartRecord = allPartsList[i];
			if (!PartIsMissing(hediffSet, bodyPartRecord))
			{
				yield return bodyPartRecord;
			}
		}
	}

	public static bool PartIsMissing(HediffSet hediffSet, BodyPartRecord part)
	{
		foreach (Hediff hediff in hediffSet.hediffs)
		{
			if (hediff.Part == part && hediff is Hediff_MissingPart && !hediffSet.PartOrAnyAncestorHasDirectlyAddedParts(part))
			{
				return true;
			}
		}
		return false;
	}
}


