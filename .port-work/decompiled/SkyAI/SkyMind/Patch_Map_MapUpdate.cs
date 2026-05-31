using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(Map))]
[HarmonyPatch("MapUpdate")]
public class Patch_Map_MapUpdate
{
	private static void Postfix(ref Map __instance)
	{
		if (!WorldRendererUtility.WorldRendered && Find.CurrentMap == __instance)
		{
			SquadAttackGridDebug.DebugDrawAllOnMap(__instance);
		}
	}
}

