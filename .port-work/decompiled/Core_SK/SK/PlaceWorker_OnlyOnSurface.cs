using Verse;

namespace SK;

public class PlaceWorker_OnlyOnSurface : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		foreach (Thing thing2 in loc.GetThingList(map))
		{
			if (thing2.def.surfaceType != SurfaceType.None)
			{
				return AcceptanceReport.WasAccepted;
			}
		}
		return "SK_MessagePlacementItemSurface".Translate();
	}
}


