using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public static class SK_Motes
{
	public static void ThrowSmoke(Vector3 loc, float size, FleckDef fleckDef, Map map)
	{
		if (loc.ShouldSpawnMotesAt(map))
		{
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, fleckDef, Rand.Range(1.5f, 2.5f) * size);
			dataStatic.rotationRate = Rand.Range(-30f, 30f);
			dataStatic.velocityAngle = Rand.Range(30, 40);
			dataStatic.velocitySpeed = Rand.Range(0.5f, 0.7f);
			map.flecks.CreateFleck(dataStatic);
		}
	}

	public static void ThrowSmokeBlack(Vector3 loc, float size, Map map, int smokespeeddelay)
	{
		if (Find.TickManager.TicksGame % smokespeeddelay == 0)
		{
			ThrowSmoke(loc, size, FleckDefOfLocal.SmokeBlack, map);
		}
	}

	public static void ThrowSmokeWhite(Vector3 loc, float size, Map map, int smokespeeddelay)
	{
		if (Find.TickManager.TicksGame % smokespeeddelay == 0)
		{
			ThrowSmoke(loc, size, FleckDefOfLocal.SmokeWhite, map);
		}
	}

	public static void ThrowSmokeTrail(Vector3 loc, float size, Map map)
	{
		if (Find.TickManager.TicksGame % 20 == 0)
		{
			ThrowSmoke(loc, size, FleckDefOfLocal.SmokeWhite, map);
		}
	}

	public static void ThrowSmokeBlackTrail(Vector3 loc, float size, Map map)
	{
		if (Find.TickManager.TicksGame % 20 == 0)
		{
			ThrowSmoke(loc, size, FleckDefOfLocal.SmokeBlack, map);
		}
	}

	public static void ThrowSmokeBlack_Signal(Vector3 loc, float size, Map map)
	{
		if (Find.TickManager.TicksGame % 20 == 0 && Find.TickManager.TicksGame % (1f.SecondsToTicks() * 7) < 1f.SecondsToTicks())
		{
			ThrowSmoke(loc, size, FleckDefOfLocal.SmokeBlack_Signal, map);
		}
	}
}


