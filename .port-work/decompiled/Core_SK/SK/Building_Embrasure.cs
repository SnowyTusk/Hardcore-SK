using Verse;

namespace SK;

public class Building_Embrasure : Building
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void TickRare()
	{
		base.TickRare();
		GenTemperature.EqualizeTemperaturesThroughBuilding(this, 75f, twoWay: false);
	}
}


