using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class MentalState_Antisocial : MentalState
{
	private bool initialized;

	private bool reached;

	private IntVec3 target_pos;

	public void Initialize(Pawn p)
	{
		if (initialized)
		{
			return;
		}
		List<Pawn> pawns = FindPawns(p);
		IntVec3 pos = DropCellFinder.RandomDropSpot(p.Map);
		int num = 50;
		int num2 = 0;
		while (!Validate(pos, pawns))
		{
			num2++;
			pos = DropCellFinder.RandomDropSpot(p.Map);
			if (num2 <= num)
			{
				continue;
			}
			bool flag = true;
			foreach (IntVec3 allCell in p.Map.AllCells)
			{
				if (!p.Map.areaManager.Home[allCell])
				{
					pos = allCell;
					flag = false;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		target_pos = pos;
		reached = false;
		initialized = true;
	}

	private List<Pawn> FindPawns(Pawn pawn)
	{
		IReadOnlyList<Pawn> allPawnsSpawned = pawn.Map.mapPawns.AllPawnsSpawned;
		List<Pawn> list = new List<Pawn>();
		foreach (Pawn item in allPawnsSpawned)
		{
			if (!item.DestroyedOrNull() && !item.Downed && !item.Dead && (item.IsSlaveOfColony || item.IsPrisonerOfColony || item.IsColonist || item.IsColonistPlayerControlled))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool Validate(IntVec3 pos, List<Pawn> pawns)
	{
		foreach (Pawn pawn in pawns)
		{
			if (IntVec3Utility.ManhattanDistanceFlat(pos, pawn.PositionHeld) < 50)
			{
				return false;
			}
		}
		return !Find.CurrentMap.areaManager.Home[pos];
	}

	public void SetReached(bool r)
	{
		reached = r;
	}

	public bool ReachedPos()
	{
		return reached;
	}

	public IntVec3 GetTargetPos()
	{
		return target_pos;
	}

	public override RandomSocialMode SocialModeMax()
	{
		return RandomSocialMode.Off;
	}
}


