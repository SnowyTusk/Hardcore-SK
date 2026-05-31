using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class EffecterDefOfLocal
{
	public static EffecterDef EatVegetarian;

	public static EffecterDef EatMeat;

	public static EffecterDef CutStone;

	public static EffecterDef GiantExplosion;

	public static EffecterDef NewRoofWork;

	public static EffecterDef Insectoid_Jumping;

	static EffecterDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(EffecterDefOfLocal));
	}
}


