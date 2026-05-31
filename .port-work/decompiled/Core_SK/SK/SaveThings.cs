using System.Collections.Generic;
using Verse;

namespace SK;

internal class SaveThings
{
	public static void save(List<Thing> thingsToSave, string fileLocation, Thing source)
	{
		Scribe.saver.InitSaving(fileLocation, "Stargate");
		Scribe_Collections.Look(ref thingsToSave, "things", LookMode.Deep);
		Scribe.saver.FinalizeSaving();
		Scribe.mode = LoadSaveMode.Inactive;
	}

	public static void load(out List<Thing> thingsToLoad, string fileLocation, Thing currentSource)
	{
		thingsToLoad = null;
		Scribe.loader.InitLoading(fileLocation);
		DeepProfiler.Start("Load non-compressed things");
		Scribe_Collections.Look(ref thingsToLoad, "things", LookMode.Deep);
		DeepProfiler.End();
		Scribe.mode = LoadSaveMode.Inactive;
	}
}


