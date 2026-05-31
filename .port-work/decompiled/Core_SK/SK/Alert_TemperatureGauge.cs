using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Alert_TemperatureGauge : Alert
{
	private int AlertState;

	private float TargetTemp;

	public Alert_TemperatureGauge()
	{
		defaultLabel = "TempGaugeAlert".Translate();
		defaultExplanation = "TempGaugeAlertDesc".Translate();
		defaultPriority = AlertPriority.Critical;
	}

	public override string GetLabel()
	{
		return AlertState switch
		{
			1 => "TempGaugeAlertHot".Translate(), 
			2 => "TempGaugeAlertCold".Translate(), 
			_ => "TempGaugeAlert".Translate(), 
		};
	}

	public override TaggedString GetExplanation()
	{
		return AlertState switch
		{
			1 => "TempGaugeAlertHotDesc".Translate(TargetTemp.ToStringTemperature("F0")), 
			2 => "TempGaugeAlertColdDesc".Translate(TargetTemp.ToStringTemperature("F0")), 
			_ => "TempGaugeAlertDesc".Translate(), 
		};
	}

	public override AlertReport GetReport()
	{
		List<Map> maps = Find.Maps;
		List<Building> list = new List<Building>();
		foreach (Map item in maps)
		{
			if (item.IsPlayerHome)
			{
				list.AddRange(item.listerBuildings.allBuildingsColonist);
			}
		}
		foreach (Building item2 in list)
		{
			if (item2 is Building_TemperatureGauge { TempOutOfRange: not false } building_TemperatureGauge)
			{
				AlertState = building_TemperatureGauge.AlertState;
				TargetTemp = building_TemperatureGauge.compTempControl.targetTemperature;
				return building_TemperatureGauge;
			}
		}
		return false;
	}
}


