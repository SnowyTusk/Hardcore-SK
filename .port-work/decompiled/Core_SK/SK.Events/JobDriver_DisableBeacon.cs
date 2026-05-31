using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

public class JobDriver_DisableBeacon : JobDriver
{
	public const int chanceToSucceedPerResearchLevel = 6;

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
		yield return Toils_Reserve.Reserve(terraformerIndex);
		yield return Toils_Goto.GotoCell(terraformerIndex, PathEndMode.InteractionCell).FailOnDestroyedOrNull(terraformerIndex);
		yield return Toils_General.Wait(1500).FailOnDestroyedOrNull(terraformerIndex);
		yield return new Toil
		{
			initAction = delegate
			{
				string text = "";
				string text2 = "";
				float num = 1f;
				int num2 = 0;
				LetterDef negativeEvent = LetterDefOf.NegativeEvent;
				Building_MechanoidTerraformer building_MechanoidTerraformer = base.TargetThingA as Building_MechanoidTerraformer;
				building_MechanoidTerraformer.invasionIsDone = true;
				string text3 = "it".Translate();
				string text4 = "it".Translate();
				string text5 = "its".Translate();
				if (pawn.gender == Gender.Female)
				{
					text3 = "she".Translate();
					text5 = "her".Translate();
					text4 = "her".Translate();
				}
				else if (pawn.gender == Gender.Male)
				{
					text3 = "he".Translate();
					text5 = "his".Translate();
					text4 = "him".Translate();
				}
				if (pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled || pawn.skills.GetSkill(SkillDefOf.Intellectual).Level < 3)
				{
					text = "Invasion".Translate();
					text2 = string.Concat("   ", pawn.Name.ToStringShort, "try_to_diable".Translate(), text5, "bigpassion".Translate(), text3.CapitalizeFirst(), "button_press".Translate());
					num = 1.4f;
					num2 = 5;
					negativeEvent = LetterDefOf.NegativeEvent;
				}
				else if (pawn.skills.GetSkill(SkillDefOf.Intellectual).Level == 20)
				{
					text = "Beacondisabled".Translate();
					text2 = string.Concat("   ", pawn.Name.ToStringShort, "real_crack".Translate(), text4, "no_fear".Translate());
					num = 0f;
					num2 = 0;
					negativeEvent = LetterDefOf.PositiveEvent;
				}
				else if (Rand.Value * 100f < (float)(pawn.skills.GetSkill(SkillDefOf.Intellectual).Level * 6))
				{
					text = "Beacondisabled".Translate();
					text2 = string.Concat("Evenif".Translate(), pawn.Name.ToStringShort, "alien_about".Translate(), text3, "success_disabling".Translate());
					num = 0f;
					num2 = 0;
					negativeEvent = LetterDefOf.PositiveEvent;
				}
				else
				{
					text = "Invasion".Translate();
					text2 = string.Concat("   ", pawn.Name.ToStringShort, "some_knowledge".Translate(), text3, "terr_beacon".Translate());
					num = 0.4f;
					num2 = 2;
					negativeEvent = LetterDefOf.NegativeEvent;
				}
				building_MechanoidTerraformer.LaunchInvasion(text, text2, num, num2, negativeEvent);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		yield return Toils_Reserve.Release(terraformerIndex);
	}
}


