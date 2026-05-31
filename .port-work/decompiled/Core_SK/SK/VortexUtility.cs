using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public static class VortexUtility
{
	public static bool CellImmuneToDamage(IntVec3 c, Map map)
	{
		if (c.Roofed(map))
		{
			return true;
		}
		if (!CellsAroundOutside(c, map))
		{
			return true;
		}
		Building edifice = c.GetEdifice(map);
		if (edifice != null && edifice.def.category == ThingCategory.Building)
		{
			if (!edifice.def.building.isNaturalRock)
			{
				if (edifice.def == ThingDefOf.Wall)
				{
					return edifice.Faction == null;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool CellsAroundOutside(IntVec3 c, Map map)
	{
		if (c.InBounds(map))
		{
			return GenAdjFast.AdjacentCells8Way(c).Any((IntVec3 i) => i.InBounds(map) && i.UsesOutdoorTemperature(map));
		}
		return false;
	}

	public static bool CheckGameCondition(GameConditionDef gameConditionDef, Map map)
	{
		bool result = false;
		if (map != null && gameConditionDef != null)
		{
			foreach (GameCondition activeCondition in map.GameConditionManager.ActiveConditions)
			{
				if (activeCondition.def == gameConditionDef)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static IntVec3 GetPassableCell(IntVec3 position, Map map)
	{
		IntVec3 intVec = IntVec3.Invalid;
		int num = 20;
		for (int i = 0; i < num; i++)
		{
			foreach (IntVec3 item in (from c in GenRadial.RadialCellsAround(position, i, i + 1)
				where c.InBounds(map)
				select c).InRandomOrder())
			{
				if (!(item == position) && !item.Impassable(map) && !item.Roofed(map))
				{
					intVec = item;
					break;
				}
			}
			if (intVec != IntVec3.Invalid)
			{
				break;
			}
		}
		return intVec;
	}

	public static float GetDirection(IntVec3 position, Vector2 realPosition, Map map)
	{
		IntVec3 passableCell = GetPassableCell(position, map);
		if (passableCell == IntVec3.Invalid)
		{
			return Rand.Range(0f, 360f);
		}
		Vector3 vector = passableCell.ToVector3();
		return realPosition.AngleTo(new Vector2(vector.x, vector.z));
	}
}


