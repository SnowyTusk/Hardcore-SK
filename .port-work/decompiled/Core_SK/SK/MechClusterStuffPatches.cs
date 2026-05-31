using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.SketchGen;
using Verse;

namespace SK;

[HarmonyPatch]
public static class MechClusterStuffPatches
{
	private static readonly FieldInfo steel = AccessTools.Field(typeof(ThingDefOf), "Steel");

	[HarmonyPrepare]
	public static bool CheckRoyalty()
	{
		return ModsConfig.RoyaltyActive;
	}

	[HarmonyTargetMethods]
	public static IEnumerable<MethodInfo> TargetMethods()
	{
		yield return AccessTools.Method(typeof(MechClusterGenerator), "AddBuildingsToSketch", (Type[])null, (Type[])null);
		yield return AccessTools.Method(typeof(SketchResolver_MechClusterWalls), "<TryAddWall>g__GenerateWallInRect|9_1", (Type[])null, (Type[])null);
	}

	private static ThingDef PickBarricadeStuff()
	{
		return DefDatabase<ThingCategoryDef>.GetNamed("USLDBar").childThingDefs.RandomElement();
	}

	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> RandomizeBarricadeStuff(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		LocalBuilder stuff = generator.DeclareLocal(typeof(ThingDef));
		yield return new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(MechClusterStuffPatches), "PickBarricadeStuff", (Type[])null, (Type[])null));
		yield return new CodeInstruction(OpCodes.Stloc, (object)stuff);
		foreach (CodeInstruction instruction in instructions)
		{
			if (CodeInstructionExtensions.OperandIs(instruction, (MemberInfo)steel))
			{
				yield return new CodeInstruction(OpCodes.Ldloc, (object)stuff);
			}
			else
			{
				yield return instruction;
			}
		}
	}
}


