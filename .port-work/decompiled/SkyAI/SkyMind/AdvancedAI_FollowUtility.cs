using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_FollowUtility
{
	public static Pawn GetFolloweeFromLord(Pawn follower, bool excludeDoctors = true, bool necessarilyRangedFollowee = false, bool excludeLeaders = true)
	{
		Lord lord = follower.GetLord();
		if (lord == null)
		{
			return null;
		}
		Pawn result = null;
		foreach (Pawn item in from p2 in lord.ownedPawns
			where AdvancedAI.IsActivePawn(p2) && p2 != follower
			orderby follower.Position.DistanceTo(p2.Position)
			select p2)
		{
			if (IsGoodFollowee(follower, item, excludeDoctors, excludeLeaders, necessarilyRangedFollowee))
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public static bool IsGoodFollowee(Pawn follower, Pawn followee, bool excludeDoctors, bool excludeLeaders, bool necessarilyRangedFollowee)
	{
		if (followee.mindState != null && followee.mindState.duty != null)
		{
			PawnDuty duty = followee.mindState.duty;
			if (duty.def == DutyDefOf.Escort || duty.def == DutyDefOf.Follow)
			{
				return false;
			}
			if (duty.focus != null)
			{
				if (duty.focus.Equals(follower))
				{
					return false;
				}
				Pawn pawn = duty.focus.Pawn;
				if (pawn != null && AdvancedAI.IsAlly(pawn, followee, checkSelf: false))
				{
					return false;
				}
			}
		}
		if (followee.jobs != null && followee.jobs.curJob != null)
		{
			if (followee.CurJobDef == JobDefOf.Follow || followee.CurJobDef == JobDefOf.FollowClose)
			{
				return false;
			}
			LocalTargetInfo targetA = followee.jobs.curJob.targetA;
			if (targetA != null && targetA.Thing != null && AdvancedAI.IsAlly(targetA.Thing, followee, checkSelf: false))
			{
				return false;
			}
		}
		if (excludeDoctors && AdvancedAI.PawnIsDoctor(followee))
		{
			return false;
		}
		if (excludeLeaders && AdvancedAI.IsRaidLeaderOrSquadCommander(followee))
		{
			return false;
		}
		if (necessarilyRangedFollowee && !AdvancedAI.IsRangedPawn(followee))
		{
			return false;
		}
		if (AdvancedAI.IsManningTurret(followee))
		{
			return false;
		}
		if (!follower.CanReach(followee, PathEndMode.OnCell, Danger.Deadly))
		{
			return false;
		}
		return true;
	}

	public static bool FarEnoughAndPossibleToStartJob(Pawn follower, Pawn followee, float radius)
	{
		if (radius <= 0f)
		{
			string text = "Checking follow job with radius <= 0. pawn=" + follower.ToStringSafe();
			if (follower.mindState != null && follower.mindState.duty != null)
			{
				text = text + " duty=" + follower.mindState.duty.def;
			}
			Log.ErrorOnce(text, follower.thingIDNumber ^ 0x324308F9);
			return false;
		}
		if (!follower.CanReach(followee, PathEndMode.OnCell, Danger.Deadly))
		{
			return false;
		}
		float radius2 = radius * 1.2f;
		if (NearFollowee(follower, followee, radius2))
		{
			if (!NearDestinationOrNotMoving(follower, followee, radius2))
			{
				return follower.CanReach(followee.pather.LastPassableCellInPath, PathEndMode.OnCell, Danger.Deadly);
			}
			return false;
		}
		return true;
	}

	private static bool NearFollowee(Pawn follower, Pawn followee, float radius)
	{
		if (!follower.Position.AdjacentTo8WayOrInside(followee.Position))
		{
			if (follower.Position.InHorDistOf(followee.Position, radius))
			{
				return GenSight.LineOfSight(follower.Position, followee.Position, follower.Map, skipFirstCell: false, null, 0, 0);
			}
			return false;
		}
		return true;
	}

	private static bool NearDestinationOrNotMoving(Pawn follower, Pawn followee, float radius)
	{
		if (!followee.pather.Moving)
		{
			return true;
		}
		IntVec3 lastPassableCellInPath = followee.pather.LastPassableCellInPath;
		if (lastPassableCellInPath.IsValid && !follower.Position.AdjacentTo8WayOrInside(lastPassableCellInPath))
		{
			return follower.Position.InHorDistOf(lastPassableCellInPath, radius);
		}
		return true;
	}
}

