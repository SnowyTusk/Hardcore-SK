using Verse;

namespace SK;

public class PlaceWorker_WallAttachment : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		Building edifice = (loc - rot.FacingCell).GetEdifice(map);
		if (edifice == null)
		{
			return "SK_MessagePlacementAgainstSupport".Translate();
		}
		if (edifice.def == null || edifice.def.graphicData == null)
		{
			return "SK_MessagePlacementAgainstSupport".Translate();
		}
		if ((edifice.def.graphicData.linkFlags & (LinkFlags.Rock | LinkFlags.Wall)) == 0)
		{
			return "SK_MessagePlacementAgainstSupport".Translate();
		}
		return AcceptanceReport.WasAccepted;
	}
}


