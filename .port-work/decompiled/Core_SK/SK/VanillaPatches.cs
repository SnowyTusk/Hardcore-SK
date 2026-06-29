using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using SK.Utils;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Profile;

namespace SK;

[HarmonyPatch]
public static class VanillaPatches
{
	private static readonly SimpleCurve workAmountToExpRatioBySkillReq = new SimpleCurve
	{
		new CurvePoint(0f, 0.1f),
		new CurvePoint(1f, 0.2f),
		new CurvePoint(10f, 0.5f),
		new CurvePoint(15f, 1f),
		new CurvePoint(20f, 2f)
	};

	private static List<MethodInfo>? _clearDataMethods;

	[HarmonyPatch(typeof(JobDriver_ConstructFinishFrame), "MakeNewToils")]
	[HarmonyPostfix]
	public static IEnumerable<Toil> AddFinishCondition(IEnumerable<Toil> toils, JobDriver_ConstructFinishFrame __instance)
	{
		foreach (Toil toil in toils)
		{
			if (toil.debugName == "MakeNewToils")
			{
				toil.AddFinishAction(delegate
				{
					Frame frame = __instance.job.GetTarget(TargetIndex.A).Thing as Frame;
					int num = frame.BuildDef?.constructionSkillPrerequisite ?? 0;
					__instance.GetActor().skills?.Learn(SkillDefOf.Construction, Mathf.Clamp(frame.WorkToBuild * workAmountToExpRatioBySkillReq.Evaluate(num), 0f, 1000f));
				});
			}
			yield return toil;
		}
	}

	[HarmonyPatch(typeof(JobDriver_TakeCountToInventory), "TryMakePreToilReservations")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> SuppressError(IEnumerable<CodeInstruction> codeInstructions)
	{
		bool firstPassed = false;
		foreach (CodeInstruction codeInstruction in codeInstructions)
		{
			if (!firstPassed && codeInstruction.opcode == OpCodes.Ldc_I4_1)
			{
				firstPassed = true;
			}
			else if (firstPassed && codeInstruction.opcode == OpCodes.Ldc_I4_1)
			{
				codeInstruction.opcode = OpCodes.Ldc_I4_0;
			}
			yield return codeInstruction;
		}
	}

	[HarmonyPatch(typeof(Alert_HypothermicAnimals), "GetReport")]
	[HarmonyPrefix]
	public static bool DisableHypothermicAnimalsAlert()
	{
		return false;
	}

	[HarmonyPatch(typeof(HediffDef), "ResolveReferences")]
	[HarmonyPostfix]
	public static void AddEMPSensitiveDescription(HediffDef __instance)
	{
		HediffCompProperties_ReactOnDamage hediffCompProperties_ReactOnDamage = __instance.CompProps<HediffCompProperties_ReactOnDamage>();
		if (hediffCompProperties_ReactOnDamage != null && hediffCompProperties_ReactOnDamage.damageDefIncoming == DamageDefOf.EMP)
		{
			__instance.description += "\n\n" + "SK.EMPSensitive".Translate();
			__instance.descriptionShort += "\n\n" + "SK.EMPSensitive".Translate();
			if (hediffCompProperties_ReactOnDamage.createHediff != null)
			{
				__instance.descriptionHyperlinks.Add(new DefHyperlink(hediffCompProperties_ReactOnDamage.createHediff));
			}
		}
	}

	[HarmonyPatch(typeof(ChildcareUtility), "SuckleFromLactatingPawn")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> IncreaseBreastFeedingRate(IEnumerable<CodeInstruction> instructions)
	{
		foreach (CodeInstruction instruction in instructions)
		{
			if (CodeInstructionExtensions.Is(instruction, OpCodes.Ldc_R4, (object)5000f))
			{
				instruction.operand = 250f;
			}
			yield return instruction;
		}
	}

	[HarmonyPatch(typeof(DirectXmlLoader), "XmlAssetsInModFolder")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> ErrorWhenCollision(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		Label label = generator.DefineLabel();
		int num = list.FindIndex((CodeInstruction x) => CodeInstructionExtensions.Is(x, OpCodes.Callvirt, (MemberInfo)AccessTools.Method(typeof(Dictionary<string, FileInfo>), "ContainsKey", (Type[])null, (Type[])null)));
		if (num < 0) return list;
		int num2 = list.FindIndex(num, (CodeInstruction x) => CodeInstructionExtensions.Is(x, OpCodes.Callvirt, (MemberInfo)AccessTools.Method(typeof(Dictionary<string, FileInfo>), "Add", (Type[])null, (Type[])null)));
		if (num2 < 0) return list;
		list[num2 + 1].labels.Add((Label)list[num + 1].operand);
		list.InsertRange(num2 + 1, (IEnumerable<CodeInstruction>)(object)new CodeInstruction[4]
		{
			(CodeInstruction)Code.Br_S[(object)(Label)list[num + 1].operand, (string)null],
			new CodeInstruction(OpCodes.Ldloc_S, (object)8)
			{
				labels = { label }
			},
			(CodeInstruction)Code.Callvirt[(object)AccessTools.PropertyGetter(typeof(FileInfo), "FullName"), (string)null],
			(CodeInstruction)Code.Call[(object)AccessTools.Method(typeof(VanillaPatches), "ErrorHelper", (Type[])null, (Type[])null), (string)null]
		});
		list[num + 1].operand = label;
		return list;
	}

	private static void ErrorHelper(string fullname)
	{
		Log.WarningOnce("Duplicate file name: " + fullname, fullname.GetHashCode());
	}

	[HarmonyPatch(typeof(Building_PodLauncher), "GetGizmos")]
	[HarmonyPostfix]
	public static IEnumerable<Gizmo> GetGizmos(IEnumerable<Gizmo> result, Building_PodLauncher __instance)
	{
		Designator_Build podCopy = BuildCopyCommandUtility.FindAllowedDesignator(ThingDefOf.TransportPod);
		foreach (Gizmo item in result)
		{
			if (item is Command_Action command_Action && command_Action.defaultDesc == podCopy?.Desc)
			{
				yield return podCopy;
			}
			else
			{
				yield return item;
			}
		}
	}

	[HarmonyPriority(0)]
	[HarmonyPatch(typeof(SitePartWorker_WorkSite_Hunting), "LootThings")]
	[HarmonyPrefix]
	public static bool Prefix(PlanetTile tile, ref IEnumerable<SitePartWorker_WorkSite.CampLootThingStruct> __result)
	{
		IEnumerable<ThingDef> source = from x in Find.WorldGrid[tile].PrimaryBiome.AllWildAnimals
			where x.RaceProps.leatherDef != null
			select x.RaceProps.leatherDef;
		float weight = 1f / (float)source.Count();
		__result = source.Select((ThingDef def) => new SitePartWorker_WorkSite.CampLootThingStruct
		{
			thing = def,
			thing2 = ThingDefOf.Pemmican,
			weight = weight
		});
		return false;
	}

	[HarmonyPatch(typeof(MemoryUtility), "ClearAllMapsAndWorld")]
	[HarmonyPrefix]
	public static void Prefix()
	{
		if (_clearDataMethods == null)
		{
			_clearDataMethods = GetClearingMethods();
		}
		_clearDataMethods?.ForEach(delegate(MethodInfo x)
		{
			x.Invoke(null, null);
		});
	}

	private static List<MethodInfo>? GetClearingMethods()
	{
		return (from x in GenTypes.AllTypes.SelectMany((Type x) => x.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			where x.HasAttribute<ClearDataOnNewGameAttribute>()
			select x).ToList();
	}
}


