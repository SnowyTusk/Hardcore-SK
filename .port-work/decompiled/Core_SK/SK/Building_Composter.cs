using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Building_Composter : Building_Storage
{
	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	public override void TickRare()
	{
		List<Thing> list = base.Map.thingGrid.ThingsListAt(base.Position);
		if (list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.category != ThingCategory.Item || list[i].def == ThingDefOfLocal.Compost)
			{
				continue;
			}
			DamageInfo dinfo = new DamageInfo(DamageDefOf.Rotting, 1f, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true);
			Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.Compost);
			Thing thing2 = list[i];
			int num = thing2.stackCount;
			if (thing2.def.defName.Contains("Corpse"))
			{
				Corpse corpse = thing2 as Corpse;
				if ((corpse.InnerPawn.def.race.Animal || corpse.InnerPawn.def.race.Humanlike) && corpse.InnerPawn.def != ThingDefOfLocal.Mutant_Ogre && corpse.InnerPawn.def != ThingDefOfLocal.Abomination && corpse.InnerPawn.def.defName != "Void" && !SK_Utility.isMechanical(corpse.InnerPawn))
				{
					thing2.TakeDamage(dinfo);
					thing.stackCount = 25;
				}
			}
			else
			{
				thing2.TakeDamage(dinfo);
				thing.stackCount = num;
			}
			if (thing2.HitPoints < 10)
			{
				thing2.Destroy();
				GenSpawn.Spawn(thing, base.Position, base.Map);
			}
		}
	}
}


