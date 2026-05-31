using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace SK.Source.CCL_Stuff.Comps;

[HarmonyPatch]
public static class AllowAutoCastAOEWeapon
{
	[HarmonyPatch(typeof(Pawn), "TryGetAttackVerb")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		bool Found = false;
		List<CodeInstruction> ins = instructions.ToList();
		for (int i = 0; i < ins.Count; i++)
		{
			CodeInstruction val = ins[i];
			if (!Found && CodeInstructionExtensions.Is(val, OpCodes.Ldfld, (MemberInfo)AccessTools.Field(typeof(VerbProperties), "onlyManualCast")))
			{
				yield return val;
				int num = i + 1;
				i = num;
				yield return ins[i];
				Found = true;
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null);
				yield return new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(ThingCompUtility), "TryGetComp", new Type[1] { typeof(Thing) }, new Type[1] { typeof(ManualCastOverride) }));
				yield return new CodeInstruction(OpCodes.Ldfld, (object)AccessTools.Field(typeof(ManualCastOverride), "AutoCastOverride"));
				yield return new CodeInstruction(OpCodes.Brtrue_S, ins[i].operand);
			}
			else
			{
				yield return val;
			}
		}
	}
}


