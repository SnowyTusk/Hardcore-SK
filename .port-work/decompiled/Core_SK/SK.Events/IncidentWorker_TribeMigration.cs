using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace SK.Events;

public class IncidentWorker_TribeMigration : IncidentWorker_NeutralGroup
{
	private static readonly SimpleCurve PointsCurve = new SimpleCurve
	{
		new CurvePoint(45f, 0f),
		new CurvePoint(50f, 1f),
		new CurvePoint(100f, 1f),
		new CurvePoint(200f, 0.25f),
		new CurvePoint(300f, 0.1f),
		new CurvePoint(500f, 0f)
	};

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryResolveParms(parms))
		{
			return false;
		}
		if (!RCellFinder.TryFindTravelDestFrom(parms.spawnCenter, map, out var travelDest))
		{
			IntVec3 spawnCenter = parms.spawnCenter;
			Log.Warning("Failed to do traveler incident from " + spawnCenter.ToString() + ": couldn't find anywhere for the traveler to go.");
			return false;
		}
		float num = Random.Range(150, 350);
		float num2 = (from Pawn pwn in map.mapPawns.AllPawns
			where pwn.IsColonist
			select pwn).ToList().Count();
		parms.points = num2 * num;
		parms.faction = Find.FactionManager.AllFactions.Where((Faction fac) => !fac.defeated && (fac.def == FactionDefOfLocal.TribeRough || fac.def == FactionDefOfLocal.TribeCivil || fac.def == FactionDefOfLocal.NorbalTribe || fac.def == FactionDefOfLocal.Predators)).RandomElement();
		if (parms.faction == null)
		{
			return false;
		}
		List<Pawn> startingPawns = SpawnPawns(parms);
		Messages.Message("TribMigrDesc".Translate(), MessageTypeDefOf.NeutralEvent);
		LordJob_TravelAndExit lordJob = new LordJob_TravelAndExit(travelDest);
		LordMaker.MakeNewLord(parms.faction, lordJob, map, startingPawns);
		return true;
	}

	protected override void ResolveParmsPoints(IncidentParms parms)
	{
		if (!(parms.points >= 0f))
		{
			parms.points = Rand.ByCurve(PointsCurve);
		}
	}
}


