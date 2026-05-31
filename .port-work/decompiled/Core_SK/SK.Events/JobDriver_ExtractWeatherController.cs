using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_ExtractWeatherController : JobDriver
{
	public TargetIndex terraformerIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(terraformerIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Passion passion = Passion.None;
		float skillGainFactor = 0f;
		float statValue = pawn.GetStatValue(StatDefOf.ResearchSpeed);
		int extractionDuration = (int)Math.Round(1200f / statValue);
		yield return Toils_Reserve.Reserve(terraformerIndex);
		yield return Toils_Goto.GotoCell(terraformerIndex, PathEndMode.InteractionCell).FailOnDestroyedOrNull(terraformerIndex);
		Toil f = new Toil
		{
			initAction = delegate
			{
				passion = pawn.skills.MaxPassionOfRelevantSkillsFor(WorkTypeDefOfLocal.Research);
				if (passion == Passion.None)
				{
					skillGainFactor = 0.3f;
				}
				else if (passion == Passion.Minor)
				{
					skillGainFactor = 1f;
				}
				else
				{
					skillGainFactor = 1.5f;
				}
			},
			tickAction = delegate
			{
				pawn.skills.Learn(SkillDefOf.Intellectual, 0.15f * skillGainFactor);
			},
			defaultCompleteMode = ToilCompleteMode.Delay,
			defaultDuration = extractionDuration
		};
		yield return f.FailOnDestroyedOrNull(terraformerIndex);
		yield return Toils_Reserve.Release(terraformerIndex);
		yield return new Toil
		{
			initAction = delegate
			{
				Building_MechanoidTerraformer building_MechanoidTerraformer = base.TargetThingA as Building_MechanoidTerraformer;
				building_MechanoidTerraformer.extractionCounter++;
				if (building_MechanoidTerraformer.extractionCounter >= 100)
				{
					building_MechanoidTerraformer.FinishWeatherControllerExtraction();
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}


