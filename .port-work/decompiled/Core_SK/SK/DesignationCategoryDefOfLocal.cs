using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class DesignationCategoryDefOfLocal
{
	public static DesignationCategoryDef Zone;

	public static DesignationCategoryDef ZonesColor;

	static DesignationCategoryDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DesignationCategoryDefOfLocal));
	}
}


