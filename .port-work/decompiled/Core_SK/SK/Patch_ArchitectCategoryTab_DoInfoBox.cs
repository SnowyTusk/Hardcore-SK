using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch]
public static class Patch_ArchitectCategoryTab_DoInfoBox
{
	private static Type _infoBoxType = AccessTools.FirstInner(typeof(ArchitectCategoryTab), (Func<Type, bool>)((Type t) => t.Name.Contains("DisplayClass22_0")));

	private static Dictionary<string, string> _cache = new Dictionary<string, string>();

	public static MethodInfo TargetMethod()
	{
		return AccessTools.FirstMethod(_infoBoxType, (Func<MethodInfo, bool>)((MethodInfo m) => m.Name.Contains("b__0")));
	}

	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		FieldInfo fieldInfo = AccessTools.Field(_infoBoxType, "designator");
		FieldInfo fieldInfo2 = AccessTools.Field(_infoBoxType, "infoRect");
		CodeMatcher val = new CodeMatcher(instructions, generator);
		val.MatchStartForward((CodeMatch[])(object)new CodeMatch[9]
		{
			new CodeMatch((OpCode?)OpCodes.Ldarg_0, (object)null, (string)null),
			new CodeMatch((OpCode?)OpCodes.Ldfld, (object)fieldInfo, (string)null),
			new CodeMatch((OpCode?)OpCodes.Brfalse, (object)null, (string)null),
			new CodeMatch((OpCode?)OpCodes.Ldarg_0, (object)null, (string)null),
			new CodeMatch((OpCode?)OpCodes.Ldfld, (object)fieldInfo2, (string)null),
			CodeMatch.Calls(AccessTools.Method(typeof(GenUI), "AtZero", new Type[1] { typeof(Rect) })),
			new CodeMatch((OpCode?)OpCodes.Ldc_R4, (object)7f, (string)null),
			CodeMatch.Calls(AccessTools.Method(typeof(GenUI), "ContractedBy", new Type[2] { typeof(Rect), typeof(float) })),
			new CodeMatch((OpCode?)OpCodes.Stloc_0, (object)null, (string)null)
		});
		if (val.IsInvalid)
		{
			Log.Error("Failed to patch ArchitectCategoryTab.DoInfoBox (0)");
			return instructions;
		}
		val.Advance(3);
		Label label = default(Label);
		val.CreateLabel(out label);
		val.Advance(-1);
		Label label2 = (Label)val.Operand;
		val.SetAndAdvance(OpCodes.Brtrue, (object)label);
		val.InsertAndAdvance((CodeInstruction[])(object)new CodeInstruction[2]
		{
			CodeInstruction.Call((Expression<Action>)(() => ClearCache())),
			new CodeInstruction(OpCodes.Br, (object)label2)
		});
		val.MatchStartForward((CodeMatch[])(object)new CodeMatch[2]
		{
			new CodeMatch((OpCode?)OpCodes.Ldnull, (object)null, (string)null),
			CodeMatch.Calls(AccessTools.Method(typeof(GenText), "TruncateHeight", new Type[4] { typeof(string), typeof(float), typeof(float), typeof(Dictionary<string, string>) }))
		});
		if (val.IsValid)
		{
			FieldInfo fieldInfo3 = AccessTools.Field(typeof(Patch_ArchitectCategoryTab_DoInfoBox), "_cache");
			val.SetAndAdvance(OpCodes.Ldsfld, (object)fieldInfo3);
		}
		return val.InstructionEnumeration();
	}

	private static void ClearCache()
	{
		if (_cache.Count > 0)
		{
			_cache.Clear();
		}
	}
}


