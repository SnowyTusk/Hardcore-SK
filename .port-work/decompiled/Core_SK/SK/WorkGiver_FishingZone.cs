using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class WorkGiver_FishingZone : WorkGiver_Scanner
{
	public override PathEndMode PathEndMode => PathEndMode.OnCell;

	public override IEnumerable<IntVec3> PotentialWorkCellsGlobal(Pawn pawn)
	{
		List<IntVec3> list = new List<IntVec3>();
		foreach (Zone allZone in pawn.Map.zoneManager.AllZones)
		{
			if (!(allZone is Zone_Fishing { allowFishing: not false } zone_Fishing))
			{
				continue;
			}
			foreach (IntVec3 item in zone_Fishing.fishesPosition)
			{
				if (!item.IsForbidden(pawn) && pawn.CanReserveAndReach(item, PathEndMode, Danger.Some))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public override Job JobOnCell(Pawn pawn, IntVec3 cell, bool forced = false)
	{
		return JobMaker.MakeJob(Util_FishIndustry.FishAtFishingZoneJobDef, cell);
	}
}


