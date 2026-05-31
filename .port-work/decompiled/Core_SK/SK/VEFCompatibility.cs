using Verse;

namespace SK;

internal class VEFCompatibility
{
	public static bool VerbPatch;

	public static void Install()
	{
		VerbPatch = true;
		Log.Message("HSK MVCF patch installed");
	}
}


