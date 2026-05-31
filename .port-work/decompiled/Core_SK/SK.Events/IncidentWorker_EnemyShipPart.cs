using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_EnemyShipPart : IncidentWorker_RaidEnemy
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		int value = Rand.Int;
		Map map = (Map)parms.target;
		int num = 0;
		ChooseFaction(out var faction, parms.forced);
		parms.faction = faction;
		ResolveRaidPoints(parms);
		parms.forced = true;
		if (parms.points < 1500f)
		{
			parms.points = 1500f;
		}
		parms.pawnGroupMakerSeed = value;
		parms.raidArrivalMode = PawnsArrivalModeDefOf.CenterDrop;
		ResolveRaidStrategy(parms, PawnGroupKindDefOf.Combat);
		List<Pawn> list = PawnGroupMakerUtility.GeneratePawns(IncidentParmsUtility.GetDefaultPawnGroupMakerParms(PawnGroupKindDefOf.Combat, parms), warnOnZeroResults: false).ToList();
		List<TargetInfo> list2 = new List<TargetInfo>();
		if (list == null || (list != null && list.Count == 0))
		{
			Log.Error("Got no pawns spawning raid from parms " + parms);
			return false;
		}
		int num2 = 12;
		int num3 = (int)Mathf.Ceil(list.Count / num2);
		if (num3 < 1)
		{
			num3 = 1;
		}
		for (int i = 0; i < num3; i++)
		{
			IntVec3 intVec = ChooseSpawnPlace(map);
			if (!intVec.IsValid)
			{
				return false;
			}
			EnemyShipIncoming enemyShipIncoming = (EnemyShipIncoming)ThingMaker.MakeThing(ThingDefOfLocal.EnemyShipIncoming);
			GenSpawn.Spawn(enemyShipIncoming, intVec, map);
			List<Pawn> list3 = new List<Pawn>();
			for (int j = 0; j < num2; j++)
			{
				if (list.Count <= 0)
				{
					break;
				}
				if (j >= list.Count)
				{
					break;
				}
				Pawn pawn = list[j];
				if (pawn != null)
				{
					list3.Add(pawn);
				}
			}
			for (int k = 0; k < list3.Count; k++)
			{
				Pawn pawn2 = list3[k];
				if (list.Count <= 0 || pawn2 == null)
				{
					break;
				}
				if (pawn2 != null && list.Contains(pawn2))
				{
					list.Remove(pawn2);
				}
			}
			enemyShipIncoming.teamlist = list3;
			enemyShipIncoming.parms = parms;
			num++;
			list2.Add(new TargetInfo(intVec, map));
			if (list.Count <= 0)
			{
				break;
			}
		}
		bool num4 = num > 0;
		if (num4)
		{
			SendStandardLetter(parms, list2);
			Find.StoryWatcher.statsRecord.numRaidsEnemy++;
		}
		return num4;
	}

	private IntVec3 ChooseSpawnPlace(Map map)
	{
		IntVec3 result = default(IntVec3);
		if (!CellFinderLoose.TryFindSkyfallerCell(ThingDefOfLocal.EnemyShipIncoming, map, TerrainAffordanceDefOf.Walkable, out result, 14, default(IntVec3), -1, false, true, true, true, true, false, (Predicate<IntVec3>)null))
		{
			return IntVec3.Invalid;
		}
		return result;
	}

	private void ChooseFaction(out Faction faction, bool forced)
	{
		Func<Faction, bool> func = (Faction fx) => forced || (float)GenDate.DaysPassed >= fx.def.earliestRaidDays;
		List<Faction> list = new List<Faction>();
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			if (allFaction.HostileTo(Faction.OfPlayer) && allFaction != Faction.OfPlayer && !allFaction.defeated && (int)allFaction.def.techLevel >= 4 && allFaction.def.humanlikeFaction && SK_Utility.HasPawnGroupMakers(allFaction) && func(allFaction))
			{
				list.Add(allFaction);
			}
		}
		if (list.Count > 0)
		{
			faction = list.RandomElement();
		}
		else
		{
			faction = Find.FactionManager.FirstFactionOfDef(FactionDefOfLocal.Predators);
		}
	}
}


