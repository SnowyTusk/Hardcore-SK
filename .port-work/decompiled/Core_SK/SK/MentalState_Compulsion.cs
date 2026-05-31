using RimWorld;
using Verse.AI;

namespace SK;

public class MentalState_Compulsion : MentalState
{
	public override RandomSocialMode SocialModeMax()
	{
		return RandomSocialMode.Off;
	}
}


