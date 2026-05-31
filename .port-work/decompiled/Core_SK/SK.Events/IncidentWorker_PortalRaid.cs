using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_PortalRaid : IncidentWorker_RaidEnemy
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		int value = Rand.Int;
		Map map = (Map)parms.target;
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
		if (list == null || (list != null && list.Count == 0))
		{
			Log.Error("Got no pawns spawning raid from parms " + parms);
			return false;
		}
		CellFinder.TryFindRandomCellNear(map.Center, map, 70, validator, out var result, 300);
		TargetInfo targetInfo = new TargetInfo(result, map);
		FleckMaker.ThrowHeatGlow(targetInfo.Cell, map, 5f);
		FleckMaker.ThrowHeatGlow(targetInfo.Cell, map, 5f);
		Vector3 c = targetInfo.Cell.ToVector3Shifted();
		FleckMaker.ThrowFireGlow(c, map, 5f);
		FleckMaker.ThrowFireGlow(c, map, 5f);
		FleckMaker.ThrowMetaPuffs(targetInfo);
		FleckMaker.ThrowMetaPuffs(targetInfo);
		Building_Portal obj = (Building_Portal)ThingMaker.MakeThing(ThingDefOfLocal.RaidPortal);
		GenSpawn.Spawn(obj, targetInfo.Cell, map);
		obj.list = list;
		obj.parms = parms;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Points = " + parms.points.ToString("F0"));
		foreach (Pawn item in list)
		{
			string text = ((item.equipment == null || item.equipment.Primary == null) ? "unarmed" : item.equipment.Primary.LabelCap);
			stringBuilder.AppendLine(item.KindLabel + " - " + text);
		}
		TaggedString letterLabel = GetLetterLabel(parms);
		TaggedString letterText = GetLetterText(parms, list);
		PawnRelationUtility.Notify_PawnsSeenByPlayer_Letter(list, ref letterLabel, ref letterText, GetRelatedPawnsInfoLetterText(parms), informEvenIfSeenBefore: true);
		Find.LetterStack.ReceiveLetter(letterLabel, letterText, GetLetterDef(), targetInfo, parms.faction, null, null, stringBuilder.ToString());
		Find.TickManager.slower.SignalForceNormalSpeedShort();
		Find.StoryWatcher.statsRecord.numRaidsEnemy++;
		return true;
		bool validator(IntVec3 intVec)
		{
			if (map.reachability.CanReachColony(intVec) && intVec.Standable(map))
			{
				return CellRect.CenteredOn(intVec, 1).All((IntVec3 x) => x.GetThingList(map).All((Thing y) => !y.def.IsEdifice()));
			}
			return false;
		}
	}

	protected override string GetLetterLabel(IncidentParms parms)
	{
		return parms.raidStrategy.letterLabelEnemy;
	}

	protected override string GetLetterText(IncidentParms parms, List<Pawn> pawns)
	{
		string text = string.Format(parms.raidArrivalMode.textEnemy, parms.faction.def.pawnsPlural, parms.faction.Name);
		text += "\n\n";
		text += parms.raidStrategy.arrivalTextEnemy;
		Pawn pawn = pawns.Find((Pawn x) => x.Faction.leader == x);
		if (pawn != null)
		{
			text += "\n\n";
			text += "EnemyRaidLeaderPresent".Translate(pawn.Faction.def.pawnsPlural, pawn.LabelShort, pawn.Named("LEADER"));
		}
		return text;
	}

	protected override LetterDef GetLetterDef()
	{
		return LetterDefOf.ThreatBig;
	}

	protected override string GetRelatedPawnsInfoLetterText(IncidentParms parms)
	{
		return "LetterRelatedPawnsRaidEnemy".Translate(Faction.OfPlayer.def.pawnsPlural, parms.faction.def.pawnsPlural);
	}

	private void ChooseFaction(out Faction faction, bool forced)
	{
		Func<Faction, bool> func = (Faction fx) => forced || (float)GenDate.DaysPassed >= fx.def.earliestRaidDays;
		List<Faction> list = new List<Faction>();
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			if (allFaction.HostileTo(Faction.OfPlayer) && allFaction != Faction.OfPlayer && !allFaction.defeated && (int)allFaction.def.techLevel >= 5 && allFaction.def.humanlikeFaction && SK_Utility.HasPawnGroupMakers(allFaction) && func(allFaction))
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


