using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_StudyAncientStargate : JobDriver
{
	public TargetIndex buildingIndex = TargetIndex.A;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		Pawn p = pawn;
		Job job = base.job;
		LocalTargetInfo target = job.GetTarget(buildingIndex);
		return p.Reserve(target, job, 1, -1, null, errorOnFailed);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Passion passion = Passion.None;
		float skillGainFactor = 0f;
		float statValue = pawn.GetStatValue(StatDefOf.ResearchSpeed);
		int studyDuration = (int)Math.Round(1200f / statValue);
		yield return Toils_Reserve.Reserve(buildingIndex);
		yield return Toils_Goto.GotoCell(buildingIndex, PathEndMode.InteractionCell).FailOnDestroyedOrNull(buildingIndex);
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
				Building_OffWorldStargate building_OffWorldStargate = base.TargetThingA as Building_OffWorldStargate;
				building_OffWorldStargate.studyCounter++;
				if (building_OffWorldStargate.studyCounter >= 100)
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
					string studyReportHeader = string.Concat("   ", pawn.Name.ToStringShort, "AncientStargate_Report1".Translate(), str.CapitalizeFirst(), "AncientStargate_Report2".Translate(), GenDate.DateFullStringAt(GenDate.TickGameToAbs(startTick), location), "Researcher".Translate(), pawn.Name.ToStringFull, "\n\n");
					building_OffWorldStargate.DisplayStudyReport(studyReportHeader);
					building_OffWorldStargate.def.label = "AncientStargate".Translate();
					building_OffWorldStargate.reverseEngineeringState = Building_OffWorldStargate.ReverseEngineeringState.StudyCompleted;
					Building_OffWorldStargate.studyIsCompleted = true;
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		yield return Toils_Reserve.Release(buildingIndex);
	}
}


