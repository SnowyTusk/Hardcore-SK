using System.Collections.Generic;
using System.Linq;
using Verse;

namespace SK;

public class PlaceWorker_NoNearStoneQuarry : PlaceWorker
{
	public const int minDistanceBetweenSQ = 15;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDefOfLocal.QRY_Quarry);
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor);
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor.blueprintDef);
		List<Thing> list4 = map.listerThings.ThingsOfDef(ThingDefOfLocal.Extractor.frameDef);
		if (list != null && list.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherSQ".Translate();
		}
		if (list2 != null && list2.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherSQ".Translate();
		}
		if (list3 != null && list3.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherSQ".Translate();
		}
		if (list4 != null && list4.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherSQ".Translate();
		}
		return true;
	}
}


