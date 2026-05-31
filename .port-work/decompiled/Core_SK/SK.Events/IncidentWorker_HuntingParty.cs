using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

internal class IncidentWorker_HuntingParty : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		Map map = (Map)parms.target;
		bool flag = map.mapTemperature.SeasonAcceptableFor(ThingDefOf.Human);
		if (!flag && Controller.Settings.makeIncidentDesperate)
		{
			flag = true;
		}
		IntVec3 cell;
		return !map.GameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout) && flag && TryFindEntryCell(map, out cell) && FindHuntPrey(map) != null;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindEntryCell(map, out var cell))
		{
			return false;
		}
		Faction faction = Find.FactionManager.RandomNonHostileFaction(allowHidden: false, allowDefeated: false, allowNonHumanlike: false);
		List<Pawn> list = new List<Pawn>();
		int num = new Random().Next(3, 7);
		PawnKindDef pawnKindDef = DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef p) => p.defaultFactionDef == faction.def && p.isFighter && p != null && p.weaponMoney.min > 700f)?.InRandomOrder()?.FirstOrDefault();
		if (pawnKindDef == null)
		{
			pawnKindDef = PawnKindDefOf.Drifter;
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			Pawn item = PawnGenerator.GeneratePawn(pawnKindDef, faction);
			list.Add(item);
		}
		foreach (Pawn item2 in list)
		{
			GenSpawn.Spawn(item2, cell, map);
			item2.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOfLocal.HuntAndLeave, new LocalTargetInfo(FindHuntPrey(map))), JobTag.Misc);
		}
		Find.LetterStack.ReceiveLetter("HPLabel".Translate(), "HP".Translate(faction), LetterDefOf.NeutralEvent, new LookTargets(cell, map));
		return true;
	}

	private Thing FindHuntPrey(Map map)
	{
		List<Pawn> list = map.mapPawns.AllPawns.ToList();
		list.RemoveAll(delegate(Pawn t)
		{
			if (t.Faction == null && !((double)t.RaceProps.manhunterOnDamageChance > 0.3) && !t.IsWildMan() && !TooLargeHerd(t, map))
			{
				RaceProperties raceProps = t.RaceProps;
				if (raceProps == null)
				{
					return false;
				}
				return raceProps.executionRange > 3;
			}
			return true;
		});
		if (list.Count <= 0 && Controller.Settings.makeIncidentDesperate)
		{
			list.Add(SK_Utility.FastGeneratedAnimal(map));
		}
		return list.RandomElement();
	}

	private bool TooLargeHerd(Pawn prey, Map map)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(prey.Position, 5f, useCenter: false))
		{
			if (item.InBounds(map) && item.GetThingList(map).Any((Thing p) => p is Pawn && (p as Pawn).kindDef == prey.kindDef) && 1 > 2)
			{
				return true;
			}
		}
		return false;
	}

	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return CellFinder.TryFindRandomEdgeCellWith((IntVec3 c) => map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Ignore, out cell);
	}
}


