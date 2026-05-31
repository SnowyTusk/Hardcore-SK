using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(Fire))]
[HarmonyPatch("SpawnSetup")]
public static class Patch_Fire_SpawnSetup
{
	private static ThingDef fireGlowDef = ThingDefOfLocal.FireGlow;

	[HarmonyPrepare]
	private static bool Prepare()
	{
		return false;
	}

	private static bool HasNearFireGlow(IntVec3 loc, Map map, float radius)
	{
		foreach (Thing item in GenRadial.RadialDistinctThingsAround(loc, map, radius, useCenter: true))
		{
			if (item is FireGlow && GenSight.LineOfSight(item.Position, loc, map))
			{
				return true;
			}
		}
		return false;
	}

	private static void Postfix(Fire __instance, Map map)
	{
		if (__instance.parent == null && !HasNearFireGlow(__instance.Position, map, 4f))
		{
			(GenSpawn.Spawn(fireGlowDef, __instance.Position, map) as FireGlow).SetFire(__instance);
		}
	}
}


