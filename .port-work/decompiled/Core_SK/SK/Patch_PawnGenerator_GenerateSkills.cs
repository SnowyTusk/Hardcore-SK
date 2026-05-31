using System;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(PawnGenerator), "GenerateSkills", new Type[]
{
	typeof(Pawn),
	typeof(PawnGenerationRequest)
})]
internal static class Patch_PawnGenerator_GenerateSkills
{
	internal static void Postfix(ref Pawn pawn)
	{
		if (pawn.ageTracker.AgeBiologicalYears >= 13)
		{
			TraitUtility.PassionUpdate(pawn, null);
		}
	}
}


