using System;
using System.Collections;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public static class AnimalRangerAttack_AttackTargetFinder
{
	private static List<IAttackTarget> tmpTargets = new List<IAttackTarget>();

	private static List<Pair<IAttackTarget, float>> availableShootingTargets = new List<Pair<IAttackTarget, float>>();

	private static List<float> tmpTargetScores = new List<float>();

	private static List<bool> tmpCanShootAtTarget = new List<bool>();

	private static List<IntVec3> tempDestList = new List<IntVec3>();

	private static List<IntVec3> tempSourceList = new List<IntVec3>();

	public static IAttackTarget BestAttackTarget(IAttackTargetSearcher searcher, TargetScanFlags flags, Predicate<Thing> validator = null, float minDist = 0f, float maxDist = 9999f, IntVec3 locus = default(IntVec3), float maxTravelRadiusFromLocus = float.MaxValue, bool canBashDoors = false, bool canBashFences = false)
	{
		Thing searcherThing = searcher.Thing;
		_ = searcher;
		Verb verb = searcher.CurrentEffectiveVerb;
		if (verb == null)
		{
			return null;
		}
		bool onlyTargetMachines = verb != null && verb.IsEMP();
		float minDistanceSquared = minDist * minDist;
		float num = maxTravelRadiusFromLocus + verb.verbProps.range;
		float maxLocusDistSquared = num * num;
		Func<IntVec3, bool> losValidator = null;
		if ((flags & TargetScanFlags.LOSBlockableByGas) != TargetScanFlags.None)
		{
			losValidator = (IntVec3 vec3) => !vec3.AnyGas(searcherThing.Map, GasType.BlindSmoke);
		}
		Predicate<IAttackTarget> innerValidator = delegate(IAttackTarget t)
		{
			Thing thing = t.Thing;
			if (t == searcher)
			{
				return false;
			}
			if (minDistanceSquared > 0f && (float)(searcherThing.Position - thing.Position).LengthHorizontalSquared < minDistanceSquared)
			{
				return false;
			}
			if (maxTravelRadiusFromLocus < 9999f && (float)(thing.Position - locus).LengthHorizontalSquared > maxLocusDistSquared)
			{
				return false;
			}
			if (!searcherThing.HostileTo(thing))
			{
				return false;
			}
			if (validator != null && !validator(thing))
			{
				return false;
			}
			if ((byte)(flags & TargetScanFlags.NeedLOSToAll) != 0 && !searcherThing.CanSee(thing, losValidator))
			{
				if (t is Pawn)
				{
					if ((byte)(flags & TargetScanFlags.NeedLOSToPawns) != 0)
					{
						return false;
					}
				}
				else if ((byte)(flags & TargetScanFlags.NeedLOSToNonPawns) != 0)
				{
					return false;
				}
			}
			if ((byte)(flags & TargetScanFlags.NeedThreat) != 0 && t.ThreatDisabled(searcher))
			{
				return false;
			}
			Pawn pawn = t as Pawn;
			if (onlyTargetMachines && pawn != null && pawn.RaceProps.IsFlesh)
			{
				return false;
			}
			if ((byte)(flags & TargetScanFlags.NeedNonBurning) != 0 && thing.IsBurning())
			{
				return false;
			}
			if (searcherThing.def.race != null && (int)searcherThing.def.race.intelligence >= 2)
			{
				CompExplosive compExplosive = thing.TryGetComp<CompExplosive>();
				if (compExplosive != null && compExplosive.wickStarted)
				{
					return false;
				}
			}
			if (thing.def.size.x == 1 && thing.def.size.z == 1)
			{
				if (thing.Position.Fogged(thing.Map))
				{
					return false;
				}
			}
			else
			{
				bool flag2 = false;
				foreach (IntVec3 item2 in thing.OccupiedRect())
				{
					if (!item2.Fogged(thing.Map))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					return false;
				}
			}
			return true;
		};
		if (HasRangedAttack(searcher))
		{
			tmpTargets.Clear();
			ThingRequest req = ThingRequest.ForGroup(ThingRequestGroup.AttackTarget);
			foreach (IAttackTarget item3 in (IEnumerable<Thing>)searcherThing.Map.listerThings.ThingsMatching(req))
			{
				tmpTargets.Add(item3);
			}
			if ((byte)(flags & TargetScanFlags.NeedReachable) != 0)
			{
				Predicate<IAttackTarget> oldValidator = innerValidator;
				innerValidator = (IAttackTarget t) => oldValidator(t) && CanReach(searcherThing, t.Thing, canBashDoors, canBashFences);
			}
			bool flag = false;
			if (searcherThing.Faction != Faction.OfPlayer)
			{
				for (int num2 = 0; num2 < tmpTargets.Count; num2++)
				{
					IAttackTarget attackTarget = tmpTargets[num2];
					if (attackTarget.Thing.Position.InHorDistOf(searcherThing.Position, maxDist) && innerValidator(attackTarget) && CanShootAtFromCurrentPosition(attackTarget, searcher, verb))
					{
						flag = true;
						break;
					}
				}
			}
			IAttackTarget result;
			if (flag)
			{
				tmpTargets.RemoveAll((IAttackTarget x) => !x.Thing.Position.InHorDistOf(searcherThing.Position, maxDist) || !innerValidator(x));
				result = GetRandomShootingTargetByScore(tmpTargets, searcher, verb);
			}
			else
			{
				Predicate<Thing> predicate = (((byte)(flags & TargetScanFlags.NeedReachableIfCantHitFromMyPos) == 0 || (byte)(flags & TargetScanFlags.NeedReachable) != 0) ? ((Predicate<Thing>)((Thing t) => innerValidator((IAttackTarget)t))) : ((Predicate<Thing>)((Thing t) => innerValidator((IAttackTarget)t) && (CanReach(searcherThing, t, canBashDoors, canBashFences) || CanShootAtFromCurrentPosition((IAttackTarget)t, searcher, verb)))));
				result = (IAttackTarget)GenClosest.ClosestThing_Global(searcherThing.Position, (IEnumerable)tmpTargets, maxDist, predicate, (Func<Thing, float>)null);
			}
			tmpTargets.Clear();
			return result;
		}
		return null;
	}

	private static bool CanReach(Thing searcher, Thing target, bool canBashDoors, bool canBashFences)
	{
		if (searcher is Pawn pawn)
		{
			if (!pawn.CanReach(target, PathEndMode.Touch, Danger.Some, canBashDoors, canBashFences))
			{
				return false;
			}
		}
		else
		{
			TraverseMode traverseMode = (canBashDoors ? TraverseMode.PassDoors : TraverseMode.NoPassClosedDoors);
			if (!searcher.Map.reachability.CanReach(searcher.Position, target, PathEndMode.Touch, TraverseParms.For(traverseMode, Danger.Deadly, false, false, false)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool HasRangedAttack(IAttackTargetSearcher t)
	{
		Verb currentEffectiveVerb = t.CurrentEffectiveVerb;
		if (currentEffectiveVerb != null)
		{
			return !currentEffectiveVerb.verbProps.IsMeleeAttack;
		}
		return false;
	}

	private static bool CanShootAtFromCurrentPosition(IAttackTarget target, IAttackTargetSearcher searcher, Verb verb)
	{
		return verb?.CanHitTargetFrom(searcher.Thing.Position, target.Thing) ?? false;
	}

	private static IAttackTarget GetRandomShootingTargetByScore(List<IAttackTarget> targets, IAttackTargetSearcher searcher, Verb verb)
	{
		if (GetAvailableShootingTargetsByScore(targets, searcher, verb).TryRandomElementByWeight((Pair<IAttackTarget, float> x) => x.Second, out var result))
		{
			return result.First;
		}
		return null;
	}

	private static List<Pair<IAttackTarget, float>> GetAvailableShootingTargetsByScore(List<IAttackTarget> rawTargets, IAttackTargetSearcher searcher, Verb verb)
	{
		availableShootingTargets.Clear();
		if (rawTargets.Count == 0)
		{
			return availableShootingTargets;
		}
		tmpTargetScores.Clear();
		tmpCanShootAtTarget.Clear();
		float num = 0f;
		IAttackTarget attackTarget = null;
		for (int i = 0; i < rawTargets.Count; i++)
		{
			tmpTargetScores.Add(float.MinValue);
			tmpCanShootAtTarget.Add(item: false);
			if (rawTargets[i] == searcher)
			{
				continue;
			}
			bool flag = CanShootAtFromCurrentPosition(rawTargets[i], searcher, verb);
			tmpCanShootAtTarget[i] = flag;
			if (flag)
			{
				float shootingTargetScore = GetShootingTargetScore(rawTargets[i], searcher, verb);
				tmpTargetScores[i] = shootingTargetScore;
				if (attackTarget == null || shootingTargetScore > num)
				{
					attackTarget = rawTargets[i];
					num = shootingTargetScore;
				}
			}
		}
		if (num < 1f)
		{
			if (attackTarget != null)
			{
				availableShootingTargets.Add(new Pair<IAttackTarget, float>(attackTarget, 1f));
			}
		}
		else
		{
			float num2 = num - 30f;
			for (int j = 0; j < rawTargets.Count; j++)
			{
				if (rawTargets[j] != searcher && tmpCanShootAtTarget[j])
				{
					float num3 = tmpTargetScores[j];
					if (num3 >= num2)
					{
						float second = Mathf.InverseLerp(num - 30f, num, num3);
						availableShootingTargets.Add(new Pair<IAttackTarget, float>(rawTargets[j], second));
					}
				}
			}
		}
		return availableShootingTargets;
	}

	private static float GetShootingTargetScore(IAttackTarget target, IAttackTargetSearcher searcher, Verb verb)
	{
		float num = 60f;
		num -= Mathf.Min((target.Thing.Position - searcher.Thing.Position).LengthHorizontal, 40f);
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
		return num + FriendlyFireShootingTargetScoreOffset(target, searcher, verb);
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

	public static IAttackTarget BestShootTargetFromCurrentPosition(IAttackTargetSearcher searcher, Predicate<Thing> validator, float maxDistance, float minDistance, TargetScanFlags flags)
	{
		return BestAttackTarget(searcher, flags, validator, minDistance, maxDistance);
	}

	public static bool CanSee(this Thing seer, Thing target, Func<IntVec3, bool> validator = null)
	{
		ShootLeanUtility.CalcShootableCellsOf(tempDestList, target, seer.Position);
		for (int i = 0; i < tempDestList.Count; i++)
		{
			if (GenSight.LineOfSight(seer.Position, tempDestList[i], seer.Map, skipFirstCell: true, validator))
			{
				return true;
			}
		}
		ShootLeanUtility.LeanShootingSourcesFromTo(seer.Position, target.Position, seer.Map, tempSourceList);
		for (int j = 0; j < tempSourceList.Count; j++)
		{
			for (int k = 0; k < tempDestList.Count; k++)
			{
				if (GenSight.LineOfSight(tempSourceList[j], tempDestList[k], seer.Map, skipFirstCell: true, validator))
				{
					return true;
				}
			}
		}
		return false;
	}
}


