using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Rimatomics;

namespace SK;

[HarmonyPatch]
public static class Rimatomic_Patches
{
	[HarmonyPatch(typeof(DubUtils), "applyRads")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> applyRads(IEnumerable<CodeInstruction> instructions)
	{
		FieldInfo toxic = AccessTools.Field(typeof(StatDefOf), "ToxicEnvironmentResistance");
		FieldInfo radRes = AccessTools.Field(typeof(StatDefOfLocal), "Radiation");
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.operand == toxic)
			{
				instruction.operand = radRes;
			}
			yield return instruction;
		}
	}
}


