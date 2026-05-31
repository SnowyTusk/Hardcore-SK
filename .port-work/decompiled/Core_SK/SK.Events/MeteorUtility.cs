using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public static class MeteorUtility
{
	private static List<List<Thing>> tempList = new List<List<Thing>>();

	public static void MakeMeteorAt(IntVec3 loc, MeteorInfo info, Map map, float radius, float explosion)
	{
		MeteorIncoming obj = (MeteorIncoming)ThingMaker.MakeThing(ThingDefOfLocal.MeteorIncoming);
		obj.contents = info;
		obj.radius = radius;
		obj.explosion = explosion;
		GenSpawn.Spawn(obj, loc, map);
	}

	public static void DropThingsNear(IntVec3 dropCenter, Map map, IEnumerable<Thing> things, int openDelay = 110, bool canInstaDropDuringInit = true, bool leaveSlag = false)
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

	public static void DropThingGroupsNear(IntVec3 dropCenter, Map map, List<List<Thing>> thingsGroups, int openDelay = 110, bool canInstaDropDuringInit = true, bool leaveSlag = false)
	{
		foreach (List<Thing> thingsGroup in thingsGroups)
		{
			if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out var result, allowFogged: false, canRoofPunch: false))
			{
				Log.Warning(string.Concat("DropThingsNear failed to find a place to drop ", thingsGroup.FirstOrDefault(), " near ", dropCenter, ". Dropping on random square instead."));
				result = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Walkable(map), map);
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
				continue;
			}
			MeteorInfo meteorInfo = new MeteorInfo();
			foreach (Thing item3 in thingsGroup)
			{
				if (!meteorInfo.containedThings.Contains(item3))
				{
					meteorInfo.containedThings.Add(item3);
				}
			}
			meteorInfo.openDelay = openDelay;
			meteorInfo.leaveSlag = leaveSlag;
			MakeMeteorAt(result, meteorInfo, map, Rand.RangeInclusive(3, 5), 4f);
		}
	}
}


