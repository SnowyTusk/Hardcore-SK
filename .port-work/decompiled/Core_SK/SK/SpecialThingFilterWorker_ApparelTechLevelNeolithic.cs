using RimWorld;
using Verse;

namespace SK;

public class SpecialThingFilterWorker_ApparelTechLevelNeolithic : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		if (t.def.IsApparel)
		{
			return t.def.techLevel == TechLevel.Neolithic;
		}
		return false;
	}

	public override bool CanEverMatch(ThingDef def)
	{
		if (def.IsApparel)
		{
			return def.techLevel == TechLevel.Neolithic;
		}
		return false;
	}

	public override bool AlwaysMatches(ThingDef def)
	{
		if (def.IsApparel)
		{
			return def.techLevel == TechLevel.Neolithic;
		}
		return false;
	}
}


