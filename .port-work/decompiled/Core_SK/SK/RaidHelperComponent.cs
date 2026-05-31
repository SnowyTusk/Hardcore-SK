using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using SK.Events;
using UnityEngine;
using Verse;

namespace SK;

public class RaidHelperComponent : MapComponent
{
	public enum FrenzyStage
	{
		Light,
		Heavy,
		Doubled,
		Cloned,
		Calm
	}

	private int lastraidtick;

	public int cacheNumRaidsEnemy;

	public float stmulti;

	public float stmdays;

	public float daysToAttackRnd;

	public float daysToAttack;

	public bool daysToAttackCheck;

	public bool executed;

	public Dictionary<FactionDef, float> factionRecord = new Dictionary<FactionDef, float>();

	public float internaldelay;

	public float bombardamentdelay;

	public float raidassistancedelay;

	public float storytellerfrenzydelay;

	public bool zeonpassed;

	public float stagelenght;

	public IncidentDef previousinc;

	public bool onlyInsectoidFaction;

	public bool disabledRaidHelper;

	private ProjectSettings c = Controller.Settings;

	private FactionDef[] exceptionalFactionDefs = new FactionDef[3]
	{
		FactionDefOf.Mechanoid,
		FactionDefOfLocal.Insectoid,
		FactionDefOfLocal.Insect
	};

	private IncidentCategoryDef[] AvailableIncindentCatArray = new IncidentCategoryDef[4]
	{
		IncidentCategoryDefOf.ThreatBig,
		IncidentCategoryDefOf.ThreatSmall,
		IncidentCategoryDefOf.DiseaseHuman,
		IncidentCategoryDefOf.DeepDrillInfestation
	};

	public FrenzyStage stage;

	private bool FrenzyActive => map.listerBuildings.allBuildingsColonist.Where(delegate(Building s)
	{
		if (s.Faction != null && s.Faction.IsPlayer)
		{
			if (!SOS2Compatibility.isActive && Controller.Settings.shipOrStargateFrenzy)
			{
				BuildingProperties building = s.def.building;
				if (building != null && building.shipPart)
				{
					return true;
				}
			}
			return s is Building_Stargate;
		}
		return false;
	}).Any();

