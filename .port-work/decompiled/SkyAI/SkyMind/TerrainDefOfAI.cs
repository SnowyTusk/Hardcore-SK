using RimWorld;
using Verse;

namespace SkyMind;

[DefOf]
public static class TerrainDefOfAI
{
	public static TerrainDef Marsh;

	static TerrainDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(TerrainDefOfAI));
	}
}

