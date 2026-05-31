using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_NuclearFallout : GameCondition
{
	private const float AnimalDensityImpact = 0f;

	private const float SkyGlow = 0.35f;

	private const float MaxSkyLerpFactor = 0.3f;

	private int LerpTicks = 50000;

	private float MaxTempOffset = -25f;

	private SkyColorSet NuclearWinterColors;

	public override WeatherDef ForcedWeather()
	{
		return WeatherDefOfLocal.NuclearWinter;
	}

	public GameCondition_NuclearFallout()
	{
		NuclearWinterColors = new SkyColorSet(new ColorInt(0, 0, 0).ToColor, Color.white, new Color(0.5f, 0.8f, 0.5f), 0.65f);
	}

	public override float SkyTargetLerpFactor(Map map)
	{
		return GameConditionUtility.LerpInOutValue(base.TicksPassed, base.TicksLeft, LerpTicks, 0.3f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0.7f, NuclearWinterColors, 1f, 1f);
	}

	public override float TemperatureOffset()
	{
		return GameConditionUtility.LerpInOutValue(base.TicksPassed, base.TicksLeft, LerpTicks, MaxTempOffset);
	}

	public override float AnimalDensityFactor(Map map)
	{
		return 1f - GameConditionUtility.LerpInOutValue(base.TicksPassed, base.TicksLeft, LerpTicks, 0f);
	}

	public override bool AllowEnjoyableOutsideNow(Map map)
	{
		return false;
	}
}


