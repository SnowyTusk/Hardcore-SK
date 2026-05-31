using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SkyMind;

public class SquadData : IExposable
{
	public int id;

	public string squadName;

	public Pawn squadCommander;

	public IntVec3 gatherSpot;

	public IntVec3 squadTarget;

	public IntVec3 center;

	public bool isReserved;

	public bool isReady;

	public bool squadEnteredSiegeCombat;

	public List<Pawn> squadPawns = new List<Pawn>();

	public List<Thing> buildingAttackList = new List<Thing>();

	public bool shouldUpdateBuildingAttackList;

	public Map map;

	public SquadAttackData data;

	public Map Map
	{
		get
		{
			if (map != null)
			{
				return map;
			}
			if (squadCommander != null && squadCommander.MapHeld != null)
			{
				map = squadCommander.MapHeld;
			}
			if (!squadPawns.NullOrEmpty() && squadPawns[0].MapHeld != null)
			{
				map = squadPawns[0].MapHeld;
			}
			return Find.CurrentMap;
		}
		set
		{
			map = value;
		}
	}

	public IntVec3 Start
	{
		get
		{
			if (squadCommander != null && AdvancedAI.IsActivePawn(squadCommander))
			{
				return squadCommander.PositionHeld;
			}
			if (!squadPawns.NullOrEmpty())
			{
				IntVec3 positionHeld = squadPawns[0].PositionHeld;
				if (center.IsValid && positionHeld.DistanceTo(center) <= 25f)
				{
					return center;
				}
				return positionHeld;
			}
			return IntVec3.Invalid;
		}
	}

	public IntVec3 Destination
	{
		get
		{
			if (!Start.IsValid)
			{
				return IntVec3.Invalid;
			}
			return GenAI.RandomRaidDest(Start, Map);
		}
	}

	public SquadAttackData Data
	{
		get
		{
			if (data == null)
			{
				data = new SquadAttackData(Map, this);
			}
			return data;
		}
	}

	public List<Thing> FindBuildingsToAttack(Faction searcherFaction, int maxCount)
	{
		if (!buildingAttackList.NullOrEmpty())
		{
			for (int num = buildingAttackList.Count() - 1; num >= 0; num--)
			{
				Building building = (Building)buildingAttackList.ElementAt(num);
				if (building == null || !building.Spawned || building.Destroyed)
				{
					shouldUpdateBuildingAttackList = true;
					data.squadAttackGrid.Notify_BuildingStateChanged(building);
				}
			}
		}
		else
		{
			shouldUpdateBuildingAttackList = true;
		}
		if (shouldUpdateBuildingAttackList)
		{
			buildingAttackList = FindBuildingTargets(searcherFaction, maxCount);
		}
		return buildingAttackList;
	}

	public List<Thing> FindBuildingTargets(Faction searcherFaction, int maxCount)
	{
		if (Data != null)
		{
			shouldUpdateBuildingAttackList = false;
			return Data.squadAttackGrid.FindBuildingTargets(Data, searcherFaction, maxCount);
		}
		return null;
	}

	public SquadData()
	{
	}

	public SquadData(List<Pawn> squadPawns)
	{
		this.squadPawns = squadPawns;
	}

	public RaidData PawnRaidData(Pawn squadPawn)
	{
		MapComponent_SkyAI mapComponent_SkyAI = AdvancedAI_Classes.MapComp(squadPawn);
		if (mapComponent_SkyAI != null && !mapComponent_SkyAI.raidData.NullOrEmpty())
		{
			foreach (RaidData raidDatum in mapComponent_SkyAI.raidData)
			{
				if (raidDatum == null || raidDatum.squads.NullOrEmpty())
				{
					continue;
				}
				foreach (SquadData item in raidDatum.squads.Where((SquadData sq) => !sq.squadPawns.NullOrEmpty()))
				{
					if (item.squadPawns.Contains(squadPawn))
					{
						return raidDatum;
					}
				}
			}
		}
		return null;
	}

	public void ExposeData()
	{
		Scribe_Values.Look(ref id, "id", 0);
		Scribe_Values.Look(ref squadName, "squadName");
		Scribe_References.Look(ref squadCommander, "squadCommander");
		Scribe_Values.Look(ref gatherSpot, "gatherSpot");
		Scribe_Values.Look(ref squadTarget, "squadTarget");
		Scribe_Values.Look(ref center, "center");
		Scribe_Values.Look(ref squadEnteredSiegeCombat, "squadEnteredSiegeCombat", defaultValue: false);
		Scribe_Values.Look(ref isReserved, "isReserved", defaultValue: false);
		Scribe_Values.Look(ref isReady, "isReady", defaultValue: false);
		if (Scribe.mode == LoadSaveMode.Saving && squadPawns.Count > 0)
		{
			squadPawns.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref squadPawns, "squadPawns", LookMode.Reference);
		if (Scribe.mode == LoadSaveMode.Saving && buildingAttackList.Count > 0)
		{
			buildingAttackList.RemoveAll((Thing x) => x == null);
		}
		Scribe_Collections.Look(ref buildingAttackList, "buildingAttackList", LookMode.Reference);
	}
}

