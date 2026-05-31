using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class WorkGiver_MechanoidTerraformer : WorkGiver_Scanner
{
	private PathEndMode pathEndMode = PathEndMode.InteractionCell;

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(ThingDefOfLocal.MechanoidTerraformer);

	public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		if (!(t is Building_MechanoidTerraformer))
		{
			return false;
		}
		Building_MechanoidTerraformer building_MechanoidTerraformer = t as Building_MechanoidTerraformer;
		if (pawn.Dead || pawn.Downed || pawn.IsBurning())
		{
			return false;
		}
		if (building_MechanoidTerraformer.reverseEngineeringState == Building_MechanoidTerraformer.ReverseEngineeringState.Studying && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 5 && pawn.CanReserveAndReach(building_MechanoidTerraformer, pathEndMode, Danger.Some) && !building_MechanoidTerraformer.studyIsPaused && building_MechanoidTerraformer.studyCounter < 100)
		{
			return true;
		}
		if (building_MechanoidTerraformer.reverseEngineeringState == Building_MechanoidTerraformer.ReverseEngineeringState.ReroutingPower && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 8 && pawn.CanReserveAndReach(building_MechanoidTerraformer, pathEndMode, Danger.Some) && !building_MechanoidTerraformer.reroutingIsPaused && building_MechanoidTerraformer.reroutingCounter < 100)
		{
			return true;
		}
		if (building_MechanoidTerraformer.reverseEngineeringState == Building_MechanoidTerraformer.ReverseEngineeringState.ExtractingWeatherController && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 10 && pawn.CanReserveAndReach(building_MechanoidTerraformer, pathEndMode, Danger.Some) && !building_MechanoidTerraformer.extractionIsPaused && building_MechanoidTerraformer.extractionCounter < 100)
		{
			return true;
		}
		return false;
	}

	public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
	{
		Job result = new Job();
		Building_MechanoidTerraformer building_MechanoidTerraformer = t as Building_MechanoidTerraformer;
		switch (building_MechanoidTerraformer.reverseEngineeringState)
		{
		case Building_MechanoidTerraformer.ReverseEngineeringState.Studying:
			result = JobMaker.MakeJob(JobDefOfLocal.JobDef_StudyStrangeArtifact, building_MechanoidTerraformer);
			break;
		case Building_MechanoidTerraformer.ReverseEngineeringState.ReroutingPower:
			result = JobMaker.MakeJob(JobDefOfLocal.JobDef_ReroutePower, building_MechanoidTerraformer);
			break;
		case Building_MechanoidTerraformer.ReverseEngineeringState.ExtractingWeatherController:
			result = JobMaker.MakeJob(JobDefOfLocal.JobDef_ExtractWeatherController, building_MechanoidTerraformer);
			break;
		}
		return result;
	}
}


