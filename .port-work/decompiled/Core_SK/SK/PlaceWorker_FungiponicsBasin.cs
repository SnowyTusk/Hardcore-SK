using System.Collections.Generic;
using Verse;

namespace SK;

public class PlaceWorker_FungiponicsBasin : PlaceWorker
{
	public const float minDistanceBetweenFungiponicsBasins = 5.9f;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(loc, rot, checkingDef.Size))
		{
			_ = item;
			if (!map.roofGrid.Roofed(loc))
			{
				return new AcceptanceReport("CaveworldFlora.MustBeRoofed".Translate());
			}
		}
		List<Thing> list = new List<Thing>();
		foreach (Thing item2 in (IEnumerable<Thing>)map.listerThings.ThingsOfDef(ThingDefOfLocal.FungiponicsBasin))
		{
			list.Add(item2);
		}
		foreach (Thing item3 in (IEnumerable<Thing>)map.listerThings.ThingsOfDef(ThingDefOfLocal.FungiponicsBasin.blueprintDef))
		{
			list.Add(item3);
		}
		foreach (Thing item4 in (IEnumerable<Thing>)map.listerThings.ThingsOfDef(ThingDefOfLocal.FungiponicsBasin.frameDef))
		{
			list.Add(item4);
		}
		foreach (Thing item5 in list)
		{
			if (item5.Position.InHorDistOf(loc, 5.9f))
			{
				return new AcceptanceReport("CaveworldFlora.TooClose".Translate());
			}
		}
		return true;
	}
}


