using RimWorld;
using Verse;

namespace SK;

public class DropPodFlying : SkyfallerFlying
{
	public ActiveTransporterInfo cargo;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		rotSpeed = 7;
		impactResultThing = ThingMaker.MakeThing(ThingDefOfLocal.DropPodLanded);
		cargo.parent = impactResultThing as IThingHolder;
		(impactResultThing as DropPodLanded).cargo = cargo;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.Look(ref cargo, "cargo");
	}
}


