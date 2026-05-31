using RimWorld;
using Verse;

namespace SK;

public class Building_FishingPierSpawner : Building_WorkTable
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		Destroy();
		ThingDef stuff = null;
		if (def.MadeFromStuff)
		{
			stuff = base.Stuff;
		}
		Building_FishingPier obj = ThingMaker.MakeThing(Util_FishIndustry.FishingPierDef, stuff) as Building_FishingPier;
		IntVec3 loc = base.Position + new IntVec3(0, 0, 0).RotatedBy(base.Rotation);
		GenSpawn.Spawn(obj, loc, map, base.Rotation);
		obj.SetFactionDirect(base.Faction);
	}
}


