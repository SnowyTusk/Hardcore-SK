using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(IncidentWorker_ShipChunkDrop), "SpawnChunk")]
public static class Patch_IncidentWorker_ShipChunkDrop_SpawnChunk
{
	private static bool Prefix(IntVec3 pos, Map map)
	{
		if (Rand.Value < 0.35f)
		{
			SkyfallerMaker.SpawnSkyfaller(ThingDefOfLocal.ShipChunkIncomingFlame, ThingDefOf.ShipChunk, pos, map);
		}
		else
		{
			SkyfallerMaker.SpawnSkyfaller(ThingDefOf.ShipChunkIncoming, ThingDefOf.ShipChunk, pos, map);
		}
		return false;
	}
}


