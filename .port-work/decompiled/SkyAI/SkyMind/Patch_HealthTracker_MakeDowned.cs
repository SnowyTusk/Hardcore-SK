using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(Pawn_HealthTracker))]
[HarmonyPatch("MakeDowned")]
public class Patch_HealthTracker_MakeDowned
{
	public static void Postfix(ref Pawn_HealthTracker __instance, Pawn ___pawn)
	{
		if (__instance == null || ___pawn == null || SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		Pawn pawn = ___pawn;
		TraderCaravanRole traderCaravanRole = pawn.GetTraderCaravanRole();
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(pawn);
		if ((traderCaravanRole != TraderCaravanRole.Chattel && traderCaravanRole != TraderCaravanRole.Carrier) || mapComponent_SkyAI == null || mapComponent_SkyAI.pawnThings.NullOrEmpty())
		{
			return;
		}
		bool flag = false;
		List<ThingCountClass> list = (from t in mapComponent_SkyAI.pawnThings
			where t != null && t.owner == pawn
			select t.thingCount).FirstOrDefault();
		if (!list.NullOrEmpty())
		{
			int num = list.Count - 1;
			while (num >= 0 && !list.NullOrEmpty())
			{
				if (!mapComponent_SkyAI.lostThings.ContainsKey(list[num]))
				{
					mapComponent_SkyAI.lostThings.Add(list[num], pawn.Faction);
					if (SkyAiCore.Settings.debugPawnThingsOwner)
					{
						Log.Message($"{pawn} {pawn.Position}: HealthTracker_MakeDowned patch. Downed caravan carrier animal add item to lostThing dictionary: {list[num].thing} count: {list[num].Count}. Then item should be removed from pawnThingOwner.");
					}
					if (num <= 0)
					{
						flag = true;
					}
				}
				num--;
			}
		}
		if (!flag)
		{
			return;
		}
		PawnThingsOwner pawnThingsOwner = mapComponent_SkyAI.pawnThings.Where((PawnThingsOwner r) => r.owner == pawn).FirstOrDefault();
		if (pawnThingsOwner == null)
		{
			return;
		}
		if (SkyAiCore.Settings.debugPawnThingsOwner)
		{
			List<ThingCountClass> thingCount = pawnThingsOwner.thingCount;
			if (thingCount.NullOrEmpty())
			{
				Log.Message(string.Format("{0} {1}: HealthTracker_MakeDowned patch. Removed {2} with items: {3}", pawn, pawn.Position, pawnThingsOwner, GeneralExtensions.Join<ThingCountClass>((IEnumerable<ThingCountClass>)thingCount, (Func<ThingCountClass, string>)null, ", ")));
			}
			else
			{
				Log.Message($"{pawn} {pawn.Position}: HealthTracker_MakeDowned patch. Removed {pawnThingsOwner}. ThingCountClass list null or empty.");
			}
		}
		mapComponent_SkyAI.pawnThings.Remove(pawnThingsOwner);
	}
}

