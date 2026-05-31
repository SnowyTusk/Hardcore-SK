using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(MassUtility))]
[HarmonyPatch("Capacity")]
public static class Patch_MassUtility_Capacity
{
	public static bool Prefix(ref float __result, ref Pawn p, ref StringBuilder explanation)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		if (p.def.thingClass.FullName.Equals("Vehicles.VehiclePawn"))
		{
			return true;
		}
		if (!MassUtility.CanEverCarryAnything(p))
		{
			__result = 0f;
		}
		else
		{
			float num = Mathf.Max(p.GetStatValue(StatDefOf.CarryingCapacity), StatDefOf.CarryingCapacity.defaultBaseValue * p.BodySize * Current.Game.Scenario.GetStatFactor(StatDefOf.CarryingCapacity)) * 0.5f;
			if (explanation != null)
			{
				if (explanation.Length > 0)
				{
					explanation.AppendLine();
				}
				explanation.Append("  - " + p.LabelShortCap + ": " + num.ToStringMassOffset());
			}
			__result = num;
		}
		return false;
	}
}

