using Verse;

namespace SK;

public class ResearchMod_MobileMineralSonar : ResearchMod
{
	public override void Apply()
	{
		Building_MobileMineralSonar.TryUpdateScanParameters();
	}
}


