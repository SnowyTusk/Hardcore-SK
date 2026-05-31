using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_Infestation : IncidentWorker
{
	private float CalcHiveCount
	{
		get
		{
			if (def.HasModExtension<InfestationExtension>())
			{
				return def.GetModExtension<InfestationExtension>().hivePointMultiplier;
			}
			return 500f;
		}
	}

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		IntVec3 cell;
		if (base.CanFireNowSub(parms) && HiveUtility.TotalSpawnedHivesCount(map) < 30)
		{
			return InfestationCellFinder.TryFindCell(out cell, map);
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		int hiveCount = Mathf.Max(GenMath.RoundRandom(parms.points / CalcHiveCount), 1);
		Thing thing = SpawnTunnels(hiveCount, map);
		SendStandardLetter(parms, thing);
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		return true;
	}

	private Thing SpawnTunnels(int hiveCount, Map map)
	{
		if (!InfestationCellFinder.TryFindCell(out var cell, map))
		{
			return null;
		}
		Thing thing = GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOf.TunnelHiveSpawner), cell, map, WipeMode.FullRefund);
		for (int i = 0; i < hiveCount - 1; i++)
		{
			cell = CompSpawnerHives.FindChildHiveLocation(thing.Position, map, ThingDefOf.Hive, ThingDefOf.Hive.GetCompProperties<CompProperties_SpawnerHives>(), ignoreRoofedRequirement: false, allowUnreachable: true);
			if (cell.IsValid)
			{
				thing = GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOf.TunnelHiveSpawner), cell, map, WipeMode.FullRefund);
			}
		}
		return thing;
	}
}


