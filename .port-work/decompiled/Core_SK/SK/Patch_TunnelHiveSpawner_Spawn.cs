using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(TunnelHiveSpawner))]
[HarmonyPatch("Spawn")]
public class Patch_TunnelHiveSpawner_Spawn
{
	public static int minDamageToBuilding = 150;

	public static int maxDamageToBuilding = 250;

	public static IntVec3 ClearPlaceForHive(IntVec3 loc, Map map)
	{
		List<Thing> thingList = loc.GetThingList(map);
		for (int i = 0; i < thingList.Count; i++)
		{
			if (!(thingList[i] is Pawn) && !(thingList[i] is Hive) && !(thingList[i] is TunnelHiveSpawner) && thingList[i].def.category == ThingCategory.Building)
			{
				thingList[i].HitPoints -= Rand.Range(minDamageToBuilding, maxDamageToBuilding);
				if (thingList[i].HitPoints <= 0)
				{
					thingList[i].Destroy(DestroyMode.KillFinalize);
				}
			}
		}
		for (int j = 0; j < 100; j++)
		{
			IntVec3 intVec = loc + GenRadial.RadialPattern[j];
			List<Thing> thingList2 = intVec.GetThingList(map);
			bool flag = true;
			foreach (Thing item in thingList2)
			{
				if (item is Hive || item is TunnelHiveSpawner || item.def.category == ThingCategory.Building || item.def.passability == Traversability.Impassable)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return intVec;
			}
		}
		return loc;
	}

	public static void Prefix(Map map, ref IntVec3 loc)
	{
		loc = ClearPlaceForHive(loc, map);
	}
}


