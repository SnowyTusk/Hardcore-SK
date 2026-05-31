using RimWorld;
using Verse;

namespace SkyMind;

[DefOf]
public static class HediffDefOfAI
{
	public static HediffDef Berserk_herb_high;

	public static HediffDef IbuprofenHigh;

	public static HediffDef LeaderWarrior;

	public static HediffDef LeaderWarlord;

	public static HediffDef LeaderAvenger;

	static HediffDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(HediffDefOfAI));
	}
}

