using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

internal class GameCondition_PsychicRain : GameCondition
{
	private SkyColorSet PsychicRainColors;

	private List<SkyOverlay> overlays;

	public GameCondition_PsychicRain()
	{
		Color toColor = new ColorInt(147, 112, 219).ToColor;
		PsychicRainColors = new SkyColorSet(toColor, new ColorInt(234, 200, 255).ToColor, new Color(0.6f, 0.4f, 0.9f), 0.85f);
		overlays = new List<SkyOverlay>
		{
			new WeatherOverlay_Rain()
		};
	}

	public override void Init()
	{
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Critical);
	}

	public override void GameConditionTick()
	{
		List<Map> affectedMaps = base.AffectedMaps;
		foreach (Map item in affectedMaps)
		{
			if (Find.TickManager.TicksGame % 250 == 0 && item.weatherManager.curWeather != WeatherDefOfLocal.Rain)
			{
				item.weatherManager.TransitionTo(WeatherDefOfLocal.Rain);
			}
			if (Find.TickManager.TicksGame % 575 == 0)
			{
				for (int i = 0; i < affectedMaps.Count; i++)
				{
					DoPawnsAgeFaster(affectedMaps[i]);
				}
			}
			for (int j = 0; j < overlays.Count; j++)
			{
				for (int k = 0; k < affectedMaps.Count; k++)
				{
					overlays[j].TickOverlay(affectedMaps[k], 1f);
				}
			}
		}
	}

	private void DoPawnsAgeFaster(Map map)
	{
		IReadOnlyList<Pawn> allPawnsSpawned = map.mapPawns.AllPawnsSpawned;
		for (int i = 0; i < allPawnsSpawned.Count; i++)
		{
			Pawn pawn = allPawnsSpawned[i];
			if (!pawn.Position.Roofed(map) && pawn.def.race.IsFlesh)
			{
				pawn.ageTracker.AgeTickMothballed(34510);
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
		return GameConditionUtility.LerpInOutValue(this, 5000f, 0.5f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0.85f, PsychicRainColors, 1f, 1f);
	}

	public override List<SkyOverlay> SkyOverlays(Map map)
	{
		return overlays;
	}
}


