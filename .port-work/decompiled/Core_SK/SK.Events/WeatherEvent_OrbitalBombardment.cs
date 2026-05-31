using RimWorld;
using Verse;

namespace SK.Events;

public class WeatherEvent_OrbitalBombardment : WeatherEvent_LightningFlash
{
	private Faction faction;

	private Faction enemyFaction;

	public WeatherEvent_OrbitalBombardment(Map map, Faction faction, Faction enemyFaction)
		: base(map)
	{
		this.faction = faction;
		this.enemyFaction = enemyFaction;
	}

	public static void MakeOrbitalStrikeAt(IntVec3 loc, Map map)
	{
		GenSpawn.Spawn((OrbitalStrikeIncoming)ThingMaker.MakeThing(ThingDefOfLocal.OrbitalStrikeIncoming), loc, map);
	}

	public override void FireEvent()
	{
		base.FireEvent();
		_ = IntVec3.Invalid;
		if (faction != null && map.mapPawns.SpawnedPawnsInFaction(faction).Count > 0)
		{
			MakeOrbitalStrikeAt(OrbitalStrikeHelper.TargetFinder(map, enemyFaction), map);
		}
	}
}


