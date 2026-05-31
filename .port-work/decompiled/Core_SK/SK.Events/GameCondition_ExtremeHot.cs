using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_ExtremeHot : GameCondition
{
	public bool sandstormActivated;

	public bool droughtActivated;

	public bool wildfireInit;

	public bool wildfireActivated;

	public float tempTargetOffset;

	public float maxTempOffset = 65f;

	public int stage;

	public float stageOffset = 17f;

	public override int TransitionTicks => 25000;

	public float ActiveOffset => GameConditionUtility.LerpInOutValue(this, TransitionTicks);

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

	public override void Init()
	{
		base.Init();
		if (GameConditionTemperatureUtility.ActiveExtremeColdConditions(this) != null && GameConditionTemperatureUtility.ActiveExtremeColdConditions(this).Count() > 0)
		{
			GameConditionTemperatureUtility.ActiveExtremeColdConditions(this).FirstOrDefault().Duration = 0;
			gameConditionManager.ActiveConditions.Remove(this);
			return;
		}
		if (GameConditionTemperatureUtility.ActiveColdSnapConditions(this) != null && GameConditionTemperatureUtility.ActiveColdSnapConditions(this).Count() > 0)
		{
			GameCondition_ColdSnap gameCondition_ColdSnap = GameConditionTemperatureUtility.ActiveColdSnapConditions(this).FirstOrDefault();
			if (gameCondition_ColdSnap.stage <= 2)
			{
				gameCondition_ColdSnap.Duration = 0;
			}
			else if (gameCondition_ColdSnap.stage == 3)
			{
				gameCondition_ColdSnap.Duration = 0;
				gameConditionManager.ActiveConditions.Remove(this);
			}
			else if (gameCondition_ColdSnap.stage > 3)
			{
				gameCondition_ColdSnap.stage = Mathf.Max(1, gameCondition_ColdSnap.stage - 3);
				gameCondition_ColdSnap.currentTempOffset -= gameCondition_ColdSnap.offsetPower;
				gameConditionManager.ActiveConditions.Remove(this);
			}
		}
		foreach (Map affectedMap in base.AffectedMaps)
		{
			tempTargetOffset = TemperatureTargetOffset(affectedMap, 75f, maxTempOffset);
		}
		if ((double)Rand.Value > 0.75)
		{
			wildfireInit = true;
		}
		List<GameCondition> activeConditions = gameConditionManager.ActiveConditions;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			GameCondition gameCondition = activeConditions[i];
			if (gameCondition.def == GameConditionDefOf.HeatWave)
			{
				gameCondition.Duration = 0;
			}
		}
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.ForbiddingDoors, OpportunityType.Critical);
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.AllowedAreas, OpportunityType.Critical);
	}

	public override void End()
	{
		base.End();
		List<GameCondition> activeConditions = gameConditionManager.ActiveConditions;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			GameCondition gameCondition = activeConditions[i];
			if (gameCondition.def == GameConditionDefOfLocal.SandTornado || gameCondition.def == GameConditionDefOfLocal.Wildfire || gameCondition.def == GameConditionDefOfLocal.Drought)
			{
				gameCondition.Duration = 0;
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref stage, "stage", 0);
		Scribe_Values.Look(ref sandstormActivated, "sandstormActivated", defaultValue: true);
		Scribe_Values.Look(ref droughtActivated, "droughtActivated", defaultValue: true);
		Scribe_Values.Look(ref wildfireInit, "wildfireInit", defaultValue: false);
		Scribe_Values.Look(ref wildfireActivated, "wildfireActivated", defaultValue: true);
		Scribe_Values.Look(ref tempTargetOffset, "tempTarget", 30f);
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
		if (stage <= -3)
		{
			base.Duration = 0;
		}
		if ((double)ActiveOffset >= 0.15 && !droughtActivated)
		{
			GameConditionDef drought = GameConditionDefOfLocal.Drought;
			if (GameConditionTemperatureUtility.CheckGameCondition(this, drought))
			{
				foreach (Map affectedMap in base.AffectedMaps)
				{
					int num = 300000;
					GameCondition cond = GameConditionMaker.MakeCondition(drought, num);
					affectedMap.gameConditionManager.RegisterCondition(cond);
				}
			}
			droughtActivated = true;
		}
		if ((double)ActiveOffset >= 0.4 && wildfireInit)
		{
			GameConditionDef wildfire = GameConditionDefOfLocal.Wildfire;
			if (GameConditionTemperatureUtility.CheckGameCondition(this, wildfire))
			{
				foreach (Map affectedMap2 in base.AffectedMaps)
				{
					int num2 = Rand.RangeInclusive(1, 3) * 60000;
					GameCondition cond2 = GameConditionMaker.MakeCondition(wildfire, num2);
					affectedMap2.gameConditionManager.RegisterCondition(cond2);
				}
			}
			wildfireActivated = true;
		}
		if (!(ActiveOffset >= 1f) || sandstormActivated)
		{
			return;
		}
		GameConditionDef sandTornado = GameConditionDefOfLocal.SandTornado;
		if (GameConditionTemperatureUtility.CheckGameCondition(this, sandTornado))
		{
			IncidentDef incidentDef = DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef inc) => inc == IncidentDefOfLocal.SandTornado).FirstOrDefault();
			if (incidentDef != null)
			{
				foreach (Map affectedMap3 in base.AffectedMaps)
				{
					int num3 = (int)Mathf.Max(20000f, incidentDef.durationDays.RandomInRange * 60000f - (float)TransitionTicks);
					GameCondition cond3 = GameConditionMaker.MakeCondition(sandTornado, num3);
					affectedMap3.gameConditionManager.RegisterCondition(cond3);
				}
			}
		}
		sandstormActivated = true;
	}

	public override float TemperatureOffset()
	{
		return GameConditionUtility.LerpInOutValue(this, TransitionTicks, tempTargetOffset);
	}

	public float TemperatureTargetOffset(Map map, float offsetPower, float maxTempOffset)
	{
		float num = offsetPower - Mathf.Abs((float)stage * stageOffset);
		float seasonalTemp = map.mapTemperature.SeasonalTemp;
		if (seasonalTemp + num < maxTempOffset)
		{
			return num;
		}
		return Mathf.Max(maxTempOffset - seasonalTemp, 0f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		SkyColorSet colorSet = new SkyColorSet(new Color(0.8f, 0.25f, 0.25f), new Color(0.95f, 0.15f, 0.15f), new Color(0.85f, 0.25f, 0.25f), 1f);
		return new SkyTarget(1f, colorSet, 1f, 1f);
	}

	public override float SkyTargetLerpFactor(Map map)
	{
		return ActiveOffset;
	}

	public override float AnimalDensityFactor(Map map)
	{
		return Mathf.Clamp01(1f - Mathf.Abs(map.mapTemperature.OutdoorTemp) / 65f);
	}

	public override float PlantDensityFactor(Map m)
	{
		return 0.8f;
	}

	public override bool AllowEnjoyableOutsideNow(Map m)
	{
		return false;
	}
}


