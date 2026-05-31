using Verse;

namespace SK;

public class PlaceWorker_NearWater : PlaceWorker
{
	public bool water;

	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		water = TerrainCheck.NearWater(loc, map, 5f);
		if (!water)
		{
			return new AcceptanceReport("MustBeNearWater".Translate());
		}
		return true;
	}
}


