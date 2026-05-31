using Verse;

namespace SK;

public class SandFiller : Building
{
	public static readonly TerrainDef SandDef = TerrainDefOfLocal.Sand;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		base.Map.terrainGrid.SetTerrain(base.Position, SandDef);
		Destroy();
	}
}


