using RimWorld;
using Verse;

namespace SK;

public class WorkGiver_HaulDeliverResourcesToFrames : WorkGiver_ConstructDeliverResourcesToFrames
{
	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Frame frame = t as Frame;
		if (base.HasJobOnThing(pawn, t))
		{
			return !frame.TotalMaterialCost().NullOrEmpty();
		}
		return false;
	}
}


