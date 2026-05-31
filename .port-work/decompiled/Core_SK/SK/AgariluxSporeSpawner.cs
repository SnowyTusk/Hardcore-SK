using RimWorld;
using Verse;

namespace SK;

public class AgariluxSporeSpawner : Building
{
	public ClusterPlant_Gleamcap parent;

	public const int sporeEffectRadius = 5;

	public const int minSporeSpawningDurationInTicks = 1200;

	public const int maxSporeSpawningDurationInTicks = 3600;

	public int sporeSpawnEndTick;

	public int nextSporeThrowTick;

	public int nextNearbyPawnCheckTick;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		sporeSpawnEndTick = Find.TickManager.TicksGame + Rand.RangeInclusive(1200, 3600);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref sporeSpawnEndTick, "sporeSpawnEndTick", 0);
		Scribe_References.Look(ref parent, "parentGleamcap");
	}

	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame > nextSporeThrowTick)
		{
			nextSporeThrowTick = Find.TickManager.TicksGame + 10;
			FleckMaker.ThrowDustPuff(this.TrueCenter(), base.Map, Rand.Value);
		}
		if (Find.TickManager.TicksGame > nextNearbyPawnCheckTick)
		{
			nextNearbyPawnCheckTick = Find.TickManager.TicksGame + 60;
			foreach (Pawn allPawn in base.Map.mapPawns.AllPawns)
			{
				if (allPawn.Position.InHorDistOf(base.Position, 5f) && allPawn.health != null)
				{
					allPawn.health.AddHediff(HediffDefOfLocal.HediffAgariluxSmoke);
				}
			}
		}
		if (Find.TickManager.TicksGame > sporeSpawnEndTick)
		{
			parent.sporeSpawner = null;
			Destroy();
		}
	}
}


