using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public class PlaceWorker_PGNearPlasmaGeothermalPlant : PlaceWorker
{
	public const int maxDistanceFromPlasmaGeothermalPlant = 10;

	public const int minDistanceBetweenPG = 10;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		List<Thing> source = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGeothermalPlant);
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGen);
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGen.blueprintDef);
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDefOfLocal.PlasmaGen.frameDef);
		if (source.Where((Thing Thing) => loc.InHorDistOf(Thing.Position, 10f)).Count() < 1)
		{
			return "NoPlasmaGeothermalPlant".Translate();
		}
		if (list != null && list.Where((Thing building) => loc.InHorDistOf(building.Position, 10f)).Count() > 0)
		{
			return "AnotherPG".Translate();
		}
		if (list2 != null && list2.Where((Thing building) => loc.InHorDistOf(building.Position, 10f)).Count() > 0)
		{
			return "AnotherPG".Translate();
		}
		if (list3 != null && list3.Where((Thing building) => loc.InHorDistOf(building.Position, 10f)).Count() > 0)
		{
			return "AnotherPG".Translate();
		}
		return true;
	}
}


