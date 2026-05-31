using System;
using Verse;

namespace SK;

public static class Common
{
	public static void SpawnThingDefOfCountAt(ThingDef of, int count, IntVec3 at, Map map)
	{
		while (count > 0)
		{
			Thing thing = ThingMaker.MakeThing(of);
			thing.stackCount = Math.Min(count, of.stackLimit);
			GenSpawn.Spawn(thing, at, map);
			count -= thing.stackCount;
		}
	}

	public static void ReplaceThingWithThingDefOfCount(Thing oldThing, ThingDef of, int count, Map map)
	{
		IntVec3 position = oldThing.Position;
		oldThing.Destroy();
		while (count > 0)
		{
			Thing thing = ThingMaker.MakeThing(of);
			thing.stackCount = Math.Min(count, of.stackLimit);
			GenSpawn.Spawn(thing, position, map);
			count -= thing.stackCount;
		}
	}

	public static void RemoveDesignationDefOfAt(DesignationDef of, IntVec3 at, Map map)
	{
		Designation designation = map.designationManager.DesignationAt(at, of);
		if (designation != null)
		{
			map.designationManager.RemoveDesignation(designation);
		}
	}

	public static void RemoveDesignationDefOfOn(DesignationDef of, Thing on, Map map)
	{
		Designation designation = map.designationManager.DesignationOn(on, of);
		if (designation != null)
		{
			map.designationManager.RemoveDesignation(designation);
		}
	}
}


