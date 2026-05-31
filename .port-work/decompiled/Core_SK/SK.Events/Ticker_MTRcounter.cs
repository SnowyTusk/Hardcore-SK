using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_MTRcounter : Building
{
	private Pawn Mutator;

	private int hours = Rand.Range(10000, 15000);

	private Pawn abom;

	private int intervalcut = 500;

	private bool justspawned = true;

	private bool mutated;

	private bool doonce;

	private IntVec3 place;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		justspawned = true;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref Mutator, "Mutator");
		Scribe_References.Look(ref abom, "abom");
		Scribe_Values.Look(ref doonce, "doonce", defaultValue: false);
		Scribe_Values.Look(ref justspawned, "justspawned", defaultValue: false);
		Scribe_Values.Look(ref mutated, "mutated", defaultValue: false);
		Scribe_Values.Look(ref intervalcut, "intervalcut", 0);
		Scribe_Values.Look(ref hours, "hours", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		hours--;
		if (hours > 0)
		{
			if (justspawned)
			{
				List<Pawn> source = (from Pawn pwn in base.Map.mapPawns.AllPawns
					where (pwn.RaceProps.Humanlike && !pwn.HostileTo(Faction.OfPlayer) && !pwn.IsColonist) || pwn.IsPrisonerOfColony || pwn.IsSlaveOfColony
					select pwn).ToList();
				source.Count();
				Mutator = source.RandomElement();
				if (Mutator.InBed() && !doonce)
				{
					Find.LetterStack.ReceiveLetter("LabelMT".Translate(), "DescMT".Translate(), LetterDefOf.NegativeEvent, Mutator);
					doonce = true;
				}
				HealthUtility.DamageUntilDowned(Mutator);
				justspawned = false;
			}
			intervalcut--;
		}
		if (hours != 0)
		{
			return;
		}
		if (Mutator != null)
		{
			if (!mutated)
			{
				if (!Mutator.Dead)
				{
					place = Mutator.Position;
					FilthMaker.TryMakeFilth(CellFinder.RandomClosewalkCellNear(place, base.Map, 4), filthDef: ThingDefOf.Filth_Blood, map: base.Map, count: 4);
					Faction faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def == FactionDefOfLocal.Abomination).RandomElement();
					abom = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Abomination, faction);
					abom.Faction.def = FactionDefOfLocal.Abomination;
					GenSpawn.Spawn(abom, place, base.Map);
					Find.LetterStack.ReceiveLetter("TheThingLabel".Translate(), Mutator.LabelShort + "TheThingDesc".Translate(), LetterDefOf.NegativeEvent, abom);
					if (!Mutator.Destroyed)
					{
						Mutator.Destroy();
					}
					if (!base.Destroyed)
					{
						Destroy();
					}
					mutated = true;
				}
				else
				{
					mutated = true;
				}
				if (!Mutator.Destroyed)
				{
					Mutator.Destroy();
				}
				if (!base.Destroyed)
				{
					Destroy();
				}
			}
			mutated = true;
			if (!Mutator.Destroyed)
			{
				Mutator.Destroy();
			}
			if (!base.Destroyed)
			{
				Destroy();
			}
		}
		else if (Mutator == null)
		{
			mutated = true;
			if (!base.Destroyed)
			{
				Destroy();
			}
		}
		if (!base.Destroyed)
		{
			Destroy();
		}
	}
}


