using Verse;

namespace SkyMind;

public static class SpecialStatic
{
	private static int delay = 0;

	private static int maxDelay = 3;

	private static bool enemyCamperFound = false;

	public static bool EnemyCamperFound(Pawn pawn, Thing target)
	{
		if (target == null)
		{
			return false;
		}
		delay++;
		if (delay >= maxDelay || !enemyCamperFound)
		{
			enemyCamperFound = AdvancedAI.EnemyBehindDefensivePosition(pawn, target.Position, 3f, out var _);
			delay = 0;
			return enemyCamperFound;
		}
		return enemyCamperFound;
	}
}

