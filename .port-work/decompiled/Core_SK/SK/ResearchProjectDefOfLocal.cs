using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class ResearchProjectDefOfLocal
{
	public static ResearchProjectDef ResearchMobileMineralSonarEnhancedScan;

	public static ResearchProjectDef ResearchSkywrathController;

	static ResearchProjectDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ResearchProjectDefOfLocal));
	}
}


