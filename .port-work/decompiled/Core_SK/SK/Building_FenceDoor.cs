using RimWorld;
using Verse;

namespace SK;

public class Building_FenceDoor : Building_Door
{
	public CompTempControl compTempControl;

	public CompPowerTrader compPowerTrader;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		compTempControl = GetComp<CompTempControl>();
		compPowerTrader = GetComp<CompPowerTrader>();
	}

	public override void TickRare()
	{
		GenTemperature.EqualizeTemperaturesThroughBuilding(this, 20f, twoWay: true);
	}
}


