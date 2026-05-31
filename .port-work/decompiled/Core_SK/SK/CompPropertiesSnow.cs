using System;
using Verse;

namespace SK;

public class CompPropertiesSnow : CompProperties
{
	public float heatSuckMinTemperature = -10f;

	public float ColdPerSecond = 50f;

	public float snowRadius = 5f;

	public float snowDepth = 1f;

	public CompPropertiesSnow()
	{
	}

	public CompPropertiesSnow(Type compClass)
		: base(compClass)
	{
	}
}


