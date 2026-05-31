using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class PlantFlower : Plant
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (base.Map != null && base.Position.InBounds(base.Map))
		{
			Potcheck(out var plantgrower);
			if (plantgrower != null)
			{
				def.plant.maxMeshCount = 9;
				def.selectable = true;
				def.altitudeLayer = AltitudeLayer.BuildingBelowTop;
			}
		}
	}

	public void Potcheck(out Thing plantgrower)
	{
		plantgrower = null;
		List<Thing> list = base.Map.thingGrid.ThingsListAt(base.Position);
		if (list == null || list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null && list[i] is Building_PlantGrower)
			{
				plantgrower = list[i];
				break;
			}
		}
	}
}


