using RimWorld;
using Verse;

namespace SK;

public class WorkGiver_HaulDeliverResourcesToBlueprints : WorkGiver_ConstructDeliverResourcesToBlueprints
{
	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Blueprint blueprint = t as Blueprint;
		if (blueprint is Blueprint_Install)
		{
			return base.HasJobOnThing(pawn, t);
		}
		if (base.HasJobOnThing(pawn, t))
		{
			return !blueprint.TotalMaterialCost().NullOrEmpty();
		}
		return false;
	}
}


