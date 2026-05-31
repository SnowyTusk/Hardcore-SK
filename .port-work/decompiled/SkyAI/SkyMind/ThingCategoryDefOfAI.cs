using RimWorld;
using Verse;

namespace SkyMind;

[DefOf]
public static class ThingCategoryDefOfAI
{
	public static ThingCategoryDef SRifles;

	public static ThingCategoryDef MachineGun;

	static ThingCategoryDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ThingCategoryDefOfAI));
	}
}

