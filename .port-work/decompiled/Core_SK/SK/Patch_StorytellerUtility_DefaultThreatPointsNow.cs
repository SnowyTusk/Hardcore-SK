using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace SK;

[HarmonyPatch]
public static class Patch_StorytellerUtility_DefaultThreatPointsNow
{
	private static readonly MethodBase defaultPointMethod = AccessTools.Method(typeof(StorytellerUtility), "DefaultThreatPointsNow", (Type[])null, (Type[])null);

	private static readonly MethodInfo GlobalPointsMin = AccessTools.Method(typeof(StorytellerUtility), "GlobalPointsMin", (Type[])null, (Type[])null);

	private static readonly FieldInfo wealthCurve = AccessTools.Field(typeof(StorytellerUtility), "PointsPerWealthCurve");

	private static readonly FieldInfo pawnpointWealthCurve = AccessTools.Field(typeof(StorytellerUtility), "PointsPerColonistByWealthCurve");

	private static readonly FieldInfo mechfactorWealthCurve = AccessTools.Field(typeof(StorytellerUtility), "PointsFactorForColonyMechsCurve");

	private static readonly FieldInfo mutantfactorWealthCurve = AccessTools.Field(typeof(StorytellerUtility), "PointsFactorForColonySubhumanCurve");

	private static readonly FieldInfo fixedWealthCurve = AccessTools.Field(typeof(StorytellerUtility), "FixedWealthModeMapWealthFromTimeCurve");

	private static readonly FieldInfo ConfigDef = AccessTools.Field(typeof(ConfigDefOf), "Config");

	public static MethodBase TargetMethod()
	{
		return defaultPointMethod;
	}

	[HarmonyPriority(0)]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		foreach (CodeInstruction instruction in instructions)
		{
			if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldsfld, (MemberInfo)wealthCurve))
			{
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)ConfigDef, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(Config), "wealthPointCurve"), (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldsfld, (MemberInfo)pawnpointWealthCurve))
			{
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)ConfigDef, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(Config), "pawnpointWealthCurve"), (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldsfld, (MemberInfo)mechfactorWealthCurve))
			{
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)ConfigDef, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(Config), "mechfactorWealthCurve"), (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldsfld, (MemberInfo)mutantfactorWealthCurve))
			{
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)ConfigDef, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(Config), "mutantfactorWealthCurve"), (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldsfld, (MemberInfo)fixedWealthCurve))
			{
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)ConfigDef, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(Config), "fixedWealthCurve"), (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Call, (MemberInfo)GlobalPointsMin))
			{
				yield return (CodeInstruction)(object)Code.Ldc_R4[(object)350f, (string)null];
			}
			else if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldc_R4, (object)10000f))
			{
				yield return (CodeInstruction)(object)Code.Ldc_R4[(object)30000f, (string)null];
			}
			else
			{
				yield return instruction;
			}
		}
	}
}


