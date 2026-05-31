using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class WorkGiver_HaulPriorityHighPriorityOverride : WorkGiver_Scanner
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
	{
		List<Thing> list = new List<Thing>();
		IEnumerator<Thing> enumerator = pawn.Map.listerHaulables.ThingsPotentiallyNeedingHauling().GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.def.EverHaulable && pawn.Map.designationManager.DesignationOn(enumerator.Current, DefDatabase<DesignationDef>.GetNamed("Haulpriorityhighpriorityoverride")) != null)
			{
				list.Add(enumerator.Current);
			}
		}
		return list;
	}

	public override bool ShouldSkip(Pawn pawn, bool forced = false)
	{
		return pawn.Map.listerHaulables.ThingsPotentiallyNeedingHauling().Count == 0;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!HaulAIUtility.PawnCanAutomaticallyHaulFast(pawn, t, forced))
		{
			return null;
		}
		return HaulAIUtility.HaulToStorageJob(pawn, t, forced: false);
	}
}


