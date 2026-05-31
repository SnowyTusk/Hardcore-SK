using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace SK;

public class SpecialPatches
{
	private static class InfoFix
	{
		public static bool Prefix(ref Command_Action __result)
		{
			__result = new Command_Action
			{
				action = Empty,
				defaultLabel = "",
				defaultDesc = "",
				icon = null,
				iconDrawScale = 0.5f
			};
			__result.Disable("Disabled");
			return false;
		}
	}

	public static void Init()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		Type type = AccessTools.TypeByName("DubsBadHygiene.DubUtils");
		if (type != null)
		{
			try
			{
				MethodInfo methodInfo = AccessTools.Method(type, "Command_Wikilink", (Type[])null, (Type[])null);
				HarmonyMethod val = new HarmonyMethod(typeof(InfoFix).GetMethod("Prefix"));
				HarmonyBase.instance.Patch((MethodBase)methodInfo, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				Log.Error("Cannot apply on custom assembly : " + ex.Message);
			}
		}
		if (ModsConfig.IsActive("uuugggg.tdfindlib"))
		{
			Log.Message("[HSK] :: TD FindLib found, patching...");
			try
			{
				HarmonyBase.instance.Patch((MethodBase)AccessTools.Method("TD_Find_Lib.QueryDrawerWindow:DrawHeader", (Type[])null, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(SpecialPatches).GetMethod("StopCheck")), (HarmonyMethod)null);
			}
			catch (Exception ex2)
			{
				Log.Error("Cannot apply on custom assembly : " + ex2.Message);
			}
		}
	}

	public static IEnumerable<CodeInstruction> StopCheck(IEnumerable<CodeInstruction> instructions)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		FieldInfo godMode = AccessTools.Field(typeof(DebugSettings), "godMode");
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		int num = list.FindLastIndex((CodeInstruction x) => CodeInstructionExtensions.Is(x, OpCodes.Ldsfld, (MemberInfo)godMode));
		if (num == -1)
		{
			Log.Error("Cannot find godMode field");
			return instructions;
		}
		list.RemoveRange(num, 6);
		int num2 = list.FindIndex((CodeInstruction x) => CodeInstructionExtensions.Is(x, OpCodes.Ldsfld, (MemberInfo)godMode));
		if (num2 == -1)
		{
			Log.Error("Cannot find godMode field");
			return instructions;
		}
		list.Insert(num2, new CodeInstruction(OpCodes.Br_S, list[num2 + 1].operand));
		return list;
	}

	public static void Empty()
	{
	}
}


