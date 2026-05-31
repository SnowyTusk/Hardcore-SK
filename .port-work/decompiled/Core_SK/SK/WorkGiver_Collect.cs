using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public abstract class WorkGiver_Collect : WorkGiver_Scanner
{
	public DesignationDef designationDef;

	public JobDef jobDef;

	public override PathEndMode PathEndMode => PathEndMode.Touch;

	public override bool ShouldSkip(Pawn pawn, bool forced = false)
	{
		return !pawn.Map.designationManager.SpawnedDesignationsOfDef(designationDef).Any();
	}

	public override IEnumerable<IntVec3> PotentialWorkCellsGlobal(Pawn pawn)
	{
		return from designation in pawn.Map.designationManager.SpawnedDesignationsOfDef(designationDef)
			select designation.target.Cell;
	}

	public override bool HasJobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
	{
		if (c.IsForbidden(pawn))
		{
			return false;
		}
		LocalTargetInfo target = c;
		_ = ReservationLayerDefOf.Floor;
		if (c.InAllowedArea(pawn) && pawn.CanReserve(target, 1, -1, null, forced) && pawn.CanReach(c, PathEndMode.Touch, pawn.NormalMaxDanger()))
		{
			return pawn.Map.designationManager.SpawnedDesignationsOfDef(designationDef).Any((Designation d) => d.target == c);
		}
		return false;
	}

	public override Job JobOnCell(Pawn pawn, IntVec3 cell, bool forced = false)
	{
		return JobMaker.MakeJob(jobDef, cell);
	}
}


