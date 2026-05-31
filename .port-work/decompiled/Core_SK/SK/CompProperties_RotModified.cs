using Verse;

namespace SK;

public class CompProperties_RotModified : CompProperties
{
	public float rotmodifier = 1f;

	public CompProperties_RotModified()
	{
		compClass = typeof(CompRotModified);
	}
}


