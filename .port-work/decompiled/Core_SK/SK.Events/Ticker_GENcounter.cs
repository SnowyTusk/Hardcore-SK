using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class Ticker_GENcounter : Building
{
	private int infectionCounter;

	private int infectionTime;

	private int possibleAnimalsCount;

	private int maxNumInfected;

	private bool infectionhasstarged;

	private HediffDef selectedDisease;

	private List<Pawn> possibleAnimalList;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref infectionCounter, "infectionCounter", 0, forceSave: true);
		Scribe_Values.Look(ref infectionTime, "infectionTime", 0, forceSave: true);
		Scribe_Values.Look(ref possibleAnimalsCount, "possibleAnimalsCount", 0, forceSave: true);
		Scribe_Values.Look(ref maxNumInfected, "maxNumInfected", 0, forceSave: true);
		Scribe_Values.Look(ref infectionhasstarged, "infectionhasstarged", defaultValue: true, forceSave: true);
		Scribe_Defs.Look(ref selectedDisease, "selectedDisease");
		Scribe_Collections.Look(ref possibleAnimalList, "possibleAnimals", LookMode.Deep, null);
	}

	protected override void Tick()
	{
		base.Tick();
		if (!infectionhasstarged)
		{
			selectedDisease = HediffDefOfLocal.MysteriousEvent;
			possibleAnimalList = (from Pawn pwn in base.Map.mapPawns.AllPawns
				where pwn.RaceProps.Animal && pwn.Faction != Faction.OfPlayer && pwn.Faction != Faction.OfMechanoids && pwn.Position.InBounds(base.Map)
				select pwn).ToList();
			possibleAnimalsCount = possibleAnimalList.Count();
			if (possibleAnimalsCount <= 0)
			{
				Destroy();
			}
			infectionTime = UnityEngine.Random.Range(75, 110);
			maxNumInfected = (int)Math.Round((float)possibleAnimalsCount / Rand.Range(1.01f, 1.85f));
			infectionhasstarged = true;
		}
		if (Find.TickManager.TicksGame % 250 != 0)
		{
			return;
		}
		if (possibleAnimalList.Count() > 0)
		{
			infectionTime--;
			Pawn pawn = possibleAnimalList.RandomElement();
			if (infectionTime > 0 && infectionCounter <= maxNumInfected)
			{
				BloodUtility.Infect(pawn, selectedDisease, Rand.Range(0.85f, 0.99f), null, randombodypart: false);
				infectionCounter++;
				possibleAnimalList.Remove(pawn);
			}
		}
		else
		{
			Destroy();
		}
		if (infectionTime == 0)
		{
			Destroy();
		}
	}
}


