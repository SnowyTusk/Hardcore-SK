using RimWorld;
using Verse.AI;

namespace SK;

public class MentalState_Apathy : MentalState
{
	public override RandomSocialMode SocialModeMax()
	{
		return RandomSocialMode.Quiet;
	}
}


