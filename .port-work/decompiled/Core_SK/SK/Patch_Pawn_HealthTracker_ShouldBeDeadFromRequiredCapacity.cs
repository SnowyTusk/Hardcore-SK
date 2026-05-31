using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Pawn_HealthTracker), "ShouldBeDeadFromRequiredCapacity")]
public static class Patch_Pawn_HealthTracker_ShouldBeDeadFromRequiredCapacity
{
	public static Dictionary<string, HediffDef> ailmentDictionary = new Dictionary<string, HediffDef>
	{
		{
			"Metabolism",
			HediffDefOfDeathRattle.IntestinalFailure
		},
		{ "BloodFiltration", null },
		{
			"BloodPumping",
			HediffDefOfDeathRattle.ClinicalDeathNoHeartbeat
		},
		{
			"Breathing",
			HediffDefOfDeathRattle.ClinicalDeathAsphyxiation
		},
		{
			"Consciousness",
			HediffDefOfDeathRattle.Coma
		}
	};

	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> DeathRattleException(IEnumerable<CodeInstruction> instrs, ILGenerator gen)
	{
		bool trigger = false;
		foreach (CodeInstruction itr in instrs)
		{
			yield return itr;
			if (trigger)
			{
				trigger = false;
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null);
				yield return new CodeInstruction(OpCodes.Ldarg_0, (object)null);
				yield return new CodeInstruction(OpCodes.Ldfld, (object)AccessTools.Field(typeof(Pawn_HealthTracker), "pawn"));
				yield return new CodeInstruction(OpCodes.Ldloc_2, (object)null);
				yield return new CodeInstruction(OpCodes.Callvirt, (object)AccessTools.Method(typeof(Patch_Pawn_HealthTracker_ShouldBeDeadFromRequiredCapacity), "AddCustomHediffs", new Type[3]
				{
					typeof(Pawn_HealthTracker),
					typeof(Pawn),
					typeof(PawnCapacityDef)
				}, (Type[])null));
				yield return itr;
			}
			if (CodeInstructionExtensions.Is(itr, OpCodes.Callvirt, (MemberInfo)AccessTools.Method(typeof(PawnCapacitiesHandler), "CapableOf", new Type[1] { typeof(PawnCapacityDef) }, (Type[])null)))
			{
				trigger = true;
			}
		}
	}

	public static bool AddCustomHediffs(Pawn_HealthTracker tracker, Pawn pawn, PawnCapacityDef pawnCapacityDef)
	{
		if (pawn.health.hediffSet.GetBrain() == null)
		{
			return false;
		}
		if (pawnCapacityDef == null)
		{
			return false;
		}
		if (pawn.health.hediffSet.HasHediff(HediffDefOf.XenogermReplicating))
		{
			return false;
		}
		if (!Rand.Chance(Controller.Settings.deathRattleChance))
		{
			return false;
		}
		if (pawn.RaceProps.IsFlesh && pawnCapacityDef.lethalFlesh && !tracker.capacities.CapableOf(pawnCapacityDef) && ailmentDictionary.ContainsKey(pawnCapacityDef.defName))
		{
			HediffDef hediffDef = null;
			if (pawnCapacityDef.defName == "Metabolism")
			{
				hediffDef = HediffDefOfDeathRattle.IntestinalFailure;
			}
			else if (pawnCapacityDef.defName == "BloodPumping")
			{
				hediffDef = HediffDefOfDeathRattle.ClinicalDeathNoHeartbeat;
			}
			else if (pawnCapacityDef.defName == "Breathing")
			{
				hediffDef = HediffDefOfDeathRattle.ClinicalDeathAsphyxiation;
			}
			else if (pawnCapacityDef.defName == "Consciousness")
			{
				hediffDef = HediffDefOfDeathRattle.Coma;
			}
			else if (pawn.health.hediffSet.GetNotMissingParts(BodyPartHeight.Undefined, BodyPartDepth.Inside).FirstOrDefault((BodyPartRecord p) => p.def.defName == "Liver") == null && !pawn.health.hediffSet.HasHediff(HediffDefOfDeathRattle.LiverFailure))
			{
				hediffDef = HediffDefOfDeathRattle.LiverFailure;
			}
			else if (pawn.health.hediffSet.GetNotMissingParts(BodyPartHeight.Undefined, BodyPartDepth.Inside).FirstOrDefault((BodyPartRecord p) => p.def.defName.Contains("Kidney")) == null)
			{
				hediffDef = HediffDefOfDeathRattle.KidneyFailure;
			}
			if (hediffDef != null && !pawn.health.hediffSet.HasHediff(hediffDef))
			{
				Hediff_DeathRattle hediff_DeathRattle = HediffMaker.MakeHediff(hediffDef, pawn) as Hediff_DeathRattle;
				hediff_DeathRattle.cause = pawnCapacityDef;
				pawn.health.AddHediff(hediff_DeathRattle);
			}
			return true;
		}
		return false;
	}
}


