using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public static class RazorRainUtility
{
	private static List<List<Thing>> tempList = new List<List<Thing>>();

	public static void MakeRazorRainAt(IntVec3 loc, Map map)
	{
		GenSpawn.Spawn((RazorRainIncoming)ThingMaker.MakeThing(ThingDefOfLocal.RazorRainIncoming), loc, map);
	}

	public static void DropThingsNear(IntVec3 dropCenter, Map map, IEnumerable<Thing> things, int openDelay = 30, bool canInstaDropDuringInit = true, bool leaveSlag = false)
	{
		foreach (Thing thing in things)
		{
			List<Thing> list = new List<Thing>();
			list.Add(thing);
			tempList.Add(list);
		}
		DropThingGroupsNear(dropCenter, map, tempList, openDelay, canInstaDropDuringInit, leaveSlag);
		tempList.Clear();
	}

	public static void DropThingGroupsNear(IntVec3 dropCenter, Map map, List<List<Thing>> thingsGroups, int openDelay = 30, bool canInstaDropDuringInit = true, bool leaveSlag = false, bool canRoofPunch = true)
	{
		foreach (List<Thing> thingsGroup in thingsGroups)
		{
			if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out var result, allowFogged: true, canRoofPunch))
			{
				Log.Warning(string.Concat("DropThingsNear failed to find a place to drop ", thingsGroup.FirstOrDefault(), " near ", dropCenter, ". Dropping on random square instead."));
				result = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Standable(map) && !map.roofGrid.Roofed(c) && !map.fogGrid.IsFogged(c), map);
			}
			foreach (Thing item in thingsGroup)
			{
				if (item is ThingWithComps thingWithComps && thingWithComps.GetComp<CompForbiddable>() != null)
				{
					thingWithComps.GetComp<CompForbiddable>().Forbidden = true;
				}
			}
			if (canInstaDropDuringInit && Find.TickManager.TicksGame < 2)
			{
				foreach (Thing item2 in thingsGroup)
				{
					GenPlace.TryPlaceThing(item2, result, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
				}
			}
			else
			{
				result = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Standable(map) && !map.roofGrid.Roofed(c) && !map.fogGrid.IsFogged(c), map);
				MakeRazorRainAt(result, map);
			}
		}
	}
}


