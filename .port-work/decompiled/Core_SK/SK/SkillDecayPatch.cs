using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch]
public static class SkillDecayPatch
{
	[HarmonyPatch(typeof(Verb_MeleeApplyHediff), "ApplyMeleeDamageToTarget")]
	public static class Patch_Verb_MeleeApplyHediff
	{
		public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator g)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected O, but got Unknown
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected O, but got Unknown
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Expected O, but got Unknown
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Expected O, but got Unknown
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Expected O, but got Unknown
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Expected O, but got Unknown
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Expected O, but got Unknown
			CodeMatcher val = new CodeMatcher(instructions, g);
			MethodInfo methodInfo = AccessTools.Method(typeof(DamageWorker.DamageResult), "AddPart", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				Log.Error("[Core_SK] :: failed to patch Verb_MeleeApplyHediff.ApplyMeleeDamageToTarget (0)");
				return instructions;
			}
			val.MatchStartForward((CodeMatch[])(object)new CodeMatch[4]
			{
				new CodeMatch((OpCode?)OpCodes.Ldloc_0, (object)null, (string)null),
				new CodeMatch((OpCode?)OpCodes.Ldloc_1, (object)null, (string)null),
				new CodeMatch((OpCode?)OpCodes.Ldloc_3, (object)null, (string)null),
				new CodeMatch((OpCode?)OpCodes.Callvirt, (object)methodInfo, (string)null)
			});
			if (!val.IsValid)
			{
				Log.Error("[Core_SK] :: failed to patch Verb_MeleeApplyHediff.ApplyMeleeDamageToTarget (1)");
				return instructions;
			}
			Label label = default(Label);
			val.CreateLabel(out label);
			MethodInfo methodInfo2 = AccessTools.PropertyGetter(typeof(IEnumerator<>).MakeGenericType(typeof(BodyPartRecord)), "Current");
			if (methodInfo2 == null)
			{
				Log.Error("[Core_SK] :: failed to patch Verb_MeleeApplyHediff.ApplyMeleeDamageToTarget (2)");
				return instructions;
			}
			val.Start();
			val.MatchEndForward((CodeMatch[])(object)new CodeMatch[4]
			{
				new CodeMatch((OpCode?)OpCodes.Br_S, (object)null, (string)null),
				new CodeMatch((OpCode?)OpCodes.Ldloc_2, (object)null, (string)null),
				new CodeMatch((OpCode?)OpCodes.Callvirt, (object)methodInfo2, (string)null),
				new CodeMatch((OpCode?)OpCodes.Stloc_3, (object)null, (string)null)
			});
			if (!val.IsValid)
			{
				Log.Error("[Core_SK] :: failed to patch Verb_MeleeApplyHediff.ApplyMeleeDamageToTarget (3)");
				return instructions;
			}
			val.Advance(1);
			val.Insert((CodeInstruction[])(object)new CodeInstruction[9]
			{
				new CodeInstruction(OpCodes.Nop, (object)null),
				CodeInstruction.LoadLocal(0, false),
				CodeInstruction.LoadLocal(1, false),
				CodeInstruction.LoadArgument(0, false),
				CodeInstruction.LoadField(typeof(Verb), "tool", false),
				CodeInstruction.LoadField(typeof(Tool), "hediff", false),
				CodeInstruction.LoadLocal(3, false),
				CodeInstruction.Call((Expression<Action>)(() => CanApplyHediff(null, null, null))),
				new CodeInstruction(OpCodes.Brfalse, (object)label)
			});
			return val.InstructionEnumeration();
		}

		public static bool CanApplyHediff(Pawn pawn, HediffDef hediff, BodyPartRecord part)
		{
			return !pawn.health.hediffSet.hediffs.Where((Hediff h) => h.CurStage != null && h.CurStage.makeImmuneTo != null).Any((Hediff h) => h.CurStage.makeImmuneTo.Any((HediffDef x) => x == hediff));
		}
	}

	internal static readonly float[] defaultDecayValue = new float[21]
	{
		0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f,
		-0.1f, -0.2f, -0.4f, -0.6f, -1f, -1.8f, -2.8f, -4f, -6f, -8f,
		-12f
	};

	internal static readonly SimpleCurve defaultDecayCurve = new SimpleCurve
	{
		new CurvePoint(0f, 0f),
		new CurvePoint(1f, 0f),
		new CurvePoint(2f, 0f),
		new CurvePoint(3f, 0f),
		new CurvePoint(4f, 0f),
		new CurvePoint(5f, 0f),
		new CurvePoint(6f, 0f),
		new CurvePoint(7f, 0f),
		new CurvePoint(8f, 0f),
		new CurvePoint(9f, 0f),
		new CurvePoint(10f, -0.1f),
		new CurvePoint(11f, -0.2f),
		new CurvePoint(12f, -0.4f),
		new CurvePoint(13f, -0.6f),
		new CurvePoint(14f, -1f),
		new CurvePoint(15f, -1.8f),
		new CurvePoint(16f, -2.8f),
		new CurvePoint(17f, -4f),
		new CurvePoint(18f, -6f),
		new CurvePoint(19f, -8f),
		new CurvePoint(20f, -12f)
	};

	internal const float lossThreshold = -1000f;

	private static readonly FieldInfo skillDef = AccessTools.Field(typeof(SkillRecord), "def");

	private static readonly FieldInfo levelInt = AccessTools.Field(typeof(SkillRecord), "levelInt");

	private static readonly FieldInfo ExtDictField = AccessTools.Field(typeof(ProjectSettings), "skillDecayExtensions");

	private static readonly Dictionary<SkillDef, SkillDecayExtension> ExtDict = Controller.Settings.skillDecayExtensions;

	private static int GetThreshold(SkillRecord record)
	{
		if (!ExtDict.ContainsKey(record.def))
		{
			return 4000;
		}
		return ExtDict[record.def].xpThresholdPerDay;
	}

	[HarmonyPrepare]
	public static bool Prepare()
	{
		return Controller.Settings.UseCustomSkillDecay;
	}

	[HarmonyPatch(typeof(SkillRecord), "LearningSaturatedToday", MethodType.Getter)]
	[HarmonyPostfix]
	public static void UnlockSoftLearnLock(SkillRecord __instance, ref bool __result)
	{
		__result = (ExtDict.ContainsKey(__instance.def) ? ((float)ExtDict[__instance.def].xpThresholdPerDay < __instance.xpSinceMidnight) : __result);
	}

	[HarmonyPatch(typeof(SkillUI), "GetSkillDescription")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> LoadDefModExtThreshold(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		foreach (CodeInstruction instruction in instructions)
		{
			if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldc_I4, (object)4000))
			{
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Call[(object)AccessTools.Method(typeof(SkillDecayPatch), "GetThreshold", (Type[])null, (Type[])null), (string)null];
			}
			else
			{
				yield return instruction;
			}
		}
	}

	[HarmonyPatch(typeof(SkillRecord), "Interval")]
	[HarmonyPrefix]
	public static bool GoodMemory(SkillRecord __instance)
	{
		if (__instance.LastLearntTick() + 60000 > Find.TickManager.TicksGame)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(SkillRecord), "ExposeData")]
	[HarmonyPostfix]
	public static void StoreLastLearntTick(SkillRecord __instance)
	{
		Scribe_Values.Look(ref __instance.LastLearntTick(), "lastLearntTick", 0);
		if (Scribe.mode == LoadSaveMode.PostLoadInit && __instance.LastLearntTick() == 0)
		{
			__instance.LastLearntTick() = Find.TickManager.TicksGame - 60000;
		}
	}

	[HarmonyPatch(typeof(SkillRecord), "Interval")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> DecayCurveReroute(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		MethodInfo DicItem = AccessTools.Method(typeof(Dictionary<SkillDef, SkillDecayExtension>), "get_Item", (Type[])null, (Type[])null);
		MethodInfo ContainsKey = AccessTools.Method(typeof(Dictionary<SkillDef, SkillDecayExtension>), "ContainsKey", (Type[])null, (Type[])null);
		foreach (CodeInstruction inst in instructions)
		{
			if (inst.opcode == OpCodes.Ldloc_1)
			{
				Label label = generator.DefineLabel();
				inst.labels.Add(label);
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)AccessTools.Field(typeof(Controller), "Settings"), (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)ExtDictField, (string)null];
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldfld[(object)skillDef, (string)null];
				yield return (CodeInstruction)(object)Code.Callvirt[(object)ContainsKey, (string)null];
				yield return (CodeInstruction)(object)Code.Brfalse_S[(object)label, (string)null];
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldsfld[(object)AccessTools.Field(typeof(Controller), "Settings"), (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)ExtDictField, (string)null];
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldfld[(object)skillDef, (string)null];
				yield return (CodeInstruction)(object)Code.Callvirt[(object)DicItem, (string)null];
				yield return (CodeInstruction)(object)Code.Ldfld[(object)AccessTools.Field(typeof(SkillDecayExtension), "decayCurve"), (string)null];
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldc_I4_0;
				yield return (CodeInstruction)(object)Code.Callvirt[(object)AccessTools.Method(typeof(SkillRecord), "GetLevel", (Type[])null, (Type[])null), (string)null];
				yield return (CodeInstruction)(object)Code.Conv_R4;
				yield return (CodeInstruction)(object)Code.Callvirt[(object)AccessTools.Method(typeof(SimpleCurve), "Evaluate", (Type[])null, (Type[])null), (string)null];
				yield return (CodeInstruction)(object)Code.Ldloc_0;
				yield return (CodeInstruction)(object)Code.Mul;
				yield return (CodeInstruction)(object)Code.Ldc_I4_0;
				yield return (CodeInstruction)(object)Code.Ldc_I4_0;
				yield return (CodeInstruction)(object)Code.Call[(object)AccessTools.Method(typeof(SkillRecord), "Learn", (Type[])null, (Type[])null), (string)null];
				yield return (CodeInstruction)(object)Code.Ret;
			}
			yield return inst;
		}
	}

	[HarmonyPatch(typeof(SkillRecord), "Learn")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> LossThresholdReroute(IEnumerable<CodeInstruction> instructions)
	{
		Label firstInst = default(Label);
		instructions.First().labels.Add(firstInst);
		yield return (CodeInstruction)(object)Code.Ldarg_1;
		yield return (CodeInstruction)(object)Code.Ldc_R4[(object)0f, (string)null];
		yield return (CodeInstruction)(object)Code.Ble_Un_S[(object)firstInst, (string)null];
		yield return (CodeInstruction)(object)Code.Ldarg_0;
		yield return (CodeInstruction)(object)Code.Call[(object)AccessTools.Method(typeof(Fields), "LastLearntTick", (Type[])null, (Type[])null), (string)null];
		yield return (CodeInstruction)(object)Code.Call[(object)AccessTools.PropertyGetter(typeof(Find), "TickManager"), (string)null];
		yield return (CodeInstruction)(object)Code.Callvirt[(object)AccessTools.PropertyGetter(typeof(TickManager), "TicksGame"), (string)null];
		yield return (CodeInstruction)(object)Code.Stind_I4;
		foreach (CodeInstruction instruction in instructions)
		{
			yield return instruction;
		}
	}
}


