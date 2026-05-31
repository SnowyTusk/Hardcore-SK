using RimWorld;
using Verse;

namespace SkyMind;

[DefOf]
public static class JobDefOfAI
{
	public static JobDef AITend;

	public static JobDef AnimalRangeAttack;

	public static JobDef AddConsciousnessBuff;

	public static JobDef LootItem;

	static JobDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(JobDefOfAI));
	}
}

