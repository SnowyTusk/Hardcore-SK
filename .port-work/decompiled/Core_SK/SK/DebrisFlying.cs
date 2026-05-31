using RimWorld;
using Verse;

namespace SK;

public class DebrisFlying : SkyfallerFlying
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		rotSpeed = 20;
		impactResultThing = ThingMaker.MakeThing(ThingDefOf.ChunkSlagSteel);
	}
}


