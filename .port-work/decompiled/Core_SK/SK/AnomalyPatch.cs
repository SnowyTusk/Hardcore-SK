using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace SK;

public static class AnomalyPatch
{
	[HarmonyPatch(typeof(Pawn_MutantTracker), "Revert")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> NREFix(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		int num = list.FindIndex((CodeInstruction x) => x.opcode == OpCodes.Ldnull);
		List<CodeInstruction> range = list.GetRange(num - 2, 4);
		list.InsertRange(list.FindLastIndex((CodeInstruction x) => x.opcode == OpCodes.Ret) - 1, range);
		list.RemoveRange(num - 2, 4);
		return list;
	}
}


