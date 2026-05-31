using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class WorkGiver_ClearSnow : WorkGiver_Scanner
{
	public override PathEndMode PathEndMode => PathEndMode.Touch;

	public override IEnumerable<IntVec3> PotentialWorkCellsGlobal(Pawn pawn)
	{
		return ((Area)(object)pawn.Map.areaManager.SnowOrSandClear).ActiveCells;
	}

	public override bool ShouldSkip(Pawn pawn, bool forced = false)
	{
		return ((Area)(object)pawn.Map.areaManager.SnowOrSandClear).TrueCount == 0;
	}

	public override bool HasJobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
	{
		if (pawn.Map.snowGrid.GetDepth(c) >= 0.2f && !c.IsForbidden(pawn))
		{
			return pawn.CanReserve(c, 1, -1, null, forced);
		}
		return false;
	}

	public override Job JobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
	{
		return JobMaker.MakeJob(JobDefOf.ClearSnow, c);
	}
}


