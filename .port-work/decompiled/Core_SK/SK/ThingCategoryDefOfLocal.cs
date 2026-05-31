using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class ThingCategoryDefOfLocal
{
	public static ThingCategoryDef Ammo;

	public static ThingCategoryDef StoneChunks;

	public static ThingCategoryDef FoodRaw;

	public static ThingCategoryDef Resources;

	static ThingCategoryDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ThingCategoryDefOfLocal));
	}
}


