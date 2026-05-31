using Verse;

namespace SK.Events;

public class Ticker_RADcounter : Building
{
	private int bombingtime = 2400;

	private int spawninterval = 30;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref bombingtime, "bombingtime", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (bombingtime > 0)
		{
			bombingtime--;
			spawninterval--;
			if (spawninterval <= 0)
			{
				Thing newThing = ThingMaker.MakeThing(ThingDefOfLocal.CosmicRAD);
				IntVec3 loc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(base.Map) && !base.Map.roofGrid.Roofed(sq) && !base.Map.fogGrid.IsFogged(sq), base.Map);
				GenSpawn.Spawn(newThing, loc, base.Map);
				spawninterval = 30;
			}
		}
		if (bombingtime == 0)
		{
			Destroy();
		}
	}
}


