using Verse;

namespace SK;

public class IncidentParms_NuclearStrike : IExposable
{
	public IntVec3 fallTarget;

	public int fall;

	public void ExposeData()
	{
		Scribe_Values.Look(ref fallTarget, "fallTarget");
		Scribe_Values.Look(ref fall, "fall", 0);
	}
}


