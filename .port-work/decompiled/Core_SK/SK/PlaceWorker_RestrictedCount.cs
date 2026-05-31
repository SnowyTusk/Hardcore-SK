using Verse;

namespace SK;

public class PlaceWorker_RestrictedCount : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		CompProperties_RestrictedPlacement compProperties_RestrictedPlacement = checkingDef.RestrictedPlacement_Properties();
		ThingDef thingDef = checkingDef as ThingDef;
		if (map.listerThings.ThingsOfDef(thingDef).Count + map.listerThings.ThingsOfDef(thingDef.blueprintDef).Count >= compProperties_RestrictedPlacement.MaxCount)
		{
			return "SK_MessagePlacementCountRestricted".Translate(compProperties_RestrictedPlacement.MaxCount);
		}
		return AcceptanceReport.WasAccepted;
	}
}


