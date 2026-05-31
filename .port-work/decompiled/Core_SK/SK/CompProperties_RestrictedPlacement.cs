using System.Collections.Generic;
using Verse;

namespace SK;

public class CompProperties_RestrictedPlacement : CompProperties
{
	public int MaxCount = -1;

	public bool IncludeRoughStone;

	public bool IncludeSmoothStone;

	public List<TerrainDef> terrainDefs;

	public List<ThingDef> thingDefs;

	[Unsaved(false)]
	private List<TerrainDef> restrictedTerrain;

	private List<ThingDef> restrictedThing;

	public List<TerrainDef> RestrictedTerrain
	{
		get
		{
			if (restrictedTerrain == null)
			{
				restrictedTerrain = new List<TerrainDef>();
				if (!terrainDefs.NullOrEmpty())
				{
					restrictedTerrain.AddRangeUnique(terrainDefs);
				}
				if (IncludeRoughStone)
				{
					List<TerrainDef> list = DefDatabase<TerrainDef>.AllDefsListForReading.FindAll((TerrainDef t) => t.defName.Contains("_Rough"));
					if (!list.NullOrEmpty())
					{
						restrictedTerrain.AddRangeUnique(list);
					}
				}
				if (IncludeSmoothStone)
				{
					List<TerrainDef> list2 = DefDatabase<TerrainDef>.AllDefsListForReading.FindAll((TerrainDef t) => t.defName.Contains("_Smooth"));
					if (!list2.NullOrEmpty())
					{
						restrictedTerrain.AddRangeUnique(list2);
					}
				}
			}
			return restrictedTerrain;
		}
	}

	public List<ThingDef> RestrictedThing
	{
		get
		{
			if (restrictedThing == null)
			{
				restrictedThing = new List<ThingDef>();
				if (!thingDefs.NullOrEmpty())
				{
					restrictedThing.AddRangeUnique(thingDefs);
				}
			}
			return restrictedThing;
		}
	}

	public CompProperties_RestrictedPlacement()
	{
		compClass = typeof(CompRestrictedPlacement);
	}
}


