using Verse;

namespace SK;

public class PlaceWorker_OnMudAndWater : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		if (TerrainCheck.IsMudAndWaterNotOcean(loc, map))
		{
			return true;
		}
		return "OnMudOrWaterReportString".Translate();
	}
}


