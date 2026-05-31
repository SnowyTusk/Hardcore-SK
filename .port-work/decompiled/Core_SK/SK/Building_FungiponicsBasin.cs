using RimWorld;
using Verse;

namespace SK;

public class Building_FungiponicsBasin : Building_PlantGrower
{
	public override string GetInspectString()
	{
		float temperatureForCell = GenTemperature.GetTemperatureForCell(base.Position, base.Map);
		ThingDef_ClusterPlant thingDef_ClusterPlant = null;
		bool flag = false;
		if (GetPlantDefToGrow() is ThingDef_ClusterPlant)
		{
			thingDef_ClusterPlant = GetPlantDefToGrow() as ThingDef_ClusterPlant;
		}
		else if (GetPlantDefToGrow().IsPlant)
		{
			flag = true;
		}
		if (!flag && temperatureForCell < (float)thingDef_ClusterPlant.minGrowTemperature)
		{
			return "CaveworldFlora.CannotGrowTooCold".Translate();
		}
		if (!flag && temperatureForCell > (float)thingDef_ClusterPlant.maxGrowTemperature)
		{
			return "CaveworldFlora.CannotGrowTooHot".Translate();
		}
		if (flag)
		{
			if (!flag)
			{
				return "CaveworldFlora.Growing".Translate();
			}
			GetPlantDefToGrow().CanNowPlantAt(base.Position, base.Map);
		}
		return "CaveworldFlora.Growing".Translate();
	}
}


