using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class MentalState_HungerState : MentalState
{
	public override void PostStart(string reason)
	{
	}

	public override bool ForceHostileTo(Thing t)
	{
		if (t.Faction != null)
		{
			return ForceHostileTo(t.Faction);
		}
		return false;
	}

	public override bool ForceHostileTo(Faction f)
	{
		return f.def.humanlikeFaction;
	}

	public override RandomSocialMode SocialModeMax()
	{
		return RandomSocialMode.Off;
	}
}


