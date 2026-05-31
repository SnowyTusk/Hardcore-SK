using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public class PlaceWorker_NoNearPlasmaGeothermalPlant : PlaceWorker
{
	public const int minDistanceBetweenPRG = 15;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGeothermalPlant);
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGeothermalPlant);
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGeothermalPlant.blueprintDef);
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGeothermalPlant.frameDef);
		if (list != null && list.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherPGR".Translate();
		}
		if (list2 != null && list2.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherPGR".Translate();
		}
		if (list3 != null && list3.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherPGR".Translate();
		}
		return true;
	}
}


