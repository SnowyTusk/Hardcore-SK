using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

public class MentalState_SelfHarm : MentalState
{
	public override void PostStart(string reason)
	{
		base.PostStart(reason);
		foreach (BodyPartRecord notMissingPart in pawn.health.hediffSet.GetNotMissingParts())
		{
			if ((double)Rand.Value > 0.7 && (notMissingPart.groups.Contains(BodyPartGroupDefOf.LeftHand) || notMissingPart.groups.Contains(BodyPartGroupDefOf.RightHand)))
			{
				int num = Mathf.RoundToInt(pawn.health.hediffSet.GetPartHealth(notMissingPart) * Rand.Range(0.1f, 0.2f));
				DamageInfo dinfo = new DamageInfo(DamageDefOf.Scratch, (float)num, 50f, -1f, (Thing)pawn, notMissingPart, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
				pawn.TakeDamage(dinfo);
			}
		}
	}

	public override RandomSocialMode SocialModeMax()
	{
		return RandomSocialMode.Off;
	}
}


