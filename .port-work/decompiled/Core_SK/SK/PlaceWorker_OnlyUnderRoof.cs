using Verse;

namespace SK;

public class PlaceWorker_OnlyUnderRoof : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		if (!map.roofGrid.Roofed(loc))
		{
			return "SK_MessagePlacementMustBeUnderRoof".Translate();
		}
		return AcceptanceReport.WasAccepted;
	}
}


