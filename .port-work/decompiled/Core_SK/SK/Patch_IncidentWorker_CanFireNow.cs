using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(IncidentWorker))]
[HarmonyPatch("CanFireNow")]
public static class Patch_IncidentWorker_CanFireNow
{
	public static bool forced;

	public static bool Prefix(IncidentWorker __instance, ref bool __result, IncidentParms parms)
	{
		ExtendedIncident modExtension = __instance.def.GetModExtension<ExtendedIncident>();
		if (modExtension != null)
		{
			Map map = ((parms.target is Map map2) ? map2 : Find.CurrentMap);
			if (map == null)
			{
				return true;
			}
			FloatRange allowedTemperatureRange = modExtension.allowedTemperatureRange;
			if (!allowedTemperatureRange.Includes(map.mapTemperature.OutdoorTemp) && !forced)
			{
				__result = false;
				return false;
			}
			FloatRange allowedWindRange = modExtension.allowedWindRange;
			float f = Mathf.FloorToInt(Mathf.Min(3f * map.windManager.WindSpeed, 12f));
			if (!allowedWindRange.Includes(f) && !forced)
			{
				__result = false;
				return false;
			}
			FloatRange allowedRainRate = modExtension.allowedRainRate;
			float rainRate = map.weatherManager.RainRate;
			if (!allowedRainRate.Includes(rainRate) && !forced)
			{
				__result = false;
				return false;
			}
			FloatRange allowedBiomeRainfall = modExtension.allowedBiomeRainfall;
			float rainfall = map.TileInfo.rainfall;
			if (!allowedBiomeRainfall.Includes(rainfall) && !forced)
			{
				__result = false;
				return false;
			}
			FloatRange allowedAverageBiomeTemperature = modExtension.allowedAverageBiomeTemperature;
			float temperature = map.TileInfo.temperature;
			if (!allowedAverageBiomeTemperature.Includes(temperature) && !forced)
			{
				__result = false;
				return false;
			}
		}
		return true;
	}
}


