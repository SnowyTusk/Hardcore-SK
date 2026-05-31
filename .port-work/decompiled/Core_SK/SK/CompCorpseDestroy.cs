using Verse;

namespace SK;

public class CompCorpseDestroy : ThingComp
{
	public int tickdestroy;

	public CompProperties_CorpseDestroy Props => (CompProperties_CorpseDestroy)props;

	public Corpse corpse => parent as Corpse;

	public override void CompTick()
	{
		base.CompTick();
		if (corpse != null && !corpse.Destroyed)
		{
			tickdestroy++;
			if (tickdestroy >= Props.ticksToDestroy)
			{
				ToDestroy(parent.MapHeld);
			}
		}
	}

	protected void ToDestroy(Map map)
	{
		if (map != null && parent.SpawnedOrAnyParentSpawned && !parent.Destroyed)
		{
			parent.Destroy();
		}
	}
}


