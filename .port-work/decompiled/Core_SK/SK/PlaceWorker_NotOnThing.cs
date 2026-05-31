using Verse;

namespace SK;

public class PlaceWorker_NotOnThing : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		CompProperties_RestrictedPlacement compProperties_RestrictedPlacement = checkingDef.RestrictedPlacement_Properties();
		foreach (Thing thing2 in loc.GetThingList(map))
		{
			if (compProperties_RestrictedPlacement.RestrictedThing.Contains(thing2.def))
			{
				return "SK_MessagePlacementNotOn".Translate(thing2.def.label);
			}
		}
		return AcceptanceReport.WasAccepted;
	}
}


