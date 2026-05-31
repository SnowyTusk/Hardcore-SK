using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class Ticker_NFcounter : Building
{
	private int Burnticks = 2400;

	private int radbombingtime = 5000;

	private int aftermathtime = 900;

	private int nuclearwintertime = 1800;

	private int numRazorEventCount;

	private float source = 160f;

	private int spawnint = 30;

	private bool aftermathtimedone;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		numRazorEventCount = 1;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref Burnticks, "Burnticks", 0);
		Scribe_Values.Look(ref radbombingtime, "radbombingtime", 0);
		Scribe_Values.Look(ref aftermathtime, "aftermathtime", 0);
		Scribe_Values.Look(ref nuclearwintertime, "nuclearwintertime", 0);
		Scribe_Values.Look(ref numRazorEventCount, "numRazorEventCount", 0);
		Scribe_Values.Look(ref source, "source", 0f);
	}

	protected override void Tick()
	{
		base.Tick();
		if (Burnticks > 0)
		{
			Burnticks--;
		}
		if (Burnticks == 600)
		{
			SoundDefOfLocal.NukeLaunch.PlayOneShotOnCamera();
			Find.TickManager.slower.SignalForceNormalSpeed();
		}
		IntVec3 dropCenter = CellFinderLoose.RandomCellWith((IntVec3 c) => c.CloseToEdge(base.Map, 100) && c.InNoBuildEdgeArea(base.Map) && c.Standable(base.Map) && !base.Map.roofGrid.Roofed(c) && !base.Map.fogGrid.IsFogged(c), base.Map);
		if (Burnticks == 480)
		{
			SoundDefOfLocal.NukeSiren.PlayOneShotOnCamera();
		}
		if (Burnticks <= 0 && numRazorEventCount > 0)
		{
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			numRazorEventCount--;
			int num = 1;
			ThingDef nuclearStrikeIncoming = ThingDefOfLocal.NuclearStrikeIncoming;
			List<Thing> list = new List<Thing>();
			while (list.Count < num)
			{
				Thing item = ThingMaker.MakeThing(nuclearStrikeIncoming);
				list.Add(item);
			}
			NuclearStrikeUtility.DropThingsNear(dropCenter, base.Map, list, 1);
		}
		if (numRazorEventCount > 0)
		{
			return;
		}
		aftermathtime--;
		if (!aftermathtimedone && aftermathtime <= 0)
		{
			foreach (Pawn item2 in base.Map.mapPawns.AllPawns.Where((Pawn s) => s.RaceProps.Humanlike && s.RaceProps.Animal).ToList().InRandomOrder())
			{
				if (!item2.Dead || !item2.Downed)
				{
					int num2 = Random.Range(220, 350);
					item2.TakeDamage(new DamageInfo(DamageDefOf.Stun, (float)num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				}
			}
			List<Pawn> list2 = base.Map.mapPawns.AllPawns.Where((Pawn p) => p.IsColonist).ToList();
			int num3 = Rand.Range(1, Mathf.Min(list2.Count - 1, 1));
			for (int num4 = 0; num4 < num3; num4++)
			{
				HealthUtility.DamageUntilDowned(list2.RandomElement());
			}
			List<Pawn> list3 = base.Map.mapPawns.AllPawns.Where((Pawn a) => a.RaceProps.Animal).ToList();
			int num5 = list3.Count() / Rand.Range(3, 5);
			for (int num6 = 0; num6 < num5; num6++)
			{
				HealthUtility.DamageUntilDowned(list3.RandomElement());
			}
			aftermathtimedone = true;
		}
		nuclearwintertime--;
		if (nuclearwintertime <= 0)
		{
			base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.NuclearWinter);
		}
		if (radbombingtime > 0)
		{
			radbombingtime--;
			if (source > 1f)
			{
				spawnint--;
				if (spawnint <= 0)
				{
					Thing newThing = ThingMaker.MakeThing(ThingDefOfLocal.NFRAD);
					IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq), base.Map);
					source -= 1f;
					GenSpawn.Spawn(newThing, loc, base.Map);
					spawnint = 30;
				}
			}
		}
		if (radbombingtime != 0)
		{
			return;
		}
		foreach (Pawn item3 in base.Map.mapPawns.FreeColonists.Where((Pawn col) => col.IsColonist).ToList().InRandomOrder())
		{
			item3.needs.mood.thoughts.memories.TryGainMemory(ThoughtDefOfLocal.NuclearFalloutThought);
		}
		Destroy();
	}
}


