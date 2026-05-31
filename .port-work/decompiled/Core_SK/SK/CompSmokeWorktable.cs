using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class CompSmokeWorktable : ThingComp
{
	public CompFlickable compFlickable;

	public CompFueled compFueled;

	public CompProperties_SmokeWorktable Props => (CompProperties_SmokeWorktable)props;

	public bool IsWorking
	{
		get
		{
			if (parent is Building_WorkTable building_WorkTable)
			{
				if (compFlickable != null && !compFlickable.SwitchIsOn)
				{
					return false;
				}
				if (building_WorkTable.billStack.AnyShouldDoNow && ManuallyOperated)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool ManuallyOperated
	{
		get
		{
			if (parent.Map == null)
			{
				return false;
			}
			Pawn pawn = parent.Map.thingGrid.ThingAt<Pawn>(parent.InteractionCell);
			if (pawn != null && !pawn.pather.Moving && pawn.CurJob != null && pawn.CurJob.targetA != null && pawn.CurJob.targetA.HasThing && pawn.CurJob.targetA.Thing == parent)
			{
				return pawn.RaceProps.Humanlike;
			}
			return false;
		}
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		compFlickable = parent.TryGetComp<CompFlickable>();
		compFueled = parent.TryGetComp<CompFueled>();
	}

	public override void CompTick()
	{
		base.CompTick();
		if (parent.IsHashIntervalTick(60) && compFueled == null)
		{
			SmokeSpawn();
		}
	}

	public void SmokeSpawn()
	{
		if (!Props.smokeEnabled)
		{
			return;
		}
		if (IsWorking)
		{
			int num = parent.def.size.x * parent.def.size.z;
			int num2 = ((Props.smokeDensity > num || Props.smokeDensity < 0) ? num : Props.smokeDensity);
			if (num2 > 1)
			{
				if (smokeInCells(parent).Count < num2)
				{
					IntVec3 intVec = cellSelector(parent);
					if (intVec != IntVec3.Invalid)
					{
						GenSpawn.Spawn(ThingDefOfLocal.SmokeInit, intVec, parent.Map);
					}
				}
			}
			else if (smokeInCells(parent).Count < num2)
			{
				GenSpawn.Spawn(ThingDefOfLocal.SmokeInit, parent.Position, parent.Map);
			}
			return;
		}
		foreach (Thing item in smokeInCells(parent))
		{
			item.Destroy();
		}
	}

	public static List<Thing> smokeInCells(Thing parent)
	{
		List<Thing> list = new List<Thing>();
		Thing thing = (from pp in parent.Map.thingGrid.ThingsListAtFast(parent.Position)
			where pp is Building_WorkTable
			select pp).FirstOrDefault();
		if (thing != null)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(thing))
			{
				foreach (Thing item2 in from t in parent.Map.thingGrid.ThingsListAtFast(item)
					where t.def == ThingDefOfLocal.SmokeInit
					select t)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static IntVec3 cellSelector(Thing parent)
	{
		IntVec3 result = IntVec3.Invalid;
		Thing thing = (from pp in parent.Map.thingGrid.ThingsListAtFast(parent.Position)
			where pp is Building_WorkTable
			select pp).FirstOrDefault();
		if (thing != null)
		{
			IEnumerable<IntVec3> enumerable = GenAdj.CellsOccupiedBy(thing);
			if (enumerable.Count() > 1)
			{
				foreach (IntVec3 item in enumerable)
				{
					if (!parent.Map.thingGrid.ThingsListAtFast(item).Any((Thing t) => t.def == ThingDefOfLocal.SmokeInit))
					{
						result = item;
						break;
					}
				}
			}
			else
			{
				result = parent.Position;
			}
		}
		return result;
	}
}


