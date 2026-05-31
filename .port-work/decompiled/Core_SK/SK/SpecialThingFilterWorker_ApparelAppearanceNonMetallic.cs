using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class SpecialThingFilterWorker_ApparelAppearanceNonMetallic : SpecialThingFilterWorker
{
	public List<StuffCategoryDef> metalStuff = new List<StuffCategoryDef>
	{
		StuffCategoryDefOf.Metallic,
		StuffCategoryDefOfLocal.HeavyMetallic,
		StuffCategoryDefOfLocal.Precious,
		StuffCategoryDefOfLocal.RareMetallic,
		StuffCategoryDefOfLocal.RuggedMetallic,
		StuffCategoryDefOfLocal.SolidMetallic,
		StuffCategoryDefOfLocal.StrongMetallic
	};

	public override bool Matches(Thing t)
	{
		return CanEverMatch(t.def);
	}

	public override bool AlwaysMatches(ThingDef def)
	{
		if (!def.IsApparel)
		{
			return false;
		}
		return CanEverMatch(def);
	}

	public override bool CanEverMatch(ThingDef def)
	{
		if (def.IsApparel)
		{
			return !IsMetalStuff(def);
		}
		return false;
	}

	public bool IsMetalStuff(ThingDef td)
	{
		bool result = false;
		if (td.stuffCategories != null && !td.stuffCategories.NullOrEmpty())
		{
			foreach (StuffCategoryDef stuffCategory in td.stuffCategories)
			{
				if (metalStuff.Contains(stuffCategory))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}


