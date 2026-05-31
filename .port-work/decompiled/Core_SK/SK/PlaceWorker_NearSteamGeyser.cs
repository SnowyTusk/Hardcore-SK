using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class PlaceWorker_NearSteamGeyser : PlaceWorker
{
	public const int maxDistanceFromSteamGeyser = 10;

	public const int minDistanceBetweenGH = 15;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		List<Thing> source = map.listerThings.ThingsOfDef(ThingDefOf.SteamGeyser);
		List<Thing> list = map.listerThings.ThingsOfDef(ThingDefOfLocal.GH);
		List<Thing> list2 = map.listerThings.ThingsOfDef(ThingDefOfLocal.GH.blueprintDef);
		List<Thing> list3 = map.listerThings.ThingsOfDef(ThingDefOfLocal.GH.frameDef);
		if (source.Where((Thing Thing) => loc.InHorDistOf(Thing.Position, 10f)).Count() < 1)
		{
			return "NoGeothemalSource".Translate();
		}
		if (list != null && list.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherGH".Translate();
		}
		if (list2 != null && list2.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherGH".Translate();
		}
		if (list3 != null && list3.Where((Thing building) => loc.InHorDistOf(building.Position, 15f)).Count() > 0)
		{
			return "AnotherGH".Translate();
		}
		return true;
	}
}


