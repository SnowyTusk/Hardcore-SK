using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(PowerBeam), "StartRandomFireAndDoFlameDamage")]
internal class Patch_PowerBeam_StartRandomFireAndDoFlameDamage
{
	private static List<Thing> tmpThings = new List<Thing>();

	private static bool Prefix(PowerBeam __instance, ref IntRange ___FlameDamageAmountRange)
	{
		IntVec3 intVec = (from x in GenRadial.RadialCellsAround(__instance.Position, 15f, useCenter: true)
			where x.InBounds(__instance.Map)
			select x).RandomElementByWeight((IntVec3 x) => 1f - Mathf.Min(x.DistanceTo(__instance.Position) / 15f, 1f) + 0.05f);
		if (SK_Utility.ShouldBreachRoof(intVec, __instance.Map))
		{
			FireUtility.TryStartFireIn(intVec, __instance.Map, Rand.Range(0.1f, 0.925f), null);
			tmpThings.Clear();
			tmpThings.AddRange(intVec.GetThingList(__instance.Map));
			for (int num = 0; num < tmpThings.Count; num++)
			{
				int num2 = ((tmpThings[num] is Corpse) ? new IntRange(5, 10).RandomInRange : new IntRange(35, 70).RandomInRange);
				Pawn pawn = tmpThings[num] as Pawn;
				BattleLogEntry_DamageTaken battleLogEntry_DamageTaken = null;
				if (pawn != null)
				{
					battleLogEntry_DamageTaken = new BattleLogEntry_DamageTaken(pawn, RulePackDefOf.DamageEvent_PowerBeam, __instance.instigator as Pawn);
					Find.BattleLog.Add(battleLogEntry_DamageTaken);
				}
				tmpThings[num].TakeDamage(new DamageInfo(DamageDefOf.Flame, (float)num2, 0f, -1f, __instance.instigator, (BodyPartRecord)null, __instance.weaponDef, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true)).AssociateWithLog(battleLogEntry_DamageTaken);
			}
			tmpThings.Clear();
		}
		else
		{
			SK_Utility.DamageRoof(intVec, __instance.Map, 410);
		}
		return false;
	}
}


