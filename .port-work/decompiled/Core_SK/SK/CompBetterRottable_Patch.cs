using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch]
public static class CompBetterRottable_Patch
{
	private static readonly MethodBase RotProgressSetter = AccessTools.PropertySetter(typeof(CompRottable), "RotProgress");

	[HarmonyPatch(typeof(CompRottable), "TickInterval", new Type[] { typeof(int) })]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		List<CodeInstruction> list = instructions.ToList();
		int index = list.FirstIndexOf((CodeInstruction x) => x.opcode == OpCodes.Mul);
		list.InsertRange(index, (IEnumerable<CodeInstruction>)(object)new CodeInstruction[3]
		{
			new CodeInstruction(OpCodes.Ldarg_0, (object)null),
			new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(CompBetterRottable_Patch), "GetRotModifier", (Type[])null, (Type[])null)),
			new CodeInstruction(OpCodes.Mul, (object)null)
		});
		return list;
	}

	[HarmonyPatch(typeof(CompRottable), "TicksUntilRotAtCurrentTemp", MethodType.Getter)]
	[HarmonyPostfix]
	public static void Postfix(CompRottable __instance, ref int __result)
	{
		if (TryGetAnyStorage(__instance, out var storage))
		{
			CompRotModified compRotModified = storage.TryGetComp<CompRotModified>();
			if (compRotModified != null)
			{
				__result = Mathf.RoundToInt((float)__result / compRotModified.RotModifier);
			}
		}
	}

	[HarmonyPatch(typeof(CompRottable), "CompInspectStringExtra")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		List<CodeInstruction> list = instructions.ToList();
		int num = list.FindLastIndex((CodeInstruction x) => x.opcode == OpCodes.Ldloc_0);
		Label label = generator.DefineLabel();
		LocalBuilder localBuilder = generator.DeclareLocal(typeof(string));
		list[num].opcode = OpCodes.Ldarg_0;
		list.InsertRange(num + 1, (IEnumerable<CodeInstruction>)(object)new CodeInstruction[9]
		{
			new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(CompBetterRottable_Patch), "RotModifierStr", (Type[])null, (Type[])null)),
			new CodeInstruction(OpCodes.Stloc_S, (object)localBuilder),
			new CodeInstruction(OpCodes.Ldloc_S, (object)localBuilder),
			new CodeInstruction(OpCodes.Brfalse_S, (object)label),
			new CodeInstruction(OpCodes.Ldloc_0, (object)null),
			new CodeInstruction(OpCodes.Ldloc_S, (object)localBuilder),
			new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.Method(typeof(StringBuilder), "Append", new Type[1] { typeof(string) }, (Type[])null)),
			new CodeInstruction(OpCodes.Pop, (object)null),
			new CodeInstruction(OpCodes.Ldloc_0, (object)null)
			{
				labels = new List<Label> { label }
			}
		});
		return list;
	}

	private static float GetRotModifier(CompRottable comp)
	{
		if (TryGetAnyStorage(comp, out var storage))
		{
			CompRotModified compRotModified = storage.TryGetComp<CompRotModified>();
			if (compRotModified != null)
			{
				return compRotModified.RotModifier;
			}
		}
		return 1f;
	}

	private static bool TryGetAnyStorage(CompRottable comp, out Building_Storage storage)
	{
		storage = (comp.parent.SpawnedOrAnyParentSpawned ? comp.parent.MapHeld.listerBuildings.AllBuildingsColonistOfClass<Building_Storage>().FirstOrDefault((Building_Storage x) => x.AllSlotCellsList().Any((IntVec3 y) => y == comp.parent.PositionHeld)) : null);
		return storage != null;
	}

	private static string RotModifierStr(CompRottable comp)
	{
		if (TryGetAnyStorage(comp, out var storage))
		{
			CompRotModified compRotModified = storage.TryGetComp<CompRotModified>();
			if (compRotModified != null)
			{
				return "\n" + "RotMultiplier".Translate() + ": " + compRotModified.RotModifier.ToStringPercent().Colorize(ColoredText.DateTimeColor);
			}
		}
		return null;
	}
}


