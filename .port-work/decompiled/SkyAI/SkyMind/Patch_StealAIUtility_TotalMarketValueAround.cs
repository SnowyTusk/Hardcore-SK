using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(StealAIUtility))]
[HarmonyPatch("TotalMarketValueAround")]
public class Patch_StealAIUtility_TotalMarketValueAround
{
	private static List<Thing> tmpToSteal = new List<Thing>();

	private static bool Prefix(ref float __result, ref List<Pawn> pawns)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		float num = 0f;
		tmpToSteal.Clear();
		for (int i = 0; i < pawns.Count; i++)
		{
			if (pawns[i].Spawned && StealAIUtility.TryFindBestItemToSteal(pawns[i].Position, pawns[i].Map, 7f, out var item, pawns[i], tmpToSteal) && pawns[i].Map.areaManager.Home[item.Position])
			{
				num += StealAIUtility.GetValue(item);
				tmpToSteal.Add(item);
			}
		}
		tmpToSteal.Clear();
		__result = num;
		return false;
	}
}

