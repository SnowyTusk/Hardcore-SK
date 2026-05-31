using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_MeteoriteImpact : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 cell;
		return TryFindCell(out cell, map);
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindCell(out var cell, map))
		{
			return false;
		}
		List<Thing> list = ThingSetMakerDefOf.Meteorite.root.Generate();
		if (Rand.Value < 0.3f)
		{
			SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncomingFlame, list, cell, map);
		}
		else
		{
			SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncoming, list, cell, map);
		}
		LetterDef textLetterDef = ((!list[0].def.building.isResourceRock) ? LetterDefOf.NeutralEvent : LetterDefOf.PositiveEvent);
		string text = string.Format(def.letterText, list[0].def.label).CapitalizeFirst();
		Find.LetterStack.ReceiveLetter(def.letterLabel, text, textLetterDef, new TargetInfo(cell, map));
		return true;
	}

	private bool TryFindCell(out IntVec3 cell, Map map)
	{
		int mineablesCountRange = ThingSetMaker_Meteorite.MineablesCountRange.max;
		ThingDef fixedMeteoriteIncoming = ThingDefOfLocal.FixedMeteoriteIncoming;
		Map map2 = map;
		return CellFinderLoose.TryFindSkyfallerCell(fixedMeteoriteIncoming, map2, TerrainAffordanceDefOf.Walkable, out cell, 10, default(IntVec3), -1, true, false, false, false, true, false, (Predicate<IntVec3>)delegate(IntVec3 x)
		{
			int num = Mathf.CeilToInt(Mathf.Sqrt(mineablesCountRange)) + 2;
			CellRect cellRect = CellRect.CenteredOn(x, num, num);
			int num2 = 0;
			foreach (IntVec3 item in cellRect)
			{
				if (item.InBounds(map) && item.Standable(map))
				{
					num2++;
				}
			}
			return num >= mineablesCountRange;
		});
	}
}


