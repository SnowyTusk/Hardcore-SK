using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_IceVortex : GameCondition
{
	public int maxCount = 5;

	public int active_tick = Rand.RangeInclusive(-2000, -3000);

	private int nextTick;

	public WeatherDef selectedWeather;

	public List<WeatherDef> weatherDefs = new List<WeatherDef>
	{
		WeatherDefOfLocal.SnowHard,
		WeatherDefOfLocal.Blizzard
	};

	public override int TransitionTicks => 5000;

	private float active_factor => Mathf.Clamp((float)Mathf.Max(active_tick - 60000, 0) / 900000f, 0f, 1f);

	public override void Init()
	{
		base.Init();
		selectedWeather = weatherDefs.RandomElement();
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Critical);
	}

	public override void End()
	{
		base.End();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextTick, "nextTick", 0);
		Scribe_Values.Look(ref maxCount, "maxCount", 5);
	}

	public override void GameConditionTick()
	{
		active_tick++;
		List<Map> affectedMaps = base.AffectedMaps;
		foreach (Map item in affectedMaps)
		{
			if (Find.TickManager.TicksGame % 250 == 0)
			{
				if (selectedWeather == null)
				{
					selectedWeather = weatherDefs.RandomElement();
				}
				if (item.weatherManager.curWeather != selectedWeather)
				{
					item.weatherManager.TransitionTo(selectedWeather);
				}
			}
		}
		if (active_tick < 0 || Find.TickManager.TicksAbs < nextTick)
		{
			return;
		}
		nextTick = Find.TickManager.TicksAbs + (int)(500f + 15000f * (1f - active_factor));
		foreach (Map item2 in affectedMaps)
		{
			IntVec3 loc = SK_Utility.SpawnTornadoCell(item2);
			if (loc.IsValid && item2.listerThings.AllThings.Where((Thing vortex) => vortex is IceVortex).Count() <= maxCount)
			{
				Spawn(loc, item2);
			}
			if (item2.mapTemperature.OutdoorTemp > 0f && item2.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.IceVortex))
			{
				End();
			}
		}
	}

	private bool Spawn(IntVec3 loc, Map map)
	{
		if (!TryFindCell(out var cell, map))
		{
			return false;
		}
		GenSpawn.Spawn(ThingDefOfLocal.IceVortex, cell, map);
		return true;
	}

	private bool TryFindCell(out IntVec3 cell, Map map)
	{
		int maxMineables = ThingSetMaker_Meteorite.MineablesCountRange.max;
		return CellFinderLoose.TryFindSkyfallerCell(ThingDefOf.MeteoriteIncoming, map, TerrainAffordanceDefOf.Walkable, out cell, 10, default(IntVec3), -1, false, false, false, false, true, true, (Predicate<IntVec3>)delegate(IntVec3 x)
		{
			int num = Mathf.CeilToInt(Mathf.Sqrt(maxMineables)) + 2;
			CellRect cellRect = CellRect.CenteredOn(x, num, num);
			int num2 = 0;
			foreach (IntVec3 item in cellRect)
			{
				if (item.InBounds(map) && item.Standable(map))
				{
					num2++;
				}
			}
			return num2 >= maxMineables;
		});
	}
}


