using Verse;

namespace SK;

public class PlaceWorker_OnlyOnTerrain : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		CompProperties_RestrictedPlacement compProperties_RestrictedPlacement = checkingDef.RestrictedPlacement_Properties();
		TerrainDef terrain = loc.GetTerrain(map);
		if (compProperties_RestrictedPlacement.RestrictedTerrain.Contains(terrain))
		{
			return AcceptanceReport.WasAccepted;
		}
		return "SK_MessagePlacementNotOn".Translate(terrain.label);
	}
}


