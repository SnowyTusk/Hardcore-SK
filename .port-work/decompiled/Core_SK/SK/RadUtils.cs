using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public static class RadUtils
{
	public static void emitRadiation(IntVec3 Position, float strength, float range, Map map)
	{
		foreach (Pawn item in from x in GenRadial.RadialDistinctThingsAround(Position, map, range, useCenter: true)
			where x is Pawn
			select x)
		{
			float num = Position.DistanceToSquared(item.Position);
			if (Rand.Chance(strength / num) && LineOfSightRad(ref strength, Position, item.Position, map, skipFirstCell: true))
			{
				applyRads(item, strength);
			}
		}
	}

	public static bool LineOfSightRad(ref float strength, IntVec3 start, IntVec3 end, Map map, bool skipFirstCell = false)
	{
		if (!start.InBounds(map) || !end.InBounds(map))
		{
			return false;
		}
		if (start.AdjacentTo8Way(end) && (skipFirstCell || start.CanBePenetratedRad(map, ref strength)))
		{
			return true;
		}
		bool flag = ((start.x != end.x) ? (start.x < end.x) : (start.z < end.z));
		int num = Mathf.Abs(end.x - start.x);
		int num2 = Mathf.Abs(end.z - start.z);
		int num3 = start.x;
		int num4 = start.z;
		int num5 = 1 + num + num2;
		int num6 = ((end.x > start.x) ? 1 : (-1));
		int num7 = ((end.z > start.z) ? 1 : (-1));
		int num8 = num - num2;
		num *= 2;
		num2 *= 2;
		IntVec3 intVec = default(IntVec3);
		while (num5 > 1)
		{
			intVec.x = num3;
			intVec.z = num4;
			if ((!skipFirstCell || !(intVec == start)) && !intVec.CanBePenetratedRad(map, ref strength))
			{
				return false;
			}
			if ((float)num8 > 0f || ((float)num8 == 0f && flag))
			{
				num3 += num6;
				num8 -= num2;
			}
			else
			{
				num4 += num7;
				num8 += num;
			}
			num5--;
		}
		return true;
	}

	public static bool CanBePenetratedRad(this IntVec3 c, Map map, ref float strength)
	{
		Building edifice = c.GetEdifice(map);
		if (edifice == null || edifice.CanBeSeenOver())
		{
			return true;
		}
		strength *= MRC(10f, 1000f, 1f, 0f, edifice.HitPoints);
		return strength > 0f;
	}

	public static float MRC(float InputRangeA, float InputRangeB, float OutputRangeA, float OutputRangeB, float Value)
	{
		float pct = Mathf.Clamp(GetRangePct(InputRangeA, InputRangeB, Value), 0f, 1f);
		return GetRangeValue(OutputRangeA, OutputRangeB, pct);
	}

	public static float GetRangePct(float RangeA, float RangeB, float Value)
	{
		if (RangeA == RangeB)
		{
			return RangeA;
		}
		return (Value - RangeA) / (RangeB - RangeA);
	}

	public static float GetRangeValue(float RangeA, float RangeB, float Pct)
	{
		return Mathf.Lerp(RangeA, RangeB, Pct);
	}

	public static void applyRads(Pawn pawn, float strength)
	{
		float num = strength * pawn.GetStatValue(StatDefOfLocal.Radiation);
		float num2 = 0.0028758333f;
		num2 *= num;
		if (SK_Utility.isMechanical(pawn))
		{
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.RadiationMechanoid, num2);
			return;
		}
		HediffSet hediffSet = pawn.health.hediffSet;
		bool num3 = hediffSet.HasHediff(HediffDefOfLocal.RimatomicsRadiation);
		bool flag = hediffSet.HasHediff(HediffDefOfLocal.FatalRad);
		if (!flag)
		{
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.RimatomicsRadiation, num2);
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.RadiationIncurable, num2 / 10f);
		}
		else
		{
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.FatalRad, num2);
		}
		if (num3 && hediffSet.GetFirstHediffOfDef(HediffDefOfLocal.RimatomicsRadiation).Severity >= 0.9f && !flag)
		{
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.RimatomicsRadiation, -2f);
			HealthUtility.AdjustSeverity(pawn, HediffDefOfLocal.FatalRad, 0.1f);
		}
	}
}


