using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch]
public static class Patch_GenLeaving_DoLeavingsFor_FirstItemInSmeltProduct
{
	public static readonly FieldInfo FsmeltProduct = AccessTools.Field(typeof(ThingDef), "smeltProducts");

	public static readonly FieldInfo Fcount = AccessTools.Field(typeof(ThingDefCountClass), "count");

	[HarmonyPatch(typeof(GenLeaving), "DoLeavingsFor", new Type[]
	{
		typeof(Thing),
		typeof(Map),
		typeof(DestroyMode),
		typeof(CellRect),
		typeof(Predicate<IntVec3>),
		typeof(List<Thing>)
	})]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> FirstItemInSmeltProduct(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		List<CodeInstruction> list = instructions.ToList();
		int num = list.FindIndex((CodeInstruction x) => x.opcode == OpCodes.Ldfld && x.operand as FieldInfo == FsmeltProduct);
		int num2 = list.FindLastIndex((CodeInstruction x) => x.opcode == OpCodes.Ldfld && x.operand as FieldInfo == Fcount);
		if (num2 <= num)
		{
			Log.Error("Transpiler Failed. count shouldn't be less than smeltProducts");
			return instructions;
		}
		if (num == -1 || num2 == -1)
		{
			Log.Error("Transpiler Failed. Couldn't find " + ((num == -1) ? "SmeltProduct" : "") + " " + ((num2 == -1) ? "count" : ""));
			return instructions;
		}
		list.RemoveRange(num + 1, num2 - num - 1);
		list.InsertRange(num + 1, new List<CodeInstruction>
		{
			new CodeInstruction(OpCodes.Ldc_I4_0, (object)null),
			new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.PropertyGetter(typeof(List<ThingDefCountClass>), "Item"))
		});
		return list;
	}
}


