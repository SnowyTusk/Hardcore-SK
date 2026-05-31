using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

internal static class MentalState_PleaseJustGiveUpWhenSocialFighting
{
	private const float PainThreshStop = 0.6f;

	private const float TorsoHPThresh = 4f;

	private const float AnyPartHPThreshFraction = 0.15f;

	private const float ChanceStopFightingLover = 0.85f;

	public static bool CanPawnFightWithCurrentHealth(Pawn pawn)
	{
		BodyPartRecord corePart = pawn.RaceProps.body.corePart;
		if (pawn.health.hediffSet.GetPartHealth(corePart) < 4f)
		{
			return false;
		}
		foreach (BodyPartRecord injuredPart in pawn.health.hediffSet.GetInjuredParts())
		{
			if (!injuredPart.IsCorePart)
			{
				float partHealth = pawn.health.hediffSet.GetPartHealth(injuredPart);
				float maxHealth = injuredPart.def.GetMaxHealth(pawn);
				if (partHealth / maxHealth <= 0.15f)
				{
					return false;
				}
			}
		}
		foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
		{
			if (hediff.def == HediffDefOf.MissingBodyPart && hediff.Bleeding)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsOtherPawnSocialFightingWithMe(Pawn me, Pawn otherPawn)
	{
		if (!otherPawn.InMentalState)
		{
			return false;
		}
		return otherPawn.MentalState is MentalState_SocialFighting mentalState_SocialFighting && mentalState_SocialFighting.otherPawn == me;
	}
}


