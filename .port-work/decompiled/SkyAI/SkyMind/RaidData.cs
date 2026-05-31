using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

[StaticConstructorOnStartup]
public class RaidData : IExposable
{
	public enum RaidStage
	{
		start,
		siege,
		defending,
		gathering,
		startAttacking,
		attack,
		fleeing
	}

	public Faction faction;

	public List<Pawn> raidPawns = new List<Pawn>();

	public int raidCount;

	public List<Pawn> raidDoctors = new List<Pawn>();

	public List<Pawn> leaderGuards = new List<Pawn>();

	public Pawn raidLeader;

	public IntVec3 leaderTarget;

	public RaidStage raidStage;

	public int startAttackingDelay = 3;

	public List<Pawn> squadCommanders = new List<Pawn>();

	public List<SquadData> squads = new List<SquadData>();

	public Dictionary<Pawn, bool> raidOrders = new Dictionary<Pawn, bool>();

	public List<IntVec3> gatherCells = new List<IntVec3>();

	public Dictionary<Lord, bool> squadDefence = new Dictionary<Lord, bool>();

	public Dictionary<Lord, IntVec3> squadDefencePoint = new Dictionary<Lord, IntVec3>();

	public List<ExitData> exitCells = new List<ExitData>();

	public bool raidIsReady;

	public bool squadsFormed;

	private List<Pawn> reservedRaidOrdersPawnList;

	private List<bool> reservedRaidOrdersBoolList;

	private List<Lord> reservedsquadDefenceLordList;

	private List<bool> reservedsquadDefenceBoolList;

	private List<Lord> reservedsquadDefencePointLordList;

	private List<IntVec3> reservedsquadDefencePointIntVecList;

	public RaidData()
	{
	}

	public RaidData(Faction faction, List<Pawn> raidPawns, int raidCount, List<Pawn> raidDoctors, List<Pawn> leaderGuards, Pawn raidLeader, RaidStage raidStage, IntVec3 leaderTarget)
	{
		this.raidPawns = raidPawns;
		this.faction = faction;
		this.raidCount = raidCount;
		this.raidDoctors = raidDoctors;
		this.leaderGuards = leaderGuards;
		this.raidLeader = raidLeader;
		this.raidStage = raidStage;
		this.leaderTarget = leaderTarget;
	}

	public void ExposeData()
	{
		Scribe_References.Look(ref faction, "faction");
		if (Scribe.mode == LoadSaveMode.Saving && raidPawns.Count() > 0)
		{
			raidPawns.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref raidPawns, "raidPawns", LookMode.Reference);
		Scribe_Values.Look(ref raidCount, "raidCount", 0);
		if (Scribe.mode == LoadSaveMode.Saving && raidDoctors.Count() > 0)
		{
			raidDoctors.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref raidDoctors, "raidDoctors", LookMode.Reference);
		if (Scribe.mode == LoadSaveMode.Saving && leaderGuards.Count() > 0)
		{
			leaderGuards.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref leaderGuards, "leaderGuards", LookMode.Reference);
		Scribe_References.Look(ref raidLeader, "raidLeader");
		Scribe_Values.Look(ref leaderTarget, "leaderTarget");
		Scribe_Values.Look(ref raidStage, "raidStage", RaidStage.start);
		Scribe_Values.Look(ref startAttackingDelay, "startAttackingDelay", 0);
		if (Scribe.mode == LoadSaveMode.Saving && squadCommanders.Count() > 0)
		{
			squadCommanders.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref squadCommanders, "squadCommanders", LookMode.Reference);
		Scribe_Collections.Look(ref gatherCells, "gatherCells", LookMode.Undefined);
		if (Scribe.mode == LoadSaveMode.Saving && squads.Count() > 0)
		{
			squads.RemoveAll((SquadData x) => x == null);
		}
		Scribe_Collections.Look(ref squads, "squads", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.Saving && exitCells.Count() > 0)
		{
			exitCells.RemoveAll((ExitData x) => x == null);
		}
		Scribe_Collections.Look(ref exitCells, "exitCells", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.Saving && raidOrders.Count() > 0)
		{
			raidOrders.RemoveAll((KeyValuePair<Pawn, bool> x) => x.Key == null);
		}
		Scribe_Collections.Look(ref raidOrders, "raidOrders", LookMode.Reference, LookMode.Value, ref reservedRaidOrdersPawnList, ref reservedRaidOrdersBoolList);
		if (Scribe.mode == LoadSaveMode.Saving && squadDefence.Count() > 0)
		{
			squadDefence.RemoveAll((KeyValuePair<Lord, bool> x) => x.Key == null || x.Key.ownedPawns.NullOrEmpty());
		}
		Scribe_Collections.Look(ref squadDefence, "squadDefence", LookMode.Reference, LookMode.Value, ref reservedsquadDefenceLordList, ref reservedsquadDefenceBoolList);
		if (Scribe.mode == LoadSaveMode.Saving && squadDefencePoint.Count() > 0)
		{
			squadDefencePoint.RemoveAll((KeyValuePair<Lord, IntVec3> x) => x.Key == null || x.Key.ownedPawns.NullOrEmpty());
		}
		Scribe_Collections.Look(ref squadDefencePoint, "squadDefencePoint", LookMode.Reference, LookMode.Value, ref reservedsquadDefencePointLordList, ref reservedsquadDefencePointIntVecList);
		Scribe_Values.Look(ref raidIsReady, "raidIsReady", defaultValue: false);
		Scribe_Values.Look(ref squadsFormed, "squadsFormed", defaultValue: false);
	}
}

