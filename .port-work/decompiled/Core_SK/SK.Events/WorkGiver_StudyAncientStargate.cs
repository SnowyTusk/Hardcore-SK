using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class WorkGiver_StudyAncientStargate : WorkGiver_Scanner
{
	private PathEndMode pathEndMode = PathEndMode.InteractionCell;

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(ThingDefOfLocal.AncientStargate);

	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is Building_OffWorldStargate))
		{
			return false;
		}
		Building_OffWorldStargate building_OffWorldStargate = t as Building_OffWorldStargate;
		if (pawn.Dead || pawn.Downed || pawn.IsBurning() || building_OffWorldStargate.Faction == null || (building_OffWorldStargate.Faction != null && building_OffWorldStargate.Faction != Faction.OfPlayer))
		{
			return false;
		}
		if (building_OffWorldStargate.reverseEngineeringState == Building_OffWorldStargate.ReverseEngineeringState.Studying && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 5 && pawn.CanReserveAndReach(building_OffWorldStargate, pathEndMode, Danger.Some) && !building_OffWorldStargate.studyIsPaused && building_OffWorldStargate.studyCounter < 100)
		{
			return true;
		}
		return false;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Job result = new Job();
		Building_OffWorldStargate building_OffWorldStargate = t as Building_OffWorldStargate;
		if (building_OffWorldStargate.reverseEngineeringState == Building_OffWorldStargate.ReverseEngineeringState.Studying)
		{
			result = JobMaker.MakeJob(JobDefOfLocal.JobDef_StudyAncientStargate, building_OffWorldStargate);
		}
		return result;
	}
}


