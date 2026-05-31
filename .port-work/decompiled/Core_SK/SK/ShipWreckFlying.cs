using Verse;

namespace SK;

public class ShipWreckFlying : DropPodFlying
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		ticksToImpact = Rand.RangeInclusive(300, 500);
		impactResultThing = (DropPodLanded)ThingMaker.MakeThing(ThingDefOfLocal.ShipWreckLanded);
		(impactResultThing as DropPodLanded).cargo = cargo;
		rotSpeed = 3;
	}
}


