using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class Building_Celldoor : Building_Door
{
	public override bool PawnCanOpen(Pawn p)
	{
		if (!GenAI.MachinesLike(base.Faction, p) && !p.IsPrisonerOfColony)
		{
			return p.IsSlaveOfColony;
		}
		return true;
	}
}


