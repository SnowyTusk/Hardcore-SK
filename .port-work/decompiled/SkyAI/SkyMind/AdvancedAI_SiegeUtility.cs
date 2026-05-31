using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_SiegeUtility
{
	public static bool organisingRaid;

	public static TechLevel TurretTech(Faction faction)
	{
		return faction.def.techLevel switch
		{
			TechLevel.Animal => TechLevel.Medieval, 
			TechLevel.Neolithic => TechLevel.Medieval, 
			TechLevel.Medieval => TechLevel.Medieval, 
			TechLevel.Industrial => TechLevel.Industrial, 
			TechLevel.Spacer => TechLevel.Spacer, 
			TechLevel.Ultra => TechLevel.Spacer, 
			TechLevel.Archotech => TechLevel.Spacer, 
			_ => TechLevel.Industrial, 
		};
	}

	public static bool CanPlaceBlueprintAt(IntVec3 root, Rot4 rot, ThingDef buildingDef, Map map, ThingDef stuffDef)
	{
		return GenConstruct.CanPlaceBlueprintAt((BuildableDef)buildingDef, root, rot, map, false, (Thing)null, (Thing)null, stuffDef, false, false).Accepted;
	}

	public static Pawn FirstPawnOfFaction(IntVec3 intVec3, Faction faction, Map map)
	{
		foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(intVec3, 25f, useCenter: true)
			where c.InBounds(map)
			select c)
		{
			Pawn firstPawn = item.GetFirstPawn(map);
			if (firstPawn != null && firstPawn.Faction == faction && firstPawn.GetLord() != null)
			{
				return firstPawn;
			}
		}
		return null;
	}

	public static bool ProjectileFlyOverhead(ThingDef turret)
	{
		ThingDef thingDef = (from proj in turret.building.turretGunDef.Verbs
			where proj.defaultProjectile != null
			select proj.defaultProjectile).FirstOrDefault();
		if (thingDef != null && thingDef.projectile != null)
		{
			return thingDef.projectile.flyOverhead;
		}
		return false;
	}

	public static IntVec3 FindArtySpot(ThingDef artyDef, Rot4 rot, Map map, IntVec3 ___center, ThingDef stuff, bool flyOverhead)
	{
		CellRect cellRect = CellRect.CenteredOn(___center, 8);
		cellRect.ClipInsideMap(map);
		int num = 0;
		IntVec3 result = IntVec3.Invalid;
		for (int i = 0; i < 50; i++)
		{
			RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(___center, map, Rand.RangeInclusive(10, 30), out var result2);
			if (GenSight.LineOfSight(___center, result2, map))
			{
				result = result2;
				break;
			}
		}
		if (!result.IsValid)
		{
			RCellFinder.TryFindRandomCellOutsideColonyNearTheCenterOfTheMap(___center, map, 10f, out result);
		}
		while (true)
		{
			num++;
			if (num > 250)
			{
				break;
			}
			IntVec3 randomCell = cellRect.RandomCell;
			if ((flyOverhead || GenSight.LineOfSight(randomCell, result, map)) && map.reachability.CanReach(randomCell, ___center, PathEndMode.OnCell, TraverseMode.NoPassClosedDoors, Danger.Deadly) && !randomCell.Roofed(map) && CanPlaceBlueprintAt(randomCell, rot, artyDef, map, stuff))
			{
				return randomCell;
			}
		}
		return IntVec3.Invalid;
	}

	public static IEnumerable<ThingDef> ArtyDefs()
	{
		return DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.building != null && def.building.IsMortar);
	}

	public static bool IsBarricade(Building building)
	{
		if (building.def.fillPercent > 0.6f && building.def.fillPercent < 0.99f && building.def.building != null && building.def.building.isInert && !building.def.building.ai_chillDestination)
		{
			return building.def.Size.x == 1 || building.def.Size.z == 1;
		}
		return false;
	}

	public static IntVec3 FixedTurretPosition(IntVec3 center, IntVec3 dutyCenter, Map map)
	{
		List<IntVec3> list = AdvancedAI.CellsBetweenPositions(center, dutyCenter, map);
		IntVec3 result = IntVec3.Invalid;
		bool flag = false;
		foreach (IntVec3 item in list)
		{
			foreach (IntVec3 item2 in GenAdjFast.AdjacentCells8Way(item))
			{
				if (IsBarricade(item2.GetFirstBuilding(map)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				result = item;
			}
		}
		return result;
	}

	public static IntVec3 FirePointNearBarricade(IntVec3 dutyCenter, IntVec3 target, Map map)
	{
		IEnumerable<IntVec3> enumerable = from c in GenRadial.RadialCellsAround(dutyCenter, 21f, useCenter: true)
			where c.InBounds(map)
			select c;
		IOrderedEnumerable<Building> orderedEnumerable = from ex in enumerable
			where ex.DistanceTo(target) < dutyCenter.DistanceTo(target)
			select ex.GetFirstBuilding(map) into dist
			where dist != null && (IsBarricade(dist) || isBarricadeFrame(dist))
			orderby dist.Position.DistanceTo(dutyCenter)
			select dist;
		List<Building> list = orderedEnumerable.Where((Building c) => (from b in GenAdjFast.AdjacentCells8Way(c)
			select b.GetFirstBuilding(map)).Count() >= 2).ToList();
		if (SkyAiCore.Settings.debugPath)
		{
			foreach (IntVec3 item in enumerable)
			{
				map.debugDrawer.FlashCell(item, 0.43f, null, 5000);
			}
			foreach (Building item2 in orderedEnumerable)
			{
				map.debugDrawer.FlashCell(item2.Position, 0.72f, "B", 5000);
			}
			foreach (Building item3 in list)
			{
				Log.Message($"Siege. Found barricades: {item3}");
				map.debugDrawer.FlashCell(item3.Position, 0.47f, "A_A", 5000);
			}
		}
		IntVec3 intVec = BestCellNearBarricade(list, target, map);
		if (intVec.IsValid && intVec != IntVec3.Invalid)
		{
			if (SkyAiCore.Settings.debugPath)
			{
				map.debugDrawer.FlashCell(intVec, 0.78f, "XXX", 5000);
				Log.Message($"Siege. Result turret cell: {intVec}");
			}
			return intVec;
		}
		return IntVec3.Invalid;
		static bool isBarricadeFrame(Building f)
		{
			if (f is Frame)
			{
				return IsBarricade((Frame)f);
			}
			return false;
		}
	}

	public static IntVec3 BestCellNearBarricade(List<Building> barricades, IntVec3 target, Map map)
	{
		for (int i = 0; i < barricades.Count(); i++)
		{
			List<IntVec3> source = GenAdjFast.AdjacentCells8Way(barricades[i].Position);
			for (int num = 3; num > 1; num--)
			{
				int num2 = 0;
				List<IntVec3> list = source.Where((IntVec3 c) => c.InBounds(map) && c.Standable(map) && isInsideCell(c)).ToList();
				for (int num3 = 0; num3 < list.Count(); num3++)
				{
					List<IntVec3> list2 = GenAdjFast.AdjacentCells8Way(list[num3]);
					for (int num4 = 0; num4 < list2.Count(); num4++)
					{
						Building firstBuilding = list2[num4].GetFirstBuilding(map);
						if (firstBuilding != null && (IsBarricade(firstBuilding) || isBarricadeFrame(firstBuilding)))
						{
							num2++;
						}
						if (num2 >= num)
						{
							return list[num3];
						}
					}
					num2 = 0;
				}
			}
		}
		return IntVec3.Invalid;
		static bool isBarricadeFrame(Building f)
		{
			if (f is Frame)
			{
				return IsBarricade((Frame)f);
			}
			return false;
		}
		bool isInsideCell(IntVec3 c)
		{
			return AdvancedAI.CellsBetweenPositions(c, target, map, skipFirstCell: false, 0, 0, 1, 2f).Where(delegate(IntVec3 c2)
			{
				Building firstBuilding2 = c2.GetFirstBuilding(map);
				return firstBuilding2 != null && firstBuilding2 != null && (isBarricadeFrame(firstBuilding2) || IsBarricade(firstBuilding2));
			}).Any();
		}
	}

	public static ThingDef GetStuff(BuildableDef t, Faction faction)
	{
		if (!t.MadeFromStuff)
		{
			return ThingDefOfAI.SteelBar;
		}
		IEnumerable<ThingDef> source = DefDatabase<ThingDef>.AllDefs.Where((ThingDef material) => material.stuffProps != null && !material.stuffProps.categories.NullOrEmpty());
		int i;
		for (i = 0; i < t.stuffCategories.Count; i++)
		{
			IEnumerable<ThingDef> enumerable = source.Where((ThingDef material) => material.stuffProps.categories.Contains(t.stuffCategories[i]) && (int)material.techLevel <= (int)faction.def.techLevel);
			if (enumerable != null)
			{
				return enumerable.RandomElementByWeight((ThingDef w) => 9999f - w.GetStatValueAbstract(StatDefOf.MarketValue));
			}
		}
		return ThingDefOfAI.SteelBar;
	}

	public static Rot4 GetRot(IntVec3 loc, Map map)
	{
		if (loc.x > loc.z)
		{
			if (loc.x >= map.Size.x / 2)
			{
				return Rot4.West;
			}
			return Rot4.East;
		}
		if (loc.z >= map.Size.z / 2)
		{
			return Rot4.South;
		}
		return Rot4.North;
	}

	public static IDictionary<Pawn, int> RaidConstuctionLevelSkills(Lord lord, bool cheatLevel = false, int minLevel = 14)
	{
		Dictionary<Pawn, int> dictionary = new Dictionary<Pawn, int>();
		if (lord != null)
		{
			foreach (Pawn ownedPawn in lord.ownedPawns)
			{
				if (ownedPawn != null && ownedPawn.skills != null && ownedPawn.skills.skills != null && !ownedPawn.skills.GetSkill(SkillDefOf.Construction).TotallyDisabled)
				{
					dictionary.Add(ownedPawn, ownedPawn.skills.GetSkill(SkillDefOf.Construction).Level);
				}
			}
		}
		if (cheatLevel)
		{
			int num = dictionary.Where((KeyValuePair<Pawn, int> t) => t.Value >= minLevel).Count();
			int num2 = 0;
			if (num <= 2)
			{
				foreach (KeyValuePair<Pawn, int> item in dictionary)
				{
					if (item.Value < 14 && !AdvancedAI.PawnIsLeader(item.Key) && !AdvancedAI.PawnIsDoctor(item.Key))
					{
						num2++;
						item.Key.skills.GetSkill(SkillDefOf.Construction).Level = Rand.RangeInclusive(minLevel, minLevel + 2);
					}
					if (num2 >= 2)
					{
						break;
					}
				}
			}
		}
		return dictionary;
	}
}

