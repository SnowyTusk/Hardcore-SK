using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(PawnGenerator))]
[HarmonyPatch("GenerateGearFor")]
internal static class Patch_PawnGenerator_GenerateGearFor
{
	public static bool Prefix(Pawn pawn)
	{
		if (pawn.RaceProps != null && pawn.RaceProps.FleshType == FleshTypeDefOf.Insectoid)
		{
			return false;
		}
		return true;
	}
}


