using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(VisitorGiftForPlayerUtility))]
[HarmonyPatch("GiveGift")]
public class Patch_VisitorGiftForPlayerUtility_GiveGift
{
	private static void UpdateGiftGivers(List<Pawn> possibleGivers)
	{
		foreach (Pawn possibleGiver in possibleGivers)
		{
			MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(possibleGiver);
			if (mapComponent_SkyAI == null)
			{
				continue;
			}
			List<Pawn> list = new List<Pawn>();
			int num = mapComponent_SkyAI.pawnThings.Count - 1;
			while (num >= 0 && !mapComponent_SkyAI.pawnThings.NullOrEmpty())
			{
				PawnThingsOwner pawnThingsOwner = mapComponent_SkyAI.pawnThings[num];
				if (((pawnThingsOwner != null) & (pawnThingsOwner.owner != null)) && pawnThingsOwner.owner == possibleGiver && !list.Contains(pawnThingsOwner.owner))
				{
					list.Add(pawnThingsOwner.owner);
					mapComponent_SkyAI.pawnThings.Remove(pawnThingsOwner);
					break;
				}
				num--;
			}
			foreach (Pawn item2 in list)
			{
				PawnThingsOwner item = AdvancedAI_CaravanUtility.PawnOwnerThingsList(item2);
				if (!mapComponent_SkyAI.pawnThings.Contains(item))
				{
					mapComponent_SkyAI.pawnThings.Add(item);
				}
			}
		}
	}

	public static void Postfix(List<Pawn> possibleGivers)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		try
		{
			UpdateGiftGivers(possibleGivers);
		}
		catch (Exception arg)
		{
			Log.Error($"VisitorGiftForPlayerUtility_GiveGift postfix patch exception: {arg}");
		}
	}
}

