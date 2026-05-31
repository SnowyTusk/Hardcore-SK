using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

internal static class OrbitalStrikeHelper
{
	internal static IntVec3 TargetFinder(Map map, Faction enemyFaction)
	{
		IntVec3 result = IntVec3.Invalid;
		bool flag = Rand.Value < 0.3f;
		if (!flag && map.listerBuildings.allBuildingsColonistCombatTargets.Count > 0)
		{
			CellFinder.TryFindRandomCellNear(((IEnumerable<Building>)map.listerBuildings.allBuildingsColonistCombatTargets).RandomElement().Position, map, 3, (IntVec3 sq) => sq.Standable(map) && !Radar.FoundFriendlyPawns(enemyFaction, sq, map, 30f), out result, 999);
		}
		else if ((!result.IsValid || flag) && map.listerBuildings.allBuildingsColonist.Count > 0)
		{
			CellFinder.TryFindRandomCellNear(map.listerBuildings.allBuildingsColonist.RandomElement().Position, map, 3, (IntVec3 sq) => sq.Standable(map) && !Radar.FoundFriendlyPawns(enemyFaction, sq, map, 30f), out result, 999);
		}
		else
		{
			IEnumerable<Pawn> source = map.mapPawns.AllPawns.Where((Pawn p) => p.Faction != null && p.Faction.IsPlayer);
			if (source.Count() > 0)
			{
				result = source.RandomElement().Position;
			}
		}
		return result + new IntVec3(Rand.Range(-3, 3), 0, Rand.Range(-3, 3));
	}

	internal static bool OrbitalDefenceDisabled(IncidentParms parms)
	{
		bool result = !((Map)parms.target).listerBuildings.ColonistsHaveBuilding((Thing thing) => thing.TryGetComp<CompShield>() != null && thing.TryGetComp<CompPowerTrader>().PowerOn);
		if (Rand.Value > 0.75f)
		{
			result = true;
		}
		return result;
	}

	internal static bool OrbitalDefenceDisabled(Map map)
	{
		bool result = !map.listerBuildings.ColonistsHaveBuilding((Thing thing) => thing.TryGetComp<CompShield>() != null && thing.TryGetComp<CompPowerTrader>().PowerOn);
		if (Rand.Value > 0.75f)
		{
			result = true;
		}
		return result;
	}
}


