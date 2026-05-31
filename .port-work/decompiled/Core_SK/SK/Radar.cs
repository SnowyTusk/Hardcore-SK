using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class Radar
{
	public static IEnumerable<Pawn> FindEnemyPawns(IntVec3 position, Map map, float distance)
	{
		return map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.HostileTo(Faction.OfPlayer) && !p.InContainerEnclosed && p.Position.InHorDistOf(position, distance));
	}

	public static IEnumerable<Pawn> FindEnemyPawns(Map map)
	{
		return map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.HostileTo(Faction.OfPlayer));
	}

	public static int FindEnemyPawnsCount(Map map)
	{
		return FindEnemyPawns(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindFriendlyPawns(IntVec3 Position, Map map, float Distance)
	{
		return FindAllPawns(Position, map, Distance)?.Where((Pawn p) => !p.InContainerEnclosed && !p.Faction.HostileTo(Faction.OfPlayer) && !p.RaceProps.Animal && !p.IsColonist && !p.IsPrisonerOfColony && !p.IsSlaveOfColony);
	}

	public static IEnumerable<Pawn> FindFriendlyPawns(Map map)
	{
		return FindAllPawns(map)?.Where((Pawn p) => !p.InContainerEnclosed && !IsHostile(p, Faction.OfPlayer) && !p.RaceProps.Animal && !p.IsColonist && !p.IsPrisonerOfColony && !p.IsSlaveOfColony);
	}

	public static int FindFriendlyPawnsCount(Map map)
	{
		return FindFriendlyPawns(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindColonyAnimals(IntVec3 Position, Map map, float Distance)
	{
		return FindAllPawns(Position, map, Distance)?.Where((Pawn p) => !p.InContainerEnclosed && !p.Dead && p.RaceProps.Animal && p.Faction == Faction.OfPlayer);
	}

	public static IEnumerable<Pawn> FindColonyAnimals(Map map)
	{
		return FindAllPawns(map)?.Where((Pawn p) => !p.InContainerEnclosed && !p.Dead && p.RaceProps.Animal && p.Faction == Faction.OfPlayer);
	}

	public static int FindColonyAnimalsCount(Map map)
	{
		return FindColonyAnimals(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindAllPawns(IntVec3 Position, Map map, float Distance)
	{
		return map.mapPawns.AllPawnsSpawned.Where((Pawn p) => !p.InContainerEnclosed && p.Position.InHorDistOf(Position, Distance));
	}

	public static IEnumerable<Pawn> FindAllPawnsInPosition(IntVec3 Position, Map map)
	{
		return map.mapPawns.AllPawns.Where((Pawn p) => !p.InContainerEnclosed && p.Position == Position);
	}

	public static IEnumerable<Pawn> FindAllPawns(Map map)
	{
		return map.mapPawns.AllPawnsSpawned;
	}

	public static int FindAllPawnsCount(Map map)
	{
		return FindAllPawns(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindColonistPawns(IntVec3 Position, Map map, float Distance)
	{
		return map.mapPawns.FreeColonistsSpawned.Where((Pawn p) => !p.InContainerEnclosed && p.Position.InHorDistOf(Position, Distance));
	}

	public static IEnumerable<Pawn> FindColonistPawns(Map map)
	{
		return map.mapPawns.FreeColonistsSpawned;
	}

	public static int FindColonistPawnsCount(Map map)
	{
		return FindColonistPawns(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindFactionEnemyPawns(Faction ownfaction, IntVec3 Position, Map map, float Distance)
	{
		return map.mapPawns.AllPawns.Where((Pawn p) => ownfaction.HostileTo(p.Faction) && p.Position.InHorDistOf(Position, Distance));
	}

	public static bool FoundFriendlyPawns(Faction ownfaction, IntVec3 Position, Map map, float Distance)
	{
		if (ownfaction == null)
		{
			return true;
		}
		return map.mapPawns.AllPawns.Any((Pawn p) => (p.Faction == ownfaction || !p.Faction.HostileTo(ownfaction)) && p.Position.InHorDistOf(Position, Distance));
	}

	public static IEnumerable<Pawn> FindPrisonerPawns(IntVec3 Position, Map map, float Distance)
	{
		return map.mapPawns.PrisonersOfColonySpawned.Where((Pawn p) => !p.InContainerEnclosed && p.Position.InHorDistOf(Position, Distance));
	}

	public static IEnumerable<Pawn> FindPrisonerPawns(Map map)
	{
		return map.mapPawns.PrisonersOfColonySpawned;
	}

	public static int FindPrisonerPawnsCount(Map map)
	{
		return FindPrisonerPawns(map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindAllPawnsInRoom(Room room, Map map)
	{
		return map.mapPawns.AllPawns.Where((Pawn p) => !p.InContainerEnclosed && room == RegionAndRoomQuery.RoomAt(p.Position, map));
	}

	public static IEnumerable<Pawn> FindAllPawnsInRoom(IntVec3 position, Room room, Map map, float distance)
	{
		return map.mapPawns.AllPawns.Where((Pawn p) => !p.InContainerEnclosed && RegionAndRoomQuery.RoomAt(p.Position, map) == room && p.Position.InHorDistOf(position, distance));
	}

	public static int FindAllPawnsInRoomCount(Room room, Map map)
	{
		return FindAllPawnsInRoom(room, map)?.Count() ?? 0;
	}

	public static IEnumerable<Pawn> FindAllAnimals(IntVec3 position, Map map, float distance)
	{
		return map.mapPawns.AllPawnsSpawned.Where((Pawn p) => !p.InContainerEnclosed && p.RaceProps.Animal && p.Position.InHorDistOf(position, distance));
	}

	public static bool IsHostile(Thing baseThing, Thing targetThing)
	{
		return baseThing.HostileTo(targetThing.Faction);
	}

	public static bool IsHostile(Thing baseThing, Faction targetFaction)
	{
		return baseThing.HostileTo(targetFaction);
	}

	public static bool IsDayTime(Map map)
	{
		if (GenLocalDate.HourInteger(map) >= 5)
		{
			return GenLocalDate.HourInteger(map) <= 19;
		}
		return false;
	}

	public static bool IsNightTime(Map map)
	{
		return !IsDayTime(map);
	}

	public static IEnumerable<Thing> FindAllThings(IntVec3 position, Map map, float distance)
	{
		return map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(position, distance));
	}

	public static IEnumerable<Thing> FindThings(IntVec3 position, Map map, float distance, ThingCategory category)
	{
		return map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(position, distance) && t.def.category == category);
	}

	public static IEnumerable<Thing> FindThingsInRoom(IntVec3 position, Map map)
	{
		Room room = RegionAndRoomQuery.DistirctAtFast(position, map).Room;
		return map.listerThings.AllThings.Where((Thing t) => room == RegionAndRoomQuery.DistirctAtFast(t.Position, map).Room);
	}

	public static IEnumerable<Thing> FindThingsInRoom(Room room, Map map)
	{
		return map.listerThings.AllThings.Where((Thing t) => room == RegionAndRoomQuery.DistirctAtFast(t.Position, map).Room);
	}

	public static IEnumerable<Thing> FindThingsInRoom(IntVec3 position, Map map, float distance)
	{
		Room room = RegionAndRoomQuery.DistirctAtFast(position, map).Room;
		return map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(position, distance) && room == RegionAndRoomQuery.DistirctAtFast(t.Position, map).Room);
	}

	public static IEnumerable<Thing> FindThingsInRoom(IntVec3 position, Room room, Map map, float distance)
	{
		return map.listerThings.AllThings.Where((Thing t) => t.Position.InHorDistOf(position, distance) && room == RegionAndRoomQuery.DistirctAtFast(t.Position, map).Room);
	}

	public static bool IsOutdoors(Pawn pawn, bool countRooflessAsOutdoors = false)
	{
		if (countRooflessAsOutdoors)
		{
			return !pawn.Map.roofGrid.Roofed(pawn.Position);
		}
		return IsOutdoors(pawn.Position.GetRoom(pawn.Map));
	}

	public static bool IsOutdoors(Room room)
	{
		return room?.TouchesMapEdge ?? false;
	}

	public static IEnumerable<IntVec3> FindWaterCells(IntVec3 position, Map map, float distance)
	{
		return map.AllCells.Where((IntVec3 t) => t.GetTerrain(map).HasTag("Water") && t.InHorDistOf(position, distance));
	}

	public static IEnumerable<IntVec3> FindWaterCells(Map map)
	{
		return map.AllCells.Where((IntVec3 t) => t.InBounds(map) && t.GetTerrain(map).HasTag("Water") && t.GetTerrain(map) != TerrainDefOfLocal.WaterOceanDeep && t.GetTerrain(map) != TerrainDefOfLocal.WaterOceanShallow);
	}

	public static int FindWaterCellsCount(Map map)
	{
		return FindWaterCells(map)?.Count() ?? 0;
	}

	public static int FindThingCountOnMap(ThingDef th, Map map)
	{
		return map.listerThings.AllThings.Where((Thing t) => t.def == th)?.Count() ?? 0;
	}
}


