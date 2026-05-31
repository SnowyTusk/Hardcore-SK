using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

public class Thing_RazorSpawner : ThingWithComps
{
	private int numRazorEventCount;

	private Random random = new Random();

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		numRazorEventCount = random.Next(15, 30);
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void TickRare()
	{
		if (random.Next(2) == 1)
		{
			DoRazorRainEvent();
		}
	}

	private void DoRazorRainEvent()
	{
		numRazorEventCount--;
		if (numRazorEventCount < 0)
		{
			Find.LetterStack.ReceiveLetter("RazorOverLabel".Translate(), "RazorOverDesc".Translate(), LetterDefOf.PositiveEvent);
			Destroy();
			return;
		}
		int num = random.Next(1, 30);
		IntVec3 dropCenter = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Standable(base.Map) && !base.Map.roofGrid.Roofed(c) && !base.Map.fogGrid.IsFogged(c), base.Map);
		List<Thing> list = new List<Thing>();
		while (list.Count < num)
		{
			Thing item = ThingMaker.MakeThing(ThingDefOfLocal.RazorRainIncoming);
			list.Add(item);
		}
		RazorRainUtility.DropThingsNear(dropCenter, base.Map, list, 1);
	}
}


