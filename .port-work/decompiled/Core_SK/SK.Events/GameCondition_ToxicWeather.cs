using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_ToxicWeather : GameCondition
{
	private const float MaxSkyLerpFactor = 0.5f;

	private const float SkyGlow = 0.85f;

	private SkyColorSet ToxicFalloutColors = new SkyColorSet(new ColorInt(216, 255, 0).ToColor, new ColorInt(234, 200, 255).ToColor, new Color(0.6f, 0.8f, 0.5f), 0.85f);

	private List<SkyOverlay> overlays = new List<SkyOverlay>
	{
		new WeatherOverlay_Fallout()
	};

	private const float PlantKillChance = 0.0015f;

	private const float CorpseRotProgressAdd = 1500f;

	private List<WeatherDef> weatherDefs = new List<WeatherDef>
	{
		WeatherDefOfLocal.ToxicRain,
		WeatherDefOfLocal.ToxicFoggyRain,
		WeatherDefOfLocal.ToxicRainyThunderstorm,
		WeatherDefOfLocal.ToxicSnowGentle,
		WeatherDefOfLocal.ToxicFoggySnow,
		WeatherDefOfLocal.ToxicSnowHard
	};

	public override int TransitionTicks => 5000;

	public override void Init()
	{
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Critical);
	}

	public override void GameConditionTick()
	{
		List<Map> affectedMaps = base.AffectedMaps;
		for (int i = 0; i < overlays.Count; i++)
		{
			for (int j = 0; j < affectedMaps.Count; j++)
			{
				if (Find.TickManager.TicksGame % 250 == 0)
				{
					List<WeatherDef> list = new List<WeatherDef>();
					Map map = affectedMaps[j];
					if (!weatherDefs.Contains(map.weatherManager.curWeather))
					{
						float outdoorTemp = map.mapTemperature.OutdoorTemp;
						foreach (WeatherDef item in weatherDefs.InRandomOrder())
						{
							if (outdoorTemp >= item.temperatureRange.min && outdoorTemp <= item.temperatureRange.max)
							{
								list.Add(item);
							}
						}
						if (!list.NullOrEmpty())
						{
							map.weatherManager.TransitionTo(list.RandomElement());
						}
					}
				}
				overlays[i].TickOverlay(affectedMaps[j], 1f);
			}
		}
	}

	public override void End()
	{
		base.End();
		List<Map> affectedMaps = base.AffectedMaps;
		for (int i = 0; i < affectedMaps.Count; i++)
		{
			affectedMaps[i].weatherDecider.StartNextWeather();
		}
	}

	public override void DoCellSteadyEffects(IntVec3 c, Map map)
	{
		if (c.Roofed(map))
		{
			return;
		}
		List<Thing> thingList = c.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			Thing thing = thingList[i];
			if (thing is Plant)
			{
				if (thing.def.plant.dieFromToxicFallout && Rand.Value < 0.0015f)
				{
					thing.Kill();
				}
			}
			else if (thing.def.category == ThingCategory.Item)
			{
				CompRottable compRottable = thing.TryGetComp<CompRottable>();
				if (compRottable != null && (int)compRottable.Stage < 2)
				{
					compRottable.RotProgress += 1500f;
				}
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

	public override float SkyTargetLerpFactor(Map map)
	{
		return GameConditionUtility.LerpInOutValue(this, TransitionTicks, 0.5f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0.85f, ToxicFalloutColors, 1f, 1f);
	}

	public override float AnimalDensityFactor(Map map)
	{
		return 0f;
	}

	public override float PlantDensityFactor(Map map)
	{
		return 0f;
	}

	public override bool AllowEnjoyableOutsideNow(Map map)
	{
		return false;
	}

	public override List<SkyOverlay> SkyOverlays(Map map)
	{
		return overlays;
	}
}


