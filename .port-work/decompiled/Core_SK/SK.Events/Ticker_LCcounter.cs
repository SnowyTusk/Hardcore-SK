using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class Ticker_LCcounter : Building
{
	public int wavecount;

	public int wavetotal;

	public int swarmtimer;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		wavecount = 0;
		wavetotal = Rand.Range(3, 5);
		swarmtimer = 25;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref wavecount, "wavecount", 0, forceSave: true);
		Scribe_Values.Look(ref wavetotal, "wavetotal", 0, forceSave: true);
		Scribe_Values.Look(ref swarmtimer, "swarmtimer", 0, forceSave: true);
	}

	protected override void Tick()
	{
		base.Tick();
		if (!base.Spawned || Find.TickManager.TicksGame % 600 != 0)
		{
			return;
		}
		if (base.Map == null)
		{
			Destroy();
			return;
		}
		swarmtimer--;
		int colonistCount = base.Map.mapPawns.ColonistCount;
		if (colonistCount <= 0)
		{
			Destroy();
			return;
		}
		int num = Rand.Range(2, 4) * colonistCount;
		if (wavecount >= wavetotal || swarmtimer <= 0)
		{
			Destroy();
			return;
		}
		PawnKindDef pawnKindDef = PawnKindDefOfLocal.Crashbug;
		IEnumerable<Pawn> enumerable = base.Map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p != null && p.kindDef == pawnKindDef && !p.Dead);
		if (enumerable.EnumerableNullOrEmpty() || enumerable.Count() >= num)
		{
			return;
		}
		RCellFinder.TryFindRandomPawnEntryCell(out var result, base.Map, 0f);
		if (!result.IsValid)
		{
			Destroy();
			return;
		}
		RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(result, base.Map, 10f, out var result2);
		if (!result2.IsValid)
		{
			Destroy();
			return;
		}
		if (result2.InBounds(base.Map))
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				IntVec3 loc = CellFinder.RandomClosewalkCellNear(result2, base.Map, 10);
				if (!loc.IsValid)
				{
					continue;
				}
				Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
				if (pawn != null)
				{
					GenSpawn.Spawn(pawn, loc, base.Map);
					if (pawn.needs != null && pawn.needs.food != null)
					{
						pawn.needs.food.CurLevel = 0.9f;
					}
					pawn.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(40000, 50000);
				}
			}
		}
		wavecount++;
	}
}


