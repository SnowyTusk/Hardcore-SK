using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

internal class IncidentWorker_Thanksgiving : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Faction fac = Find.FactionManager.FirstFactionOfDef(FactionDefOfLocal.TribeCivil);
		Faction ofPlayer = Faction.OfPlayer;
		int freeColonistsSpawnedCount = map.mapPawns.FreeColonistsSpawnedCount;
		bool flag = !fac.HostileTo(ofPlayer) && map.resourceCounter.TotalHumanEdibleNutrition < 4f * (float)freeColonistsSpawnedCount;
		if (!RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0f))
		{
			return false;
		}
		if (flag)
		{
			List<Thing> list = new List<Thing>();
			int num = Rand.RangeInclusive(3, 6);
			for (int i = 0; i < num; i++)
			{
				Thing thing = ThingMaker.MakeThing(ThingDefOf.Pemmican);
				thing.stackCount = Mathf.Clamp(Rand.Range(50, 75), 1, thing.def.stackLimit);
				list.Add(thing);
			}
			IntVec3 cell = CellFinder.RandomClosewalkCellNear(result, map, 10);
			foreach (Thing item in list)
			{
				IntVec3 loc = CellFinder.RandomClosewalkCellNear(result, map, 10);
				GenSpawn.Spawn(item, loc, map);
			}
			Find.LetterStack.ReceiveLetter("ThanksgivingLabel".Translate(), "ThanksgivingDesc".Translate(), LetterDefOf.PositiveEvent, new TargetInfo(cell, map));
			return true;
		}
		return false;
	}
}


