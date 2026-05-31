using RimWorld;
using Verse;

namespace SkyMind;

public static class AdvancedAI_Aura
{
	public static SimpleCurve SeverityBySkillCurve = new SimpleCurve
	{
		new CurvePoint(0f, 0f),
		new CurvePoint(16f, 1f)
	};

	public static float AuraLevel(Pawn pawn)
	{
		return SeverityBySkillCurve.Evaluate(pawn.skills.GetSkill(SkillDefOf.Social).Level);
	}

	public static HediffDef AuraHediffDef(Pawn pawn)
	{
		if ((double)Rand.Value > 0.75)
		{
			return HediffDefOfAI.LeaderAvenger;
		}
		if (!AdvancedAI.IsMeleeVerb(pawn))
		{
			return HediffDefOfAI.LeaderWarrior;
		}
		return HediffDefOfAI.LeaderWarlord;
	}
}

