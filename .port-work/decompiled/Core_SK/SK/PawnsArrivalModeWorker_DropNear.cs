using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK;

public class PawnsArrivalModeWorker_DropNear : PawnsArrivalModeWorker
{
	public const int PodOpenDelay = 520;

	public override void Arrive(List<Pawn> pawns, IncidentParms parms)
	{
		PawnsArrivalModeWorkerUtility.DropInDropPodsNearSpawnCenter(parms, pawns);
	}

	public virtual void TravelingTransportPodsArrived(List<ActiveTransporterInfo> dropPods, Map map)
	{
		IntVec3 intVec = DropCellFinder.FindRaidDropCenterDistant(map, false);
		foreach (ActiveTransporterInfo dropPod in dropPods)
		{
			DropPodUtility.MakeDropPodAt(CellFinder.RandomClosewalkCellNear(intVec, map, 4), map, dropPod);
		}
	}

	public override bool TryResolveRaidSpawnCenter(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		parms.podOpenDelay = 520;
		parms.spawnRotation = Rot4.Random;
		IntVec3 spot = default(IntVec3);
		if (!TryFindRaidDropCenterCloseNear(out spot, map, canRoofPunch: false, allowFogged: false))
		{
			TryFindRaidDropCenterCloseNear(out spot, map, canRoofPunch: true, allowFogged: false);
		}
		if (spot.IsValid)
		{
			parms.spawnCenter = spot;
			return true;
		}
		return false;
	}

	public static bool TryFindRaidDropCenterCloseNear(out IntVec3 spot, Map map, bool canRoofPunch, bool allowFogged)
	{
		Faction parentFaction = map.ParentFaction;
		if (parentFaction == null)
		{
			return RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith((IntVec3 x) => CanPhysicallyDropInto(x, map, canRoofPunch: false) && !x.Fogged(map) && x.Roofed(map) == canRoofPunch && x.Standable(map), map, out spot);
		}
		int num = 0;
		do
		{
			IntVec3 result = IntVec3.Invalid;
			if (parentFaction == Faction.OfPlayer)
			{
				using IEnumerator<Building> enumerator = map.listerBuildings.allBuildingsColonist.InRandomOrder().GetEnumerator();
				while (enumerator.MoveNext() && !DropCellFinder.TryFindDropSpotNear(enumerator.Current.Position, map, out result, allowFogged, canRoofPunch))
				{
				}
			}
			else
			{
				List<Thing> list = map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
				for (int num2 = 0; num2 < list.Count && (list[num2].Faction != parentFaction || !DropCellFinder.TryFindDropSpotNear(list[num2].Position, map, out result, allowFogged, canRoofPunch)); num2++)
				{
				}
			}
			if (!result.IsValid)
			{
				RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith((IntVec3 x) => CanPhysicallyDropInto(x, map, canRoofPunch) && !x.Fogged(map) && x.Standable(map), map, out result);
			}
			spot = CellFinder.RandomClosewalkCellNear(result, map, 10);
			if (CanPhysicallyDropInto(spot, map, canRoofPunch) && !spot.Fogged(map))
			{
				return true;
			}
			num++;
		}
		while (num <= 300);
		spot = CellFinderLoose.RandomCellWith((IntVec3 c) => CanPhysicallyDropInto(c, map, canRoofPunch), map);
		return false;
	}

	private static bool CanPhysicallyDropInto(IntVec3 c, Map map, bool canRoofPunch)
	{
		if (!c.Walkable(map))
		{
			return false;
		}
		RoofDef roof = c.GetRoof(map);
		if (roof != null)
		{
			if (!canRoofPunch)
			{
				return false;
			}
			if (roof.isThickRoof)
			{
				return false;
			}
		}
		return true;
	}
}


