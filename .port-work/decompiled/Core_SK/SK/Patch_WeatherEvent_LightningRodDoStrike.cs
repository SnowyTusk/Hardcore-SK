using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[HarmonyPatch(typeof(WeatherEvent_LightningStrike))]
[HarmonyPatch("DoStrike")]
[StaticConstructorOnStartup]
public static class Patch_WeatherEvent_LightningRodDoStrike
{
	[HarmonyPriority(0)]
	public static bool Prefix(WeatherEvent_LightningStrike __instance, IntVec3 strikeLoc, Map map, ref Mesh boltMesh)
	{
		if (!Patch_WeatherEvent_LightningRodStrike._state_)
		{
			return true;
		}
		SoundDefOf.Thunder_OffMap.PlayOneShotOnCamera(map);
		if (!strikeLoc.IsValid)
		{
			strikeLoc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq), map);
		}
		boltMesh = LightningBoltMeshPool.RandomBoltMesh;
		if (!strikeLoc.Fogged(map))
		{
			Vector3 loc = strikeLoc.ToVector3Shifted();
			for (int num = 0; num < 4; num++)
			{
				FleckMaker.ThrowMicroSparks(loc, map);
				FleckMaker.ThrowLightningGlow(loc, map, 1.5f);
			}
		}
		SoundInfo info = SoundInfo.InMap(new TargetInfo(strikeLoc, map));
		SoundDefOf.Thunder_OnMap.PlayOneShot(info);
		return false;
	}
}


