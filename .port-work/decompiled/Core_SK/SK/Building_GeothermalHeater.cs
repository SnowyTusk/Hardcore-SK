using RimWorld;
using Verse;

namespace SK;

public class Building_GeothermalHeater : Building
{
	private int Burnticks = 50;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (base.Map.thingGrid.ThingAt(base.Position, ThingDefOf.SteamGeyser) != null)
		{
			base.Map.thingGrid.ThingAt(base.Position, ThingDefOf.SteamGeyser).DeSpawn();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (--Burnticks == 0)
		{
			FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted(), base.Map, 1f);
			Burnticks = 50;
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		GenSpawn.Spawn(ThingDefOf.SteamGeyser, base.Position, Find.CurrentMap);
	}
}


