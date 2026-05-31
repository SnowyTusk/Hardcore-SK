using System.Collections.Generic;
using Verse;

namespace SK;

public class CompWorktableExtended_Properties : CompProperties
{
	public bool showsIngridients = true;

	public bool autoProcessing = true;

	public List<IntVec3> ingridientCells = new List<IntVec3>();

	public CompWorktableExtended_Properties()
	{
		compClass = typeof(CompWorktableExtended);
	}
}


