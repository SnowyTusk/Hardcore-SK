using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public class PlaceWorker_NoNearMineExtractor : PlaceWorker
{
	public const int minDistanceBetweenME = 15;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor);
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor);
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor.blueprintDef);
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor.frameDef);
		if (list != null && list.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherME".Translate();
		}
		if (list2 != null && list2.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherME".Translate();
		}
		if (list3 != null && list3.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherME".Translate();
		}
		return true;
	}
}


