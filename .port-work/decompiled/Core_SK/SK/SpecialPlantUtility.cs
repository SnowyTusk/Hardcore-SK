using UnityEngine;

namespace SK;

public static class SpecialPlantUtility
{
	public static float GrowthRateFactorFor_Temperature(float temperature, float minGrowthTemp, float minOptimalTemp, float maxOptimalTemp, float maxGrowthTemp)
	{
		if (temperature < minGrowthTemp)
		{
			return 0f;
		}
		if (temperature < minOptimalTemp)
		{
			return Mathf.InverseLerp(minGrowthTemp, minOptimalTemp, temperature);
		}
		if (temperature <= maxOptimalTemp)
		{
			return 1f;
		}
		if (temperature < maxGrowthTemp)
		{
			return Mathf.InverseLerp(maxGrowthTemp, maxOptimalTemp, temperature);
		}
		return 0f;
	}
}


