using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_ExtremeCold : GameCondition
{
	public bool hailstormActivated;

	public float tempTargetOffset;

	public float maxTempOffset = -110f;

	public int stage;

	public float stageOffset = -25f;

	public float ActiveOffset => GameConditionUtility.LerpInOutValue(this, TransitionTicks);

	public override int TransitionTicks => 25000;

	public override string Label
	{
		get
		{
			if (stage >= 0)
			{
				return base.Label;
			}
			return base.Label + "(" + stage + ")";
		}
	}

	public override string Description
	{
		get
		{
			if (Prefs.DevMode)
			{
				return base.Description + "\r\ntempTargetOffset: " + tempTargetOffset + " MaxTempOffset: " + maxTempOffset + " Duration: " + base.TicksLeft;
			}
			return base.Description;
		}
	}

	private List<SkyOverlay> overlays
	{
		get
		{
			List<SkyOverlay> list = new List<SkyOverlay>();
			if (ActiveOffset > 0.3f)
			{
				SkyOverlay skyOverlay = new WeatherOverlay_StrongWind();
				skyOverlay.SetOverlayColor(new Color(0.6f, 0.6f, 0.9f, 0.25f));
				list.Add(skyOverlay);
			}
			return list;
		}
	}

	public override void Init()
	{
		base.Init();
		if (GameConditionTemperatureUtility.ActiveExtremeHotConditions(this) != null && GameConditionTemperatureUtility.ActiveExtremeHotConditions(this).Count() > 0)
		{
			GameConditionTemperatureUtility.ActiveExtremeHotConditions(this).FirstOrDefault().Duration = 0;
			gameConditionManager.ActiveConditions.Remove(this);
			return;
		}
		if (GameConditionTemperatureUtility.ActiveHeatWaveConditions(this) != null && GameConditionTemperatureUtility.ActiveHeatWaveConditions(this).Count() > 0)
		{
			GameCondition_HeatWave gameCondition_HeatWave = GameConditionTemperatureUtility.ActiveHeatWaveConditions(this).FirstOrDefault();
			if (gameCondition_HeatWave.stage <= 2)
			{
				gameCondition_HeatWave.Duration = 0;
			}
			else if (gameCondition_HeatWave.stage == 3)
			{
				gameCondition_HeatWave.Duration = 0;
				gameConditionManager.ActiveConditions.Remove(this);
			}
			else if (gameCondition_HeatWave.stage > 3)
			{
				gameCondition_HeatWave.stage = Mathf.Max(1, gameCondition_HeatWave.stage - 3);
				gameCondition_HeatWave.currentTempOffset -= gameCondition_HeatWave.offsetPower;
				gameConditionManager.ActiveConditions.Remove(this);
			}
		}
		foreach (Map affectedMap in base.AffectedMaps)
		{
			tempTargetOffset = TemperatureTargetOffset(affectedMap, -120f, maxTempOffset);
		}
		List<GameCondition> activeConditions = gameConditionManager.ActiveConditions;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			GameCondition gameCondition = activeConditions[i];
			if (gameCondition.def == GameConditionDefOf.ColdSnap)
			{
				gameCondition.Duration = 0;
				break;
			}
		}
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
		Scribe_Values.Look(ref stage, "stage", 0);
		Scribe_Values.Look(ref hailstormActivated, "hailstormActivated", defaultValue: true);
		Scribe_Values.Look(ref tempTargetOffset, "tempTarget", -40f);
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
		if (stage <= -3)
		{
			base.Duration = 0;
		}
		List<Map> affectedMaps = base.AffectedMaps;
		if (ActiveOffset > 0f)
		{
			for (int i = 0; i < overlays.Count; i++)
			{
				for (int j = 0; j < affectedMaps.Count; j++)
				{
					overlays[i].TickOverlay(affectedMaps[j], 1f);
				}
			}
		}
		if (Find.TickManager.TicksGame % 250 != 0)
		{
			return;
		}
		if ((double)ActiveOffset >= 0.3 && !hailstormActivated)
		{
			GameConditionDef hailStorm = GameConditionDefOfLocal.HailStorm;
			if (GameConditionTemperatureUtility.CheckGameCondition(this, hailStorm))
			{
				foreach (Map item in affectedMaps)
				{
					IncidentDef incidentDef = DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef inc) => inc.gameCondition == GameConditionDefOfLocal.HailStorm).FirstOrDefault();
					GameCondition cond = GameConditionMaker.MakeCondition(hailStorm, Mathf.RoundToInt(incidentDef.durationDays.RandomInRange * 60000f));
					item.gameConditionManager.RegisterCondition(cond);
				}
			}
			hailstormActivated = true;
		}
		if (!((double)ActiveOffset >= 0.05))
		{
			return;
		}
		IncidentDef incidentDef2 = DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef inc) => inc == IncidentDefOfLocal.IceVortex).FirstOrDefault();
		if (!GameConditionTemperatureUtility.CheckGameCondition(this, incidentDef2.gameCondition))
		{
			return;
		}
		foreach (Map item2 in affectedMaps)
		{
			if (item2.mapTemperature.OutdoorTemp <= -7f)
			{
				GameCondition cond2 = GameConditionMaker.MakeCondition(incidentDef2.gameCondition, Mathf.RoundToInt(incidentDef2.durationDays.RandomInRange * 60000f));
				item2.gameConditionManager.RegisterCondition(cond2);
			}
		}
	}

	public override float TemperatureOffset()
	{
		return GameConditionUtility.LerpInOutValue(this, TransitionTicks, tempTargetOffset);
	}

	public float TemperatureTargetOffset(Map map, float offsetPower, float maxTempOffset)
	{
		float num = offsetPower + Mathf.Abs((float)stage * stageOffset);
		float seasonalTemp = map.mapTemperature.SeasonalTemp;
		if (seasonalTemp + num > maxTempOffset)
		{
			return num;
		}
		return Mathf.Min(maxTempOffset - seasonalTemp, 0f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		SkyColorSet colorSet = new SkyColorSet(new Color(0.2f, 0.2f, 0.85f), new Color(0.1f, 0.1f, 0.95f), new Color(0.15f, 0.15f, 0.9f), 1f);
		return new SkyTarget(0.75f, colorSet, 1f, 1f);
	}

	public override float SkyTargetLerpFactor(Map map)
	{
		return ActiveOffset;
	}

	public override float AnimalDensityFactor(Map map)
	{
		return Mathf.Clamp01(1f - Mathf.Abs(map.mapTemperature.OutdoorTemp) / 75f);
	}

	public override float PlantDensityFactor(Map m)
	{
		return 0.4f;
	}

	public override bool AllowEnjoyableOutsideNow(Map m)
	{
		return false;
	}

	public override void DoCellSteadyEffects(IntVec3 cell, Map map)
	{
		float temperature = cell.GetTemperature(map);
		if (cell.GetRoof(map) != null || !(temperature < -130f))
		{
			return;
		}
		List<Thing> thingList = cell.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			Thing thing = thingList[i];
			switch (thing.def.category)
			{
			case ThingCategory.Item:
				thing.TakeDamage(new DamageInfo(DamageDefOf.Rotting, ActiveOffset * 2.5f, 0f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
				break;
			case ThingCategory.Pawn:
				if (thing is Pawn pawn && Rand.Value < Mathf.Clamp01((0f - (temperature - pawn.SafeTemperatureRange().min)) / 100f))
				{
					float num = 0f;
					if (pawn.def.race.FleshType == FleshTypeDefOf.Normal || pawn.def.race.FleshType == FleshTypeDefOf.Insectoid)
					{
						num = 15f;
					}
					else if (pawn.def.race.FleshType == FleshTypeDefOf.Mechanoid)
					{
						num = 1f;
					}
					if (Rand.Value < 0.25f)
					{
						thing.TakeDamage(new DamageInfo(DamageDefOf.Frostbite, num, 0f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
					}
				}
				break;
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
}


