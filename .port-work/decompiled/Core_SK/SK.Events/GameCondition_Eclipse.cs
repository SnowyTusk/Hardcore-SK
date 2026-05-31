using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class GameCondition_Eclipse : GameCondition
{
	private const int LerpTicks = 200;

	private bool UseLocalSkyColors;

	private SkyColorSet EclipseSkyColors = new SkyColorSet(new Color(0.482f, 0.603f, 0.682f), Color.white, new Color(0.6f, 0.6f, 0.6f), 1f);

	public override float SkyTargetLerpFactor(Map map)
	{
		return GameConditionUtility.LerpInOutValue(base.TicksPassed, base.TicksLeft, 200f);
	}

	public override SkyTarget? SkyTarget(Map map)
	{
		return new SkyTarget(0f, GetClearNightSkyColor(), 1f, 0f);
	}

	private SkyColorSet GetClearNightSkyColor()
	{
		if (!UseLocalSkyColors)
		{
			return WeatherDefOf.Clear.skyColorsNightMid;
		}
		return EclipseSkyColors;
	}
}


