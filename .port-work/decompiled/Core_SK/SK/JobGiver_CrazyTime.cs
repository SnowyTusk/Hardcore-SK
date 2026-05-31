using Verse;
using Verse.AI;

namespace SK;

public class JobGiver_CrazyTime : ThinkNode_JobGiver
{
	protected override Job TryGiveJob(Pawn pawn)
	{
		if (pawn.def.GetModExtension<DomesticCatExtension>() == null)
		{
			return null;
		}
		if (pawn.Map.fogGrid.IsFogged(pawn.Position))
		{
			return null;
		}
		if (!pawn.Position.InBounds(pawn.Map))
		{
			return null;
		}
		return JobMaker.MakeJob(JobDefOfLocal.CrazyTime);
	}
}


