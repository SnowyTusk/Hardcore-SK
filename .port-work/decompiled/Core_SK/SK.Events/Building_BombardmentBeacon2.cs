using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK.Events;

internal class Building_BombardmentBeacon2 : Building
{
	public Map map;

	public bool check;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		this.map = map;
		bool flag = !map.IsPlayerHome && map.info.parent is Settlement && !Find.FactionManager.AllFactionsVisible.ToList().Any((Faction x) => x.def.defName.Equals("Orassan") && x.HostileTo(Faction.OfPlayer));
		check = flag;
		BombardmentChecker.beacons.Add(this);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.Look(ref map, "BombardmentReference");
		Scribe_Values.Look(ref check, "BombardmentCheck", defaultValue: false);
	}
}


