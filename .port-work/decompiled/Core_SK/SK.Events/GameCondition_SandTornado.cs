using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_SandTornado : GameCondition
{
	public int active_tick = Rand.RangeInclusive(-2500, -4000);

	private int nextTick;

	public WeatherDef selectedWeather;

	public Dictionary<WeatherDef, float> weatherDefs = new Dictionary<WeatherDef, float>
	{
		{
			WeatherDefOfLocal.DryThunderstorm,
			0.2f
		},
		{
			WeatherDefOfLocal.Clear,
			0.8f
		}
	};

	private SkyColorSet SkyColors = new SkyColorSet(new Color(0.7f, 0.4f, 0.25f), new Color(0.6f, 0.25f, 0.15f), new Color(0.7f, 0.4f, 0.25f), 1f);

	public override int TransitionTicks => 6000;

	private float active_factor => Mathf.Clamp((float)Mathf.Max(active_tick - 60000, 0) / 900000f, 0f, 1f);

	private List<SkyOverlay> overlays
	{
		get
		{
			List<SkyOverlay> list = new List<SkyOverlay>();
			if (active_tick > 0)
			{
				SkyOverlay skyOverlay = new WeatherOverlay_StrongWind();
				skyOverlay.SetOverlayColor(new Color(0.7f, 0.3f, 0.2f, 0.7f * active_factor));
				list.Add(skyOverlay);
			}
			return list;
		}
	}

	public override void Init()
	{
		base.Init();
		selectedWeather = weatherDefs.RandomElementByWeight((KeyValuePair<WeatherDef, float> w) => w.Value).Key;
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
	}

	public override void GameConditionTick()
	{
		active_tick++;
		List<Map> affectedMaps = base.AffectedMaps;
		foreach (Map item in affectedMaps)
		{
			if (Find.TickManager.TicksGame % 250 != 0)
			{
				continue;
			}
			if (selectedWeather == null)
			{
				selectedWeather = weatherDefs.RandomElementByWeight((KeyValuePair<WeatherDef, float> w) => w.Value).Key;
			}
			if (item.weatherManager.curWeather != selectedWeather)
			{
				item.weatherManager.TransitionTo(selectedWeather);
			}
		}
		if (active_tick >= 0 && Find.TickManager.TicksAbs >= nextTick)
		{
			nextTick = Find.TickManager.TicksAbs + (int)(500f + 30000f * (1f - active_factor));
			foreach (Map item2 in affectedMaps)
			{
				IntVec3 loc = SK_Utility.SpawnTornadoCell(item2);
				if (loc.IsValid)
				{
					Spawn(loc, item2);
				}
			}
		}
		if (active_tick < 0)
		{
			return;
		}
		for (int num = 0; num < overlays.Count; num++)
		{
			for (int num2 = 0; num2 < affectedMaps.Count; num2++)
			{
				overlays[num].TickOverlay(affectedMaps[num2], 1f);
			}
		}
	}

	public override void GameConditionDraw(Map map)
	{
		for (int i = 0; i < overlays.Count; i++)
		{
			overlays[i].DrawOverlay(map);
		}
	}

	public override List<SkyOverlay> SkyOverlays(Map map)
	{
		return overlays;
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(1f, SkyColors, 1f, 1f);
	}

	public override float SkyTargetLerpFactor(Map map)
	{
		return Mathf.Clamp(active_factor * 1.5f, 0f, 1f);
	}

	private bool Spawn(IntVec3 loc, Map map)
	{
		if (!TryFindCell(out var cell, map))
		{
			return false;
		}
		GenSpawn.Spawn(ThingDefOfLocal.SandTornado, cell, map);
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


