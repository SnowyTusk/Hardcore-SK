using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_StudyStrangeArtifact : JobDriver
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
		int studyDuration = (int)Math.Round(1200f / statValue);
		yield return Toils_Reserve.Reserve(terraformerIndex);
		yield return Toils_Goto.GotoCell(terraformerIndex, PathEndMode.InteractionCell).FailOnDestroyedOrNull(terraformerIndex);
		yield return new Toil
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
			defaultDuration = studyDuration
		};
		yield return new Toil
		{
			initAction = delegate
			{
				Building_MechanoidTerraformer building_MechanoidTerraformer = base.TargetThingA as Building_MechanoidTerraformer;
				building_MechanoidTerraformer.studyCounter++;
				if (building_MechanoidTerraformer.studyCounter >= 100)
				{
					string str = "its".Translate();
					if (pawn.gender == Gender.Female)
					{
						str = "her".Translate();
					}
					else if (pawn.gender == Gender.Male)
					{
						str = "his".Translate();
					}
					Vector2 location = ((base.Map != null) ? Find.WorldGrid.LongLatOf(base.Map.Tile) : ((Find.CurrentMap != null) ? Find.WorldGrid.LongLatOf(Find.CurrentMap.Tile) : ((Find.AnyPlayerHomeMap == null) ? Vector2.zero : Find.WorldGrid.LongLatOf(Find.AnyPlayerHomeMap.Tile))));
					string studyReportHeader = string.Concat("   ", pawn.Name.ToStringShort, "finish_study".Translate(), str.CapitalizeFirst(), "repstudy".Translate(), GenDate.DateFullStringAt(GenDate.TickGameToAbs(startTick), location), "Researcher".Translate(), pawn.Name.ToStringFull, "\n\n");
					building_MechanoidTerraformer.DisplayStudyReport(studyReportHeader);
					building_MechanoidTerraformer.def.label = "Mechanoidterraformer".Translate();
					building_MechanoidTerraformer.reverseEngineeringState = Building_MechanoidTerraformer.ReverseEngineeringState.StudyCompleted;
					Building_MechanoidTerraformer.studyIsCompleted = true;
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		yield return Toils_Reserve.Release(terraformerIndex);
	}
}


