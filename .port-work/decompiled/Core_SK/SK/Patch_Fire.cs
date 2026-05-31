using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch]
public class Patch_Fire
{
	private static readonly FieldInfo flammabilityMax = AccessTools.Field(typeof(Fire), "flammabilityMax");

	[HarmonyPatch(typeof(Fire), "DoFireDamage")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		bool flag = false;
		List<CodeInstruction> codes = instructions.ToList();
		for (int i = 0; i < codes.Count; i++)
		{
			if (codes[i].opcode == OpCodes.Ret && !flag)
			{
				yield return codes[i];
				Label original = generator.DefineLabel();
				codes[i + 1].labels.Add(original);
				Label item = generator.DefineLabel();
				codes[i + 2].labels.Add(item);
				yield return (CodeInstruction)(object)Code.Ldarg_1;
				yield return (CodeInstruction)(object)Code.Isinst[(object)typeof(Filth), (string)null];
				yield return (CodeInstruction)(object)Code.Brtrue_S[(object)original, (string)null];
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldarg_1;
				yield return (CodeInstruction)(object)Code.Ldloc_0;
				yield return (CodeInstruction)(object)Code.Conv_R4;
				yield return (CodeInstruction)(object)Code.Ldarg_0;
				yield return (CodeInstruction)(object)Code.Ldfld[(object)typeof(Fire).GetField("instigator"), (string)null];
				yield return (CodeInstruction)(object)Code.Call[(object)typeof(Patch_Fire).GetMethod("CheckStorageBeforeDamage"), (string)null];
				yield return (CodeInstruction)(object)Code.Ret;
				flag = true;
			}
			else
			{
				yield return codes[i];
			}
		}
	}

	public static void CheckStorageBeforeDamage(Fire fire, Thing thing, float num, Thing instigator)
	{
		Thing thing2 = thing.Map.thingGrid.ThingsListAtFast(thing.Position).Find((Thing c) => c.HasComp<ContainerBase>());
		if (thing2 != null)
		{
			thing2.TakeDamage(new DamageInfo(DamageDefOf.Flame, num, 0f, -1f, instigator ?? fire, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
		}
		else
		{
			thing.TakeDamage(new DamageInfo(DamageDefOf.Flame, num, 0f, -1f, instigator ?? fire, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
		}
	}
}


