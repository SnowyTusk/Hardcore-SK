using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch]
public static class Rimatomic_RemoveWarning
{
	private static readonly MethodInfo get_Name = AccessTools.PropertyGetter(typeof(Pawn), "Name");

	private static readonly MethodInfo Warning = AccessTools.Method(typeof(Log), "Warning", new Type[1] { typeof(string) }, (Type[])null);

	public static bool Prepare()
	{
		bool flag = true;
		FieldInfo[] fields = typeof(Rimatomic_RemoveWarning).GetFields(BindingFlags.Static | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.GetValue(null) == null)
			{
				Log.Error(fieldInfo.Name + " is null. Skipping Transpiler");
				flag = false;
			}
		}
		return ModsConfig.IsActive("dubwise.rimatomics") && flag;
	}

	[HarmonyPatch(typeof(Rimatomics.DubUtils), "GetSkill")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> RemoveWarning(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		List<CodeInstruction> list = instructions.ToList();
		List<int> list2 = new List<int>();
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (!flag && list[i].operand as MethodInfo == get_Name)
			{
				flag = true;
				list2.Add(i - 1);
			}
			else if (flag && list[i].operand as MethodInfo == Warning)
			{
				flag = false;
				list2.Add(i);
			}
		}
		if (list2.Count < 4)
		{
			return list;
		}
		list.RemoveRange(list2[2], list2[3] - list2[2] + 1);
		list.RemoveRange(list2[0], list2[1] - list2[0] + 1);
		return list;
	}
}


