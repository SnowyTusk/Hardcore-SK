using RimWorld;

namespace SK;

[DefOf]
public static class StuffCategoryDefOfLocal
{
	public static StuffCategoryDef RareMetallic;

	public static StuffCategoryDef SolidMetallic;

	public static StuffCategoryDef HeavyMetallic;

	public static StuffCategoryDef StrongMetallic;

	public static StuffCategoryDef RuggedMetallic;

	public static StuffCategoryDef Precious;

	static StuffCategoryDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(StuffCategoryDefOfLocal));
	}
}


