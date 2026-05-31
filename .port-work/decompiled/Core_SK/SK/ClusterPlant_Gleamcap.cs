using RimWorld;
using Verse;

namespace SK;

public class ClusterPlant_Gleamcap : ClusterPlant
{
	public const float chanceToSpawnSpore = 0.01f;

	public const int minDelayBetweenSporeSpawnInTicks = 30000;

	public int lastSporeSpawnTick;

	public AgariluxSporeSpawner sporeSpawner;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref lastSporeSpawnTick, "lastSporeSpawnTick", 0);
		Scribe_References.Look(ref sporeSpawner, "sporeSpawner");
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (!sporeSpawner.DestroyedOrNull())
		{
			sporeSpawner.Destroy();
		}
		base.Destroy(mode);
	}

	public override void TickLong()
	{
		base.TickLong();
		TrySpawnSporeSpawner();
	}

	public void TrySpawnSporeSpawner()
	{
		bool flag = lastSporeSpawnTick == 0 || Find.TickManager.TicksGame - lastSporeSpawnTick > 30000;
		if (LifeStage == PlantLifeStage.Mature && !base.Dying && !base.isInCryostasis && flag && (Rand.Value < 0.01f || base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Eclipse)))
		{
			lastSporeSpawnTick = Find.TickManager.TicksGame;
			sporeSpawner = ThingMaker.MakeThing(ThingDefOfLocal.AgariluxSporeSpawner) as AgariluxSporeSpawner;
			GenSpawn.Spawn(sporeSpawner, base.Position, base.Map);
			sporeSpawner.parent = this;
		}
	}
}


