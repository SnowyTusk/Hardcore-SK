using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public static class NuclearStrikeUtility
{
	private static List<List<Thing>> tempList = new List<List<Thing>>();

	public static void MakeNuclearStrikeAt(IntVec3 loc, Map map)
	{
		GenSpawn.Spawn((NuclearStrikeIncoming)ThingMaker.MakeThing(ThingDefOfLocal.NuclearStrikeIncoming), loc, map);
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
				MakeNuclearStrikeAt(result, map);
			}
		}
	}

	public static void Impact(Thing explosive, Map map, Thing resultThing)
	{
		SK_Utility.DoRoofPunch(explosive.Position, map);
		float num = Mathf.Max(Mathf.Max(explosive.def.Size.x, explosive.def.Size.z), Mathf.Max(explosive.Graphic.drawSize.x, explosive.Graphic.drawSize.y)) * (float)Rand.RangeInclusive(3, 4);
		for (int i = 0; i < 6; i++)
		{
			FleckMaker.ThrowDustPuff(explosive.TrueCenter() + Gen.RandomHorizontalVector(1f), map, 1.2f);
		}
		FleckMaker.ThrowLightningGlow(explosive.TrueCenter(), map, num);
		Crater obj = (Crater)ThingMaker.MakeThing(ThingDefOfLocal.Crater);
		obj.impactRadius = num;
		DoImpactExplosion(explosive, map, num);
		if (!map.components.Exists((MapComponent component) => component.GetType() == typeof(MapCompCameraShaker)))
		{
			map.components.Add(new MapCompCameraShaker(map));
		}
		MapCompCameraShaker.DoShake(num * 0.02f);
		GenSpawn.Spawn(obj, explosive.Position, map, Rot4.North);
		if (resultThing != null)
		{
			GenSpawn.Spawn(resultThing, explosive.Position, map);
		}
		explosive.Destroy();
	}

	public static void DoImpactExplosion(Thing instigator, Map map, float radius)
	{
		GenExplosion.DoExplosion(instigator.Position, map, radius, DamageDefOf.Bomb, instigator, Mathf.RoundToInt((float)DamageDefOf.Bomb.defaultDamage * radius * 3f), 2f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
	}
}


