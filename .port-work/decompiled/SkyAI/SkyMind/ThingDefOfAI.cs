using RimWorld;
using Verse;

namespace SkyMind;

[DefOf]
public static class ThingDefOfAI
{
	public static ThingDef SteelBar;

	static ThingDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ThingDefOfAI));
	}
}

