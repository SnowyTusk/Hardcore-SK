using RimWorld;
using Verse;

namespace SK;

public class Building_AutomaticVent : Building_TempControl
{
	private Comp_AirFlow airFlowComp;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		airFlowComp = GetComp<Comp_AirFlow>();
	}

	public override void TickRare()
	{
		if (!compPowerTrader.PowerOn || !FlickUtility.WantsToBeOn(this))
		{
			airFlowComp.isAirFlowing = false;
			return;
		}
		IntVec3 intVec = base.Position + IntVec3.South.RotatedBy(base.Rotation);
		IntVec3 intVec2 = base.Position + IntVec3.North.RotatedBy(base.Rotation);
		if (intVec2.Impassable(base.Map) || intVec.Impassable(base.Map))
		{
			airFlowComp.isAirFlowing = false;
			return;
		}
		float temperature = intVec2.GetTemperature(base.Map);
		float temperature2 = intVec.GetTemperature(base.Map);
		if (temperature == airFlowComp.targetTemperature || temperature == temperature2 || (temperature < airFlowComp.targetTemperature && temperature > temperature2) || (temperature > airFlowComp.targetTemperature && temperature < temperature2))
		{
			airFlowComp.isAirFlowing = false;
			return;
		}
		GenTemperature.EqualizeTemperaturesThroughBuilding(this, 14f, twoWay: true);
		airFlowComp.isAirFlowing = true;
	}
}


