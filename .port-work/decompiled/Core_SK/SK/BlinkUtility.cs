using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public static class BlinkUtility
{
	public static int CategoryMultiplier(QualityCategory quality)
	{
		return quality switch
		{
			QualityCategory.Awful => 2, 
			QualityCategory.Poor => 2, 
			QualityCategory.Normal => 3, 
			QualityCategory.Good => 4, 
			QualityCategory.Excellent => 5, 
			QualityCategory.Masterwork => 6, 
			QualityCategory.Legendary => 7, 
			_ => 3, 
		};
	}

	public static void Blink(Pawn wearer, IntVec3 direct, CompQuality compQuality)
	{
		Map mapHeld = wearer.MapHeld;
		int num = 3;
		if (compQuality != null)
		{
			num = CategoryMultiplier(compQuality.Quality);
		}
		if (direct.x + direct.z == 1 || direct.x + direct.z == -1)
		{
			num++;
		}
		for (int i = 1; i < num; i++)
		{
			IntVec3 intVec = wearer.Position + direct;
			if (intVec.Impassable(mapHeld))
			{
				break;
			}
			if (intVec.InBounds(mapHeld))
			{
				wearer.Position = intVec;
			}
		}
		wearer.jobs.EndCurrentJob(JobCondition.Ongoing);
	}
}


