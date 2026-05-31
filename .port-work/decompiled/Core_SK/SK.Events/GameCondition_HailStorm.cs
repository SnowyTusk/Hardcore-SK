using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK.Events;

internal class GameCondition_HailStorm : GameCondition
{
	private List<SkyOverlay> overlays;

	public WeatherDef selectedWeather;

	public List<WeatherDef> weatherDefs = new List<WeatherDef>
	{
		WeatherDefOfLocal.Hurricane,
		WeatherDefOfLocal.Rainstorm,
		WeatherDefOfLocal.RainyThunderstorm
	};

	public GameCondition_HailStorm()
	{
		overlays = new List<SkyOverlay>
		{
			new WeatherOverlay_Rain()
		};
	}

	public override void Init()
	{
		selectedWeather = weatherDefs.RandomElement();
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Critical);
	}

	public override void GameConditionTick()
	{
		foreach (Map affectedMap in base.AffectedMaps)
		{
			if (Find.TickManager.TicksGame % 250 == 0)
			{
				if (selectedWeather == null)
				{
					selectedWeather = weatherDefs.RandomElement();
				}
				if (affectedMap.weatherManager.curWeather != selectedWeather)
				{
					affectedMap.weatherManager.TransitionTo(selectedWeather);
				}
			}
			if (Find.TickManager.TicksGame % 3451 == 0)
			{
				DoPawnsBluntamage(affectedMap);
			}
			for (int i = 0; i < overlays.Count; i++)
			{
				overlays[i].TickOverlay(affectedMap, 1f);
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

	private void DoPawnsBluntamage(Map map)
	{
		IReadOnlyList<Pawn> allPawnsSpawned = map.mapPawns.AllPawnsSpawned;
		for (int i = 0; i < allPawnsSpawned.Count; i++)
		{
			Pawn pawn = allPawnsSpawned[i];
			if (!pawn.Position.Roofed(map) && pawn.def.race.IsFlesh)
			{
				DamageInfo dinfo = new DamageInfo(DamageDefOf.Blunt, 2f, 1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
				pawn.TakeDamage(dinfo);
			}
		}
	}
}