	private bool rndfrenzyconditionactive => map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.StorytellerFrenzyRandom);

	public float daysToAttackRndDelay
	{
		get
		{
			if (daysToAttackRnd + c.RaidDaysDelay < 1f)
			{
				return 1f;
			}
			return daysToAttackRnd + c.RaidDaysDelay;
		}
	}

	public float daysSinceEnemyRaid => (float)(Find.TickManager.TicksGame - lastraidtick) / 60000f;

	public float GetFrenzyDelay => stage switch
	{
		FrenzyStage.Calm => Rand.RangeInclusive(300, 500), 
		FrenzyStage.Light => Rand.RangeInclusive(100, 200), 
		FrenzyStage.Heavy => Rand.RangeInclusive(50, 90), 
		FrenzyStage.Cloned => Rand.RangeInclusive(160, 350), 
		FrenzyStage.Doubled => Rand.RangeInclusive(190, 380), 
		_ => Rand.RangeInclusive(100, 200), 
	};

	public RaidHelperComponent(Map map)
		: base(map)
	{
	}

	public override void FinalizeInit()
	{
		base.FinalizeInit();
		internaldelay = 15f;
		bombardamentdelay = 0f;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref daysToAttack, "daysToAttack", 1f, forceSave: true);
		Scribe_Values.Look(ref daysToAttackRnd, "daysToAttackRnd", 1f, forceSave: true);
		Scribe_Values.Look(ref lastraidtick, "lastraidtick", Find.TickManager.TicksGame, forceSave: true);
		Scribe_Values.Look(ref cacheNumRaidsEnemy, "cacheNumRaidsEnemy", Find.StoryWatcher.statsRecord.numRaidsEnemy, forceSave: true);
		Scribe_Values.Look(ref executed, "executed", defaultValue: true, forceSave: true);
		Scribe_Values.Look(ref daysToAttackCheck, "daysToAttackCheck", defaultValue: true, forceSave: true);
		Scribe_Values.Look(ref internaldelay, "internaldelay", 1f, forceSave: true);
		Scribe_Values.Look(ref bombardamentdelay, "bombardamentdelay", 1f, forceSave: true);
		Scribe_Values.Look(ref raidassistancedelay, "raidassistancedelay", 1f, forceSave: true);
		Scribe_Collections.Look(ref factionRecord, "factionRecord", LookMode.Def, LookMode.Value);
		Scribe_Values.Look(ref storytellerfrenzydelay, "storytellerfrenzydelay", 1f, forceSave: true);
		Scribe_Values.Look(ref zeonpassed, "zeonpassed", defaultValue: false, forceSave: true);
		Scribe_Values.Look(ref stagelenght, "stagelenght", 1f, forceSave: true);
	}

	public void ResolveStorytellerMultipliers()
	{
		switch (Find.Storyteller.def.defName)
		{
		case "Cassandra":
			stmulti = 0.7f;
			stmdays = 5f;
			break;
		case "Phoebe":
			stmulti = 0.5f;
			stmdays = 2f;
			break;
		case "Randy":
			stmulti = 0.8f;
			stmdays = 6f;
			break;
		case "Kara":
			stmulti = 1f;
			stmdays = 8f;
			break;
		case "Rey":
			stmulti = 0.9f;
			stmdays = 7f;
			break;
		case "PrototypePZ":
			stmulti = 1.1f;
			stmdays = 9f;
			break;
		default:
			stmulti = 1f;
			stmdays = 6f;
			break;
		}
	}

	protected bool FactionCanBeGroupSource(Faction f, Map map)
	{
		if (f.HostileTo(Faction.OfPlayer) && (float)GenDate.DaysPassed >= f.def.earliestRaidDays)
		{
			_ = f.def.allowedArrivalTemperatureRange;
			if (f.def.allowedArrivalTemperatureRange.Includes(map.mapTemperature.OutdoorTemp))
			{
				return f.def.allowedArrivalTemperatureRange.Includes(map.mapTemperature.SeasonalTemp);
			}
			return false;
		}
		return false;
	}

	public bool HasPawnGroupMakers(Faction f, float raidpoints)
	{
		if (f.def.pawnGroupMakers == null)
		{
			return false;
		}
		if (f.def.pawnGroupMakers.Any((PawnGroupMaker x) => x.kindDef == PawnGroupKindDefOf.Combat) && raidpoints >= f.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat))
		{
			return true;
		}
		return false;
	}

	public Faction ResolveFaction(Map map, float raidpoints)
	{
		if (onlyInsectoidFaction)
		{
			return FactionUtility.DefaultFactionFrom(FactionDefOfLocal.Insectoid);
		}
		if (!Find.FactionManager.AllFactions.Where((Faction f) => !f.IsPlayer && !f.defeated && FactionCanBeGroupSource(f, map) && HasPawnGroupMakers(f, raidpoints) && FreeToRaid(f)).TryRandomElementByWeight((Faction f) => f.def.RaidCommonalityFromPoints(raidpoints), out var result))
		{
			return null;
		}
		return result;
	}

	public bool FreeToRaid(Faction f)
	{
		if (factionRecord != null && factionRecord.ContainsKey(f.def))
		{
			return false;
		}
		return true;
	}

	public void CheckFactions(Map map, float raidpoints)
	{
		foreach (Faction item in Find.FactionManager.AllFactions.Where((Faction f) => !f.IsPlayer && !f.defeated && FactionCanBeGroupSource(f, map) && HasPawnGroupMakers(f, raidpoints) && FreeToRaid(f)))
		{
			Log.Message("Faction: " + item.ToString() + " RaidCommonality: " + item.def.RaidCommonalityFromPoints(raidpoints));
		}
	}

	public PawnsArrivalModeDef ResolveRaidArrivalMode(IncidentParms parms, float colonywealth)
	{
		float num = c.DefaultRaidLandingChance + colonywealth / 1000000f;
		if ((int)parms.faction.def.techLevel >= 5 && Rand.Value < ((num > c.MaxRaidLandingChance) ? c.MaxRaidLandingChance : num))
		{
			return PawnsArrivalModeDefOf.CenterDrop;
		}
		return PawnsArrivalModeDefOf.EdgeWalkIn;
	}

	public void ResolveRaid(out Faction faction)
	{
		faction = null;
		if (!(daysSinceEnemyRaid >= daysToAttackRndDelay) || executed)
		{
			return;
		}
		Map map = Find.Maps.Where((Map x) => x.IsPlayerHome).RandomElement();
		float wealthTotal = map.wealthWatcher.WealthTotal;
		int value = Rand.Int;
		IncidentParms incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
		incidentParms.forced = true;
		incidentParms.target = map;
		float num = StorytellerUtility.DefaultThreatPointsNow(incidentParms.target);
		incidentParms.points = ((num < 50f) ? 50f : num);
		incidentParms.pawnGroupMakerSeed = value;
		Faction faction2 = ResolveFaction(map, incidentParms.points);
		if (faction2 == null || Radar.FindColonistPawnsCount(map) < 3)
		{
			return;
		}
		incidentParms.faction = faction2;
		incidentParms.raidArrivalMode = ResolveRaidArrivalMode(incidentParms, wealthTotal);
		if (incidentParms.raidStrategy == RaidStrategyDefOfLocal.Siege && !faction2.def.canSiege)
		{
			incidentParms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
		}
		if (incidentParms.points > 1600f && Rand.Value < c.RaidDoubleChance)
		{
			int num2 = 2;
			for (int num3 = 0; num3 < num2; num3++)
			{
				incidentParms.points = num / (float)num2;
				QueuedIncident qi = new QueuedIncident(new FiringIncident(IncidentDefOf.RaidEnemy, null, incidentParms), Find.TickManager.TicksGame + num2 * 300);
				Find.Storyteller.incidentQueue.Add(qi);
			}
		}
		else
		{
			QueuedIncident qi2 = new QueuedIncident(new FiringIncident(IncidentDefOf.RaidEnemy, null, incidentParms), Find.TickManager.TicksGame + 100);
			Find.Storyteller.incidentQueue.Add(qi2);
		}
		Find.StoryWatcher.statsRecord.numRaidsEnemy++;
		daysToAttackCheck = true;
		executed = true;
		faction = incidentParms.faction;
	}

	public Faction FindEnemyFactionOnMap(Map map)
	{
		return null;
	}

	public void ExecAssistance(Faction faction)
	{
		float assistantRaidPointsMultiplier = c.AssistantRaidPointsMultiplier;
		List<int> list = new List<int> { 0, 1, 2, 3, 4, 5, 6 };
		list.Remove(0);
		if ((int)faction.def.techLevel < 4)
		{
			list.Remove(1);
		}
		if (!faction.def.canSiege)
		{
			list.Remove(3);
		}
		if (!(bombardamentdelay <= 0f) || !SK_Utility.ApproveOribalStrike(map, forced: false, 0.8f) || !OrbitalStrikeHelper.OrbitalDefenceDisabled(map))
		{
			list.Remove(5);
			list.Remove(6);
		}
		int num = list.RandomElement();
		string text = null;
		float num2 = -1f;
		RaidStrategyDef raidStrategyDef = null;
		PawnsArrivalModeDef pawnsArrivalModeDef = null;
		switch (num)
		{
		case 0:
		{
			int value4 = Rand.Int;
			IncidentDef enemyShip = IncidentDefOfLocal.EnemyShip;
			IncidentParms incidentParms5 = new IncidentParms();
			incidentParms5.target = map;
			incidentParms5.forced = true;
			incidentParms5.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms5.target);
			incidentParms5.faction = faction;
			incidentParms5.pawnGroupMakerSeed = value4;
			enemyShip.Worker.TryExecute(incidentParms5);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.7f, c.AverageAssistDelay * 1.3f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Enemy ship";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms5.raidStrategy;
			pawnsArrivalModeDef = incidentParms5.raidArrivalMode;
			break;
		}
		case 1:
		{
			int value6 = Rand.Int;
			IncidentDef raidEnemy5 = IncidentDefOf.RaidEnemy;
			IncidentParms incidentParms7 = new IncidentParms();
			incidentParms7.target = map;
			incidentParms7.forced = true;
			incidentParms7.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms7.target);
			incidentParms7.faction = faction;
			incidentParms7.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
			incidentParms7.raidArrivalMode = PawnsArrivalModeDefOf.CenterDrop;
			incidentParms7.pawnGroupMakerSeed = value6;
			raidEnemy5.Worker.TryExecute(incidentParms7);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.6f, c.AverageAssistDelay * 1.1f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Landing center drop";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms7.raidStrategy;
			pawnsArrivalModeDef = incidentParms7.raidArrivalMode;
			break;
		}
		case 2:
		{
			int value5 = Rand.Int;
			IncidentDef raidEnemy4 = IncidentDefOf.RaidEnemy;
			IncidentParms incidentParms6 = new IncidentParms();
			incidentParms6.target = map;
			incidentParms6.forced = true;
			incidentParms6.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms6.target);
			incidentParms6.faction = faction;
			incidentParms6.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
			incidentParms6.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
			incidentParms6.pawnGroupMakerSeed = value5;
			raidEnemy4.Worker.TryExecute(incidentParms6);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.4f, c.AverageAssistDelay * 0.8f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Raid Enemy EdgeWalkIn";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms6.raidStrategy;
			pawnsArrivalModeDef = incidentParms6.raidArrivalMode;
			break;
		}
		case 3:
		{
			int value3 = Rand.Int;
			IncidentDef raidEnemy3 = IncidentDefOf.RaidEnemy;
			IncidentParms incidentParms4 = new IncidentParms();
			incidentParms4.target = map;
			incidentParms4.forced = true;
			incidentParms4.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms4.target);
			incidentParms4.faction = faction;
			incidentParms4.raidStrategy = RaidStrategyDefOfLocal.Siege;
			incidentParms4.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
			incidentParms4.pawnGroupMakerSeed = value3;
			raidEnemy3.Worker.TryExecute(incidentParms4);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.8f, c.AverageAssistDelay * 1.2f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Raid Enemy Siege";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms4.raidStrategy;
			pawnsArrivalModeDef = incidentParms4.raidArrivalMode;
			break;
		}
		case 4:
		{
			int value2 = Rand.Int;
			IncidentDef raidEnemy2 = IncidentDefOf.RaidEnemy;
			IncidentParms incidentParms3 = new IncidentParms();
			incidentParms3.target = map;
			incidentParms3.forced = true;
			incidentParms3.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms3.target);
			incidentParms3.faction = faction;
			incidentParms3.raidStrategy = RaidStrategyDefOfLocal.ImmediateAttackSappers;
			incidentParms3.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
			incidentParms3.pawnGroupMakerSeed = value2;
			raidEnemy2.Worker.TryExecute(incidentParms3);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.8f, c.AverageAssistDelay * 1.2f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Raid Enemy Sappers";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms3.raidStrategy;
			pawnsArrivalModeDef = incidentParms3.raidArrivalMode;
			break;
		}
		case 5:
			if (c.EnableBombardament && SK_Utility.ApproveOribalStrike(map, forced: false, 0.5f))
			{
				IncidentDef bombardmentIncident = IncidentDefOfLocal.BombardmentIncident;
				IncidentParms incidentParms8 = new IncidentParms
				{
					target = map,
					forced = true
				};
				bombardmentIncident.Worker.TryExecute(incidentParms8);
				text = "Bombardment";
				num2 = raidassistancedelay;
				raidStrategyDef = incidentParms8.raidStrategy;
				pawnsArrivalModeDef = incidentParms8.raidArrivalMode;
				if ((double)Rand.Value > 0.9)
				{
					raidassistancedelay = 30f;
				}
				else
				{
					raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.7f, c.AverageAssistDelay * 1.3f);
				}
				bombardamentdelay = Rand.RangeInclusive(3500, 5500);
			}
			break;
		case 6:
			if (c.EnablePowerBeamStrike && SK_Utility.ApproveOribalStrike(map, forced: false, 0.5f))
			{
				IncidentDef powerBeamStrikeIncident = IncidentDefOfLocal.PowerBeamStrikeIncident;
				IncidentParms incidentParms2 = new IncidentParms
				{
					target = map,
					forced = true
				};
				powerBeamStrikeIncident.Worker.TryExecute(incidentParms2);
				if ((double)Rand.Value > 0.9)
				{
					raidassistancedelay = 30f;
				}
				else
				{
					raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.7f, c.AverageAssistDelay * 1.3f);
				}
				bombardamentdelay = Rand.RangeInclusive(4000, 6500);
				text = "PowerBeam strike";
				num2 = raidassistancedelay;
				raidStrategyDef = incidentParms2.raidStrategy;
				pawnsArrivalModeDef = incidentParms2.raidArrivalMode;
			}
			break;
		default:
		{
			int value = Rand.Int;
			IncidentDef raidEnemy = IncidentDefOf.RaidEnemy;
			IncidentParms incidentParms = new IncidentParms();
			incidentParms.target = map;
			incidentParms.forced = true;
			incidentParms.points = assistantRaidPointsMultiplier * StorytellerUtility.DefaultThreatPointsNow(incidentParms.target);
			incidentParms.faction = faction;
			incidentParms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
			incidentParms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
			incidentParms.pawnGroupMakerSeed = value;
			raidEnemy.Worker.TryExecute(incidentParms);
			raidassistancedelay = Rand.Range(c.AverageAssistDelay * 0.6f, c.AverageAssistDelay * 1.1f);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			text = "Raid Enemy EdgeWalkIn";
			num2 = raidassistancedelay;
			raidStrategyDef = incidentParms.raidStrategy;
			pawnsArrivalModeDef = incidentParms.raidArrivalMode;
			break;
		}
		}
		if (text.Length > 0)
		{
			string text2 = "";
			if (raidStrategyDef != null)
			{
				text2 = raidStrategyDef.ToString();
			}
			string text3 = "";
			if (pawnsArrivalModeDef != null)
			{
				text3 = pawnsArrivalModeDef.ToString();
			}
			Log.Message($"Raid assistant execute: {text} with delay: {num2} Strategy: {text2} ArrivalMode: {text3}");
		}
	}

	public void ResolveFrenzyEvent(out IncidentDef previousIncDef, IncidentDef forcedIncDef, bool forced = false, bool cloned = false)
	{
		Map target = Find.Maps.Where((Map x) => x.IsPlayerHome).RandomElement();
		IncidentDef result = null;
		IncidentParms parms;
		if (forcedIncDef != null)
		{
			result = forcedIncDef;
			parms = StorytellerUtility.DefaultParmsNow(forcedIncDef.category, target);
			parms.forced = true;
			parms.points = ((parms.points < 3000f) ? 3000f : StorytellerUtility.DefaultThreatPointsNow(parms.target));
		}
		else
		{
			System.Random random = new System.Random();
			parms = StorytellerUtility.DefaultParmsNow(AvailableIncindentCatArray[random.Next(AvailableIncindentCatArray.Length)], target);
			parms.target = target;
			parms.points = ((parms.points < 3000f) ? 3000f : StorytellerUtility.DefaultThreatPointsNow(parms.target));
			IEnumerable<IncidentDef> enumerable = ((!cloned) ? (from d in UsableThreatIncidents((IncidentDef x) => parms, forced)
				where parms.points >= d.minThreatPoints && d != IncidentDefOfLocal.StorytellerFrenzyEvent
				select d) : (from d in UsableThreatIncidents((IncidentDef x) => parms, forced)
				where d.gameCondition == null && d != IncidentDefOfLocal.StorytellerFrenzyEvent && parms.points >= d.minThreatPoints
				select d));
			if (enumerable.EnumerableNullOrEmpty())
			{
				enumerable = from d in UsableThreatIncidents((IncidentDef x) => parms, forced: true)
					where parms.points >= d.minThreatPoints && d != IncidentDefOfLocal.StorytellerFrenzyEvent
					select d;
			}
			if (enumerable.EnumerableNullOrEmpty())
			{
				previousIncDef = null;
				return;
			}
			enumerable.TryRandomElementByWeight((IncidentDef dc) => dc.baseChance, out result);
			if (enumerable.Contains(IncidentDefOfLocal.ZeonIncoming) && FrenzyActive && !zeonpassed && (double)Rand.Value > 0.95)
			{
				result = IncidentDefOfLocal.ZeonIncoming;
				zeonpassed = true;
			}
		}
		if (result == null)
		{
			previousIncDef = null;
			return;
		}
		previousIncDef = result;
		FiringIncident firingInc = new FiringIncident(result, null, parms);
		int num = 50;
		QueuedIncident qi = new QueuedIncident(firingInc, Find.TickManager.TicksGame + num);
		Find.Storyteller.incidentQueue.Add(qi);
	}

	private IEnumerable<IncidentDef> UsableThreatIncidents(Func<IncidentDef, IncidentParms> parmsGetter, bool forced = false)
	{
		return DefDatabase<IncidentDef>.AllDefsListForReading.Where((IncidentDef x) => AvailableIncindentCatArray.Contains(x.category) && (x.tale == null || (x.tale != null && x.tale != TaleDefOfLocal.Raid)) && x != IncidentDefOfLocal.StorytellerFrenzyEvent && x != IncidentDefOfLocal.ZeonIncoming && CanFireNowAndCheckForced(x, parmsGetter, forced) && CheckForAnomaly(x.category, x));
	}

	private bool CheckForAnomaly(IncidentCategoryDef cat, IncidentDef incident)
	{
		if (cat.canUseAnomalyChance && incident.IsAnomalyIncident && CanUseIncident(incident) && !Rand.Chance(Find.Storyteller.AnomalyIncidentChanceNow))
		{
			return false;
		}
		return true;
		bool CanUseIncident(IncidentDef incidentDef)
		{
			if (incidentDef.category == cat)
			{
				if (ModsConfig.AnomalyActive && !Find.Storyteller.difficulty.AnomalyPlaystyleDef.enableAnomalyContent && incidentDef.modContentPack != null && incidentDef.modContentPack.IsOfficialMod)
				{
					return !(ExpansionDefOf.Anomaly.linkedMod == incidentDef.modContentPack.PackageId);
				}
				return true;
			}
			return false;
		}
	}

	public static bool CanFireNowAndCheckForced(IncidentDef incidentDef, Func<IncidentDef, IncidentParms> parmsGetter, bool forced = false)
	{
		bool flag = incidentDef.Worker.CanFireNow(parmsGetter(incidentDef));
		if (!flag && forced)
		{
			return true;
		}
		return flag;
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (!map.IsPlayerHome)
		{
			return;
		}
		if (Find.TickManager.TicksGame % 60 == 0 && Find.StoryWatcher != null)
		{
			int numRaidsEnemy = Find.StoryWatcher.statsRecord.numRaidsEnemy;
			if (numRaidsEnemy != cacheNumRaidsEnemy)
			{
				cacheNumRaidsEnemy = numRaidsEnemy;
				lastraidtick = Find.TickManager.TicksGame;
			}
		}
		if (Find.TickManager.TicksGame % 250 != 0)
		{
			return;
		}
		if (bombardamentdelay > 0f)
		{
			bombardamentdelay -= 1f;
		}
		if (factionRecord == null)
		{
			factionRecord = new Dictionary<FactionDef, float>();
		}
		if (factionRecord != null && factionRecord.Count > 0)
		{
			foreach (Faction allFaction in Find.FactionManager.AllFactions)
			{
				if (factionRecord.ContainsKey(allFaction.def))
				{
					factionRecord.TryGetValue(allFaction.def, out var value);
					factionRecord.Remove(allFaction.def);
					if (value > 0f)
					{
						float value2 = value - 1f;
						factionRecord.Add(allFaction.def, value2);
					}
				}
			}
		}
		if (FrenzyActive || rndfrenzyconditionactive)
		{
			stagelenght += 1f;
			if (stagelenght <= 999f)
			{
				stage = FrenzyStage.Light;
			}
			if (stagelenght > 1702f)
			{
				System.Random random = new System.Random();
				stage = (FrenzyStage)random.Next(Enum.GetNames(typeof(FrenzyStage)).Length);
				stagelenght = 1000f;
			}
			if (!rndfrenzyconditionactive && !map.gameConditionManager.ConditionIsActive(GameConditionDefOfLocal.StorytellerFrenzy))
			{
				map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOfLocal.StorytellerFrenzy, 90000));
			}
			if (storytellerfrenzydelay <= 0f)
			{
				switch (stage)
				{
				case FrenzyStage.Light:
					ResolveFrenzyEvent(out previousinc, null);
					break;
				case FrenzyStage.Heavy:
					ResolveFrenzyEvent(out previousinc, null);
					break;
				case FrenzyStage.Doubled:
				{
					int num2 = 2;
					for (int j = 0; j < num2; j++)
					{
						ResolveFrenzyEvent(out previousinc, null, forced: true);
					}
					break;
				}
				case FrenzyStage.Cloned:
				{
					int num = 2;
					for (int i = 0; i < num; i++)
					{
						ResolveFrenzyEvent(out previousinc, previousinc, forced: true, cloned: true);
					}
					break;
				}
				default:
					ResolveFrenzyEvent(out previousinc, null);
					break;
				case FrenzyStage.Calm:
					break;
				}
				storytellerfrenzydelay = GetFrenzyDelay;
			}
			storytellerfrenzydelay -= 1f;
		}
		else
		{
			map.gameConditionManager.GetActiveCondition(GameConditionDefOfLocal.StorytellerFrenzy)?.End();
		}
		if (c.EnableRaidAssistant && GenDate.DaysPassed >= c.EnableAfterDaysPassed)
		{
			if (raidassistancedelay > 0f)
			{
				raidassistancedelay -= 1f;
			}
			if (raidassistancedelay <= 0f && map.IsPlayerHome)
			{
				Faction faction = FindEnemyFactionOnMap(map);
				if (faction != null)
				{
					if (internaldelay > 0f)
					{
						internaldelay -= 1f;
					}
					if (internaldelay <= 0f)
					{
						ExecAssistance(faction);
						internaldelay = Rand.Range(10, 40);
					}
				}
			}
		}
		if (!disabledRaidHelper && lastraidtick >= 0 && daysSinceEnemyRaid > 0f)
		{
			ResolveStorytellerMultipliers();
			if (daysToAttackCheck)
			{
				daysToAttack = c.RaidWeightDelay / (stmdays * 5f);
				daysToAttackRnd = ((FrenzyActive || rndfrenzyconditionactive) ? Mathf.Lerp(daysToAttack * 0.7f - 1f, daysToAttack * 0.7f + 2f, Rand.Value) : Mathf.Lerp(daysToAttack - c.RaidDaysVariationMin, daysToAttack + c.RaidDaysVariationMax, Rand.Value));
				daysToAttackCheck = false;
			}
			executed = false;
			ResolveRaid(out var faction2);
			if (faction2 != null && !exceptionalFactionDefs.Contains(faction2.def))
			{
				float value3 = Mathf.CeilToInt(Rand.RangeInclusive(15, 20) * 60000 / 250);
				factionRecord.Add(faction2.def, value3);
			}
		}
	}
}


