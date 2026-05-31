using RimWorld;
using Verse;

namespace SK;

public class PlaceWorker_OnlyOnThing : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		CompProperties_RestrictedPlacement compProperties_RestrictedPlacement = checkingDef.RestrictedPlacement_Properties();
		foreach (Thing thing2 in loc.GetThingList(map))
		{
			if (compProperties_RestrictedPlacement.RestrictedThing.Contains(thing2.def))
			{
				return AcceptanceReport.WasAccepted;
			}
		}
		return "SK_MessagePlacementNotHere".Translate();
	}

	public override bool ForceAllowPlaceOver(BuildableDef other)
	{
		return other == ThingDefOf.SteamGeyser;
	}
}


