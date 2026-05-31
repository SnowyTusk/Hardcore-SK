using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class Thing_MeteorSpawner : ThingWithComps
{
	private const float FogClearRadius = 4.5f;

	private const int numMaxEvents = 30;

	private const int numMinEvents = 20;

	private const int numMaxMeteors = 4;

	private const int numMinMeteors = 2;

	private int numMeteorEventCount;

	private Random random = new Random();

	private static readonly string[] boudlerTypes = new string[11]
	{
		"SandstoneBoulder", "LimestoneBoulder", "GraniteBoulder", "SlateBoulder", "MarbleBoulder", "MineralBoulder", "SilverBoulder", "AluminiumBoulder", "IronBoulder", "CopperBoulder",
		"UraniumBoulder"
	};

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		numMeteorEventCount = random.Next(15, 25);
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void TickRare()
	{
		if (random.Next(2) == 1)
		{
			DoMeteorEvent();
		}
	}

	private void DoMeteorEvent()
	{
		numMeteorEventCount--;
		if (numMeteorEventCount < 0)
		{
			Find.LetterStack.ReceiveLetter("MeteorStopLabel".Translate(), "MeteorStopDesc".Translate(), LetterDefOf.PositiveEvent, null, null, null, null, null, 0, playSound: true);
			Destroy();
			return;
		}
		int num = random.Next(1, 8);
		IntVec3 dropCenter = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq), base.Map);
		ThingDef thingDef = ThingDef.Named(boudlerTypes.RandomElement());
		List<Thing> list = new List<Thing>();
		while (list.Count < num)
		{
			Thing item = ThingMaker.MakeThing(thingDef);
			list.Add(item);
		}
		MeteorUtility.DropThingsNear(dropCenter, base.Map, list, 1);
	}
}


