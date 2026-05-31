using System.Collections.Generic;
using System.Linq;
using RimWorld;
using SK.Events;
using UnityEngine;
using Verse;

namespace SK;

public class GameCondition_HeatWave : GameCondition
{
	public int LerpTicks = 12000;

	public int stage = 1;

	public float offsetPower = 17f;

	public float maxTempOffset = 60f;

	public float currentTempOffset;

	public float _temperatureOffset;

	public int gameConditionTick = 250;

	public float fixedTempOffset;

	public override string Label => base.Label + "(" + stage + ")";

	public override string Description
	{
		get
		{
			if (Prefs.DevMode)
			{
				return base.Description + "\r\nTempOffset/FixedTempOffset: " + currentTempOffset + "/" + fixedTempOffset + " MaxTempOffset: " + maxTempOffset + " Offset: " + TemperatureOffset() + " Duration: " + base.TicksLeft;
			}
			return base.Description;
		}
	}

	public override void Init()
	{
		base.Init();
		if (GameConditionTemperatureUtility.ActiveExtremeHotConditions(this) != null && GameConditionTemperatureUtility.ActiveExtremeHotConditions(this).Count() > 0)
		{
			gameConditionManager.ActiveConditions.Remove(this);
		}
		IEnumerable<GameCondition_ExtremeCold> enumerable = GameConditionTemperatureUtility.ActiveExtremeColdConditions(this);
		if (enumerable != null && enumerable.Count() > 0)
		{
			enumerable.FirstOrDefault().stage--;
			gameConditionManager.ActiveConditions.Remove(this);
		}
		if (GameConditionTemperatureUtility.ActiveColdSnapConditions(this) != null && GameConditionTemperatureUtility.ActiveColdSnapConditions(this).Count() > 0)
		{
			GameCondition_ColdSnap gameCondition_ColdSnap = GameConditionTemperatureUtility.ActiveColdSnapConditions(this).FirstOrDefault();
			if (gameCondition_ColdSnap.stage == 1)
			{
				gameCondition_ColdSnap.Duration = 0;
			}
			else if (gameCondition_ColdSnap.stage > 1)
			{
				gameCondition_ColdSnap.stage--;
				gameCondition_ColdSnap.currentTempOffset -= gameCondition_ColdSnap.offsetPower;
			}
			gameConditionManager.ActiveConditions.Remove(this);
		}
		float num = 0f;
		if (GameConditionTemperatureUtility.ActiveHeatWaveConditions(this) == null || GameConditionTemperatureUtility.ActiveHeatWaveConditions(this).Count() <= 1)
		{
			currentTempOffset = offsetPower;
			return;
		}
		GameConditionTemperatureUtility.ActiveHeatWaveConditions(this).TryMaxBy((GameCondition_HeatWave condition) => condition.stage, out var value);
		if (value != null)
		{
			stage = value.stage;
			currentTempOffset = value.currentTempOffset;
			foreach (Map affectedMap in base.AffectedMaps)
			{
				num = TemperatureTargetOffset(affectedMap, currentTempOffset, offsetPower, maxTempOffset);
			}
		}
		if (num > 0f)
		{
			stage++;
			currentTempOffset += num;
			GameConditionTemperatureUtility.ActiveHeatWaveConditions(this).TryMinBy((GameCondition_HeatWave condition) => condition.stage, out var value2);
			if (value2 != null)
			{
				gameConditionManager.ActiveConditions.Remove(value2);
			}
			return;
		}
		if (GameConditionTemperatureUtility.ActiveExtremeHotConditions(this) != null && GameConditionTemperatureUtility.ActiveExtremeHotConditions(this).Count() > 0)
		{
			gameConditionManager.ActiveConditions.Remove(this);
		}
		int num2 = gameConditionManager.ActiveConditions.Count - 1;
		while (num2 >= 0 && !gameConditionManager.ActiveConditions.NullOrEmpty())
		{
			GameCondition gameCondition = gameConditionManager.ActiveConditions[num2];
			if (gameCondition != null && gameCondition.def == GameConditionDefOf.HeatWave)
			{
				gameConditionManager.ActiveConditions.Remove(gameCondition);
			}
			num2--;
		}
		IncidentDef incidentDef = DefDatabase<IncidentDef>.AllDefsListForReading.Where((IncidentDef i) => i.gameCondition == GameConditionDefOfLocal.ExtremeHot).FirstOrDefault();
		GameCondition cond = GameConditionMaker.MakeCondition(GameConditionDefOfLocal.ExtremeHot, Mathf.RoundToInt(incidentDef.durationDays.RandomInRange * 60000f));
		gameConditionManager.RegisterCondition(cond);
	}

	public override void GameConditionTick()
	{
		base.GameConditionTick();
		gameConditionTick++;
		if (gameConditionTick < 250)
		{
			return;
		}
		foreach (Map affectedMap in base.AffectedMaps)
		{
			float num = Mathf.Clamp(affectedMap.mapTemperature.OutdoorTemp - maxTempOffset, 0f, maxTempOffset);
			fixedTempOffset = Mathf.Clamp(currentTempOffset - num, 0f, currentTempOffset);
			_temperatureOffset = GameConditionUtility.LerpInOutValue(this, LerpTicks, fixedTempOffset);
			gameConditionTick = 0;
		}
	}

	public override float TemperatureOffset()
	{
		return _temperatureOffset;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref stage, "stage", 1);
		Scribe_Values.Look(ref currentTempOffset, "currentTempOffset", 0f);
		Scribe_Values.Look(ref _temperatureOffset, "_temperatureOffset", 0f);
	}

	public float TemperatureTargetOffset(Map map, float currentTempOffset, float offsetPower, float maxTempOffset)
	{
		float num = map.mapTemperature.SeasonalTemp + currentTempOffset;
		if (num + offsetPower < maxTempOffset)
		{
			return offsetPower;
		}
		return Mathf.Max(maxTempOffset - num, 0f);
	}

	public static string Stage(int stage)
	{
		if (stage > 4)
		{
			return "Extreme";
		}
		return stage switch
		{
			1 => "Minor", 
			2 => "Moderate", 
			3 => "Severe", 
			4 => "Extreme", 
			_ => "Minor", 
		};
	}
}


