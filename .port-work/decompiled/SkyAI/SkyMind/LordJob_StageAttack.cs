using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

public class LordJob_StageAttack : LordJob
{
	private Pawn commander;

	private Faction faction;

	private IntVec3 stageLoc;

	private IntRange intRange;

	private bool skipStage;

	private int raidSeed;

	public override bool GuiltyOnDowned => true;

	public LordJob_StageAttack()
	{
	}

	public LordJob_StageAttack(Pawn commander, Faction faction, IntVec3 stageLoc, IntRange intRange, bool skipStage, int raidSeed)
	{
		this.commander = commander;
		this.faction = faction;
		this.stageLoc = stageLoc;
		this.intRange = intRange;
		this.skipStage = skipStage;
		this.raidSeed = raidSeed;
	}

	public override void LordJobTick()
	{
		base.LordJobTick();
		if (Find.TickManager.TicksGame % 300 == 0 && lord != null && lord.ownedPawns.NullOrEmpty())
		{
			lord.lordManager.RemoveLord(lord);
		}
	}

	public override StateGraph CreateGraph()
	{
		StateGraph stateGraph = new StateGraph();
		LordToil lordToil = (stateGraph.StartingToil = new LordToil_Stage(stageLoc));
		LordToil_Stage lordToil_Stage = (LordToil_Stage)lordToil;
		LordToil startingToil = stateGraph.AttachSubgraph(new LordJob_AssaultColony(faction).CreateGraph()).StartingToil;
		int tickLimit = Rand.RangeSeeded(intRange.min, intRange.max, raidSeed);
		Transition transition = new Transition(lordToil_Stage, startingToil);
		transition.AddTrigger(new Trigger_TickCondition(() => skipStage || (lord.ticksInToil >= 200 && IsReady(lord, commander, stageLoc, tickLimit)), 600));
		transition.AddTrigger(new Trigger_RaidPawnsLost(0.15f));
		transition.AddPostAction(new TransitionAction_WakeAll());
		stateGraph.AddTransition(transition);
		if (commander != null && commander.Position.InBounds(Find.CurrentMap))
		{
			IntVec3 loc = commander.Position;
			LordToil_DefendPoint lordToil_DefendPoint = new LordToil_DefendPoint(loc, SkyAiCore.Settings.nonCombatActiveThreatRange);
			Transition transition2 = new Transition(lordToil_Stage, lordToil_DefendPoint);
			transition2.AddTrigger(new Trigger_TickCondition(() => SquadDefence(lord, commander, out loc), 100));
			transition2.AddPostAction(new TransitionAction_EndAllJobs());
			stateGraph.AddToil(lordToil_DefendPoint);
			stateGraph.AddTransition(transition2);
			Transition transition3 = new Transition(lordToil_DefendPoint, lordToil_Stage);
			transition3.AddTrigger(new Trigger_TickCondition(() => !SquadDefence(lord, commander, out loc), 100));
			transition3.AddPostAction(new TransitionAction_EndAllJobs());
			stateGraph.AddTransition(transition3);
		}
		_ = SkyAiCore.Settings.boostEnemyDashSpeed;
		LordToil_PanicFlee lordToil_PanicFlee = new LordToil_PanicFlee();
		lordToil_PanicFlee.useAvoidGrid = true;
		Transition transition4 = new Transition(startingToil, lordToil_PanicFlee);
		transition4.AddPreAction(new TransitionAction_Message("MessageRaidersGivenUpLeaving".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.Name)));
		transition4.AddTrigger(new Trigger_TickCondition(() => ShouldExit(lord), 600));
		stateGraph.AddToil(lordToil_PanicFlee);
		stateGraph.AddTransition(transition4, highPriority: true);
		return stateGraph;
	}

	public static bool ShouldExit(Lord lord)
	{
		if (lord != null)
		{
			Pawn pawn = lord.ownedPawns.FirstOrDefault();
			if (pawn != null && ((pawn.Faction != null && pawn.Faction.neverFlee && !pawn.Faction.def.autoFlee) || AdvancedAI.HasFobbidenFaction(pawn)))
			{
				return false;
			}
			RaidData raidData = AdvancedAI.PawnRaidData(pawn);
			if (raidData != null && raidData.raidStage == RaidData.RaidStage.fleeing)
			{
				if (SkyAiCore.Settings.debugRaidData)
				{
					Log.Message($"LordJob_StageAttack. ShouldExit. Raid stage: {raidData.raidStage}. Result true.");
				}
				return true;
			}
		}
		return false;
	}

	public static bool SquadDefence(Lord lord, Pawn commander, out IntVec3 loc)
	{
		if (lord != null && !lord.ownedPawns.NullOrEmpty())
		{
			Pawn pawn = lord.ownedPawns[0];
			if (pawn != null)
			{
				RaidData raidData = AdvancedAI.PawnRaidData(pawn);
				if (raidData != null && (raidData.raidStage == RaidData.RaidStage.gathering || raidData.raidStage == RaidData.RaidStage.start))
				{
					foreach (KeyValuePair<Lord, bool> item in raidData.squadDefence)
					{
						if (item.Key != lord)
						{
							continue;
						}
						foreach (KeyValuePair<Lord, IntVec3> item2 in raidData.squadDefencePoint)
						{
							if (item2.Key == lord)
							{
								loc = item2.Value;
								if (SkyAiCore.Settings.debugRaidData)
								{
									Log.Message($"LordJob_StageAttack. SquadDefence. Raid stage: {raidData.raidStage}. Result: {item.Value} Loc: {loc}");
								}
								return item.Value;
							}
						}
					}
				}
			}
		}
		loc = commander.Position;
		if (SkyAiCore.Settings.debugRaidData)
		{
			Log.Message($"LordJob_StageAttack. SquadDefence. Result: false. Loc: {commander.Position}");
		}
		return false;
	}

	public static bool IsReady(Lord lord, Pawn commander, IntVec3 spot, int tickLimit)
	{
		bool flag = false;
		if (!AdvancedAI.IsValidLoc(spot))
		{
			flag = true;
			if (SkyAiCore.Settings.debugRaidData)
			{
				Log.Message($"{commander} {commander.Position}: LordJob_StageAttack. stageLoc is Invalid. Stage skipped. IsReady. result: {flag}");
			}
			return flag;
		}
		if (commander != null && AdvancedAI.IsActivePawn(commander))
		{
			SquadData squadData = AdvancedAI_SquadUtility.PawnSquadData(commander);
			if (commander.GetComp<CompLeaderRole>() != null)
			{
				if (!squadData.isReserved)
				{
					flag = squadData.isReady;
				}
				if (SkyAiCore.Settings.debugRaidData)
				{
					Log.Message($"{commander} {commander.Position}: LordJob_StageAttack. leader' squad is squadIsReserved: {squadData.isReserved} IsReady. result: {flag}");
				}
			}
			if (commander.GetComp<CompSquadCommanderRole>() != null)
			{
				if (!squadData.isReserved)
				{
					flag = squadData.isReady;
				}
				if (SkyAiCore.Settings.debugRaidData)
				{
					Log.Message($"{commander} {commander.Position}: LordJob_StageAttack. squad commander is squadIsReserved: {squadData.isReserved} IsReady. result: {flag}");
				}
			}
		}
		else
		{
			if (SkyAiCore.Settings.debugRaidData)
			{
				Log.Message("LordJob_StageAttack. IsReady. Commander null or not active. Result: true.");
			}
			flag = true;
		}
		if (lord != null && flag)
		{
			Pawn pawn = lord.ownedPawns.FirstOrDefault();
			if (pawn != null)
			{
				RaidData raidData = AdvancedAI.PawnRaidData(pawn);
				if (raidData != null && raidData.raidStage != RaidData.RaidStage.attack)
				{
					AdvancedAI_SquadUtility.UpdateStageForSiegeAI(commander ?? pawn);
					raidData.raidStage = RaidData.RaidStage.startAttacking;
				}
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message("StageAttack. Clear lord pawn jobs, to start attack in a moment.");
				}
				foreach (Pawn ownedPawn in lord.ownedPawns)
				{
					ownedPawn.jobs.StopAll();
					ownedPawn.jobs.ClearQueuedJobs();
				}
			}
		}
		return flag;
	}

	public override void ExposeData()
	{
		Scribe_References.Look(ref commander, "commander");
		Scribe_References.Look(ref faction, "faction");
		Scribe_Values.Look(ref stageLoc, "stageLoc");
		Scribe_Values.Look(ref intRange, "intRange");
		Scribe_Values.Look(ref raidSeed, "raidSeed", 0);
	}
}

