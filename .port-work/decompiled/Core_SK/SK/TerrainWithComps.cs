using System;
using System.Collections.Generic;
using Verse;

namespace SK;

public class TerrainWithComps : TerrainDef
{
	public List<CompProperties> comps = new List<CompProperties>();

	public CompProperties GetCompProperties(Type compType)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			if (comps[i].compClass == compType)
			{
				return comps[i];
			}
		}
		return null;
	}
}


