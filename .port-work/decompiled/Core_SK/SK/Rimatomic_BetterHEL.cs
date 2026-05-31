using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Rimatomics;
using SK.Events;
using Verse;

namespace SK;

[HarmonyPatch]
public static class Rimatomic_BetterHEL
{
	[HarmonyPatch(typeof(Building_HEL), "TryFindNewTarget")]
	[HarmonyPostfix]
	public static void TryFindNewTarget(Building_HEL __instance, ref LocalTargetInfo __result)
	{
		if (__result.IsValid)
		{
			return;
		}
		IEnumerable<Building_HEL> source = ((Building_EnergyWeapon)__instance).MapComp.HELS.Where((Building_HEL x) => ((Building_EnergyWeapon)x).powerComp.PowerNet == ((Building_EnergyWeapon)__instance).powerComp.PowerNet);
		foreach (Thing t in ((Thing)(object)__instance).Map.listerThings.AllThings)
		{
			if (!source.Any((Building_HEL x) => ((Building_Turret)(object)x).CurrentTarget == t) && (t is MeteorIncoming || t is RazorRainIncoming) && DubSight.LineOfSightProjectile(t.Position, t.DrawPos.ToIntVec3(), ((Thing)(object)__instance).Position, ((Thing)(object)__instance).Map, new FloatRange(((Building_EnergyWeapon)__instance).RangeMin, ((Building_EnergyWeapon)__instance).Range), 20, false))
			{
				__result = t;
				break;
			}
		}
	}
}


