using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(DropPodUtility), "DropThingGroupsNear")]
public static class Patch_DropPodUtility_DropThingGroupsNear
{
	private static bool Prefix(IntVec3 dropCenter, Map map, List<List<Thing>> thingsGroups, int openDelay = 110, bool instaDrop = false, bool leaveSlag = false, bool canRoofPunch = true, bool forbid = true, bool allowFogged = true, bool canTransfer = false, Faction faction = null)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		foreach (List<Thing> thingsGroup in thingsGroups)
		{
			IntVec3 result;
			bool canRoofPunchResult = canRoofPunch || !DropCellFinder.TryFindDropSpotNear(dropCenter, map, out result, allowFogged, canRoofPunch: true);
			if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out result, allowFogged: true, canRoofPunchResult))
			{
				Log.Warning(string.Concat("DropThingsNear failed to find a place to drop ", thingsGroup.FirstOrDefault(), " near ", dropCenter, ". Dropping on random square instead."));
				result = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Walkable(map), map);
			}
			for (int num = 0; num < thingsGroup.Count; num++)
			{
				thingsGroup[num].SetForbidden(value: true, warnOnFail: false);
			}
			if (!instaDrop)
			{
				ActiveTransporterInfo val = new ActiveTransporterInfo();
				foreach (Thing item in thingsGroup)
				{
					val.innerContainer.TryAdd(item);
				}
				val.openDelay = openDelay;
				val.leaveSlag = leaveSlag;
				DropPodUtility.MakeDropPodAt(result, map, val, faction);
				continue;
			}
			foreach (Thing item2 in thingsGroup)
			{
				GenPlace.TryPlaceThing(item2, result, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
			}
		}
		return false;
	}
}


