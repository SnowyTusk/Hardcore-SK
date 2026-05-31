using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

[HarmonyPatch(typeof(AttackTargetFinder), "GetShootingTargetScore")]
internal class Patch_AttackTargetFinder_GetShootingTargetScore
{
	[HarmonyPrefix]
	public static bool GetShootingTargetScoreFix(ref float __result, IAttackTarget target, IAttackTargetSearcher searcher, Verb verb)
	{
		float num = 60f;
		num -= Mathf.Min((target.Thing.Position - searcher.Thing.Position).LengthHorizontal, 40f);
		if ((target.Thing.Position - searcher.Thing.Position).LengthHorizontal <= 20f)
		{
			num += 121f - 6f * (target.Thing.Position - searcher.Thing.Position).LengthHorizontal;
		}
		if (target.TargetCurrentlyAimingAt == searcher.Thing)
		{
			num += 10f;
		}
		if (searcher.LastAttackedTarget == target.Thing && Find.TickManager.TicksGame - searcher.LastAttackTargetTick <= 300)
		{
			num += 40f;
		}
		num -= CoverUtility.CalculateOverallBlockChance(target.Thing.Position, searcher.Thing.Position, searcher.Thing.Map) * 10f;
		if (target is Pawn pawn && pawn.RaceProps.Animal && pawn.Faction != null && !pawn.IsFighting())
		{
			num -= 50f;
		}
		__result = num + FriendlyFireShootingTargetScoreOffset(target, searcher, verb);
		return false;
	}

	private static float FriendlyFireShootingTargetScoreOffset(IAttackTarget target, IAttackTargetSearcher searcher, Verb verb)
	{
		if (verb.verbProps.ai_AvoidFriendlyFireRadius <= 0f)
		{
			return 0f;
		}
		Map map = target.Thing.Map;
		IntVec3 position = target.Thing.Position;
		int num = GenRadial.NumCellsInRadius(verb.verbProps.ai_AvoidFriendlyFireRadius);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec = position + GenRadial.RadialPattern[i];
			if (!intVec.InBounds(map))
			{
				continue;
			}
			bool flag = true;
			List<Thing> thingList = intVec.GetThingList(map);
			for (int j = 0; j < thingList.Count; j++)
			{
				if (!(thingList[j] is IAttackTarget) || thingList[j] == target)
				{
					continue;
				}
				if (flag)
				{
					if (!GenSight.LineOfSight(position, intVec, map, skipFirstCell: true))
					{
						break;
					}
					flag = false;
				}
				float num3 = ((thingList[j] == searcher) ? 40f : ((!(thingList[j] is Pawn)) ? 10f : ((!thingList[j].def.race.Animal) ? 18f : 7f)));
				num2 = ((!searcher.Thing.HostileTo(thingList[j])) ? (num2 - num3) : (num2 + num3 * 0.6f));
			}
		}
		return Mathf.Min(num2, 0f);
	}
}


