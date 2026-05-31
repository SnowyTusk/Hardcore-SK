using RimWorld;
using Verse;

namespace SK;

public class SpecialThingFilterWorker_Fresh : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		if (!(t is ThingWithComps thingWithComps))
		{
			return false;
		}
		CompRottable comp = thingWithComps.GetComp<CompRottable>();
		if (comp != null)
		{
			return comp.Stage == RotStage.Fresh;
		}
		return false;
	}

	public override bool CanEverMatch(ThingDef def)
	{
		return def.HasComp(typeof(CompRottable));
	}
}


