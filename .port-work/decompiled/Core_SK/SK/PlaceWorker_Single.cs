using Verse;

namespace SK;

public class PlaceWorker_Single : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		if (map.listerBuildings.allBuildingsColonist.Any((Building b) => b.def == checkingDef))
		{
			return "NoMoreThanOne".Translate();
		}
		return AcceptanceReport.WasAccepted;
	}
}


