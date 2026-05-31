using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK.Events;

internal static class SeismicActivityHelper
{
	private static readonly List<KeyValuePair<Func<float, bool>, RichterMagnitude>> richterSwitch = new List<KeyValuePair<Func<float, bool>, RichterMagnitude>>
	{
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 1f, RichterMagnitude.Undefined),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 2f, RichterMagnitude.Micro),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 4f, RichterMagnitude.Minor),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 5f, RichterMagnitude.Light),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 6f, RichterMagnitude.Moderate),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 7f, RichterMagnitude.Strong),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => x < 8f, RichterMagnitude.Major),
		new KeyValuePair<Func<float, bool>, RichterMagnitude>((float x) => true, RichterMagnitude.Great)
	};

	public static RichterMagnitude GetMagnitudeType(float magnitude)
	{
		return richterSwitch.First((KeyValuePair<Func<float, bool>, RichterMagnitude> sw) => sw.Key(magnitude)).Value;
	}

	public static float GetMagnitudeWithRand()
	{
		return (float)Rand.RangeInclusive(12, 90) * 0.1f;
	}
}


