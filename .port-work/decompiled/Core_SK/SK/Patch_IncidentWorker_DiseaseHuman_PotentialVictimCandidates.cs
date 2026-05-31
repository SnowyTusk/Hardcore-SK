using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(IncidentWorker_DiseaseHuman))]
[HarmonyPatch("PotentialVictimCandidates")]
public class Patch_IncidentWorker_DiseaseHuman_PotentialVictimCandidates
{
	public static void Postfix(ref IEnumerable<Pawn> __result)
	{
		if (__result.EnumerableNullOrEmpty())
		{
			return;
		}
		List<Pawn> list = new List<Pawn>();
		foreach (Pawn item in __result)
		{
			if (item?.RaceProps?.BloodDef != ThingDefOfLocal.ChjFilthCoolant)
			{
				list.Add(item);
			}
		}
		__result = list;
	}
}


