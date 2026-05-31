using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_PlantGrowerLinked : Building_PlantGrower
{
	protected static Texture2D applyToWholeRoomGizmoIcon = ContentFinder<Texture2D>.Get("UI/Commands/PasteSettings");

	public CompRefuelable refuelable;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		refuelable = GetComp<CompRefuelable>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (!this.IsHashIntervalTick(250))
		{
			TickRare();
		}
	}

	public override void TickRare()
	{
		if (refuelable == null || !((double)refuelable.FuelPercentOfMax > 9.999999747378752E-05))
		{
			base.TickRare();
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		int num = 700000300;
		List<Gizmo> list = new List<Gizmo>();
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			list.Add(gizmo);
		}
		if (base.Faction != Faction.OfPlayer)
		{
			return list;
		}
		Command_Action command_Action = new Command_Action();
		command_Action.icon = applyToWholeRoomGizmoIcon;
		command_Action.defaultDesc = "PGLDesc".Translate();
		command_Action.defaultLabel = "PGLLabel".Translate();
		command_Action.activateSound = SoundDefOf.Click;
		command_Action.action = ApplyPlantDefToWholeRoom;
		command_Action.groupKey = num + 1;
		list.Add(command_Action);
		return list;
	}

	public void ApplyPlantDefToWholeRoom()
	{
		Room room = base.Position.GetRoom(base.Map);
		if (room == null)
		{
			return;
		}
		ThingDef thingDef = GetPlantDefToGrow();
		foreach (Thing containedAndAdjacentThing in room.ContainedAndAdjacentThings)
		{
			if (containedAndAdjacentThing != this)
			{
				if (containedAndAdjacentThing.def == ThingDefOfLocal.HydroponicsBasin)
				{
					(containedAndAdjacentThing as Building_PlantGrower).SetPlantDefToGrow(thingDef);
				}
				if (containedAndAdjacentThing.def == ThingDefOfLocal.NewHydroponicsBasin)
				{
					(containedAndAdjacentThing as Building_PlantGrower).SetPlantDefToGrow(thingDef);
				}
				if (containedAndAdjacentThing.def == ThingDefOfLocal.ClutterAlloyHydroponicsBasinVS)
				{
					(containedAndAdjacentThing as Building_PlantGrower).SetPlantDefToGrow(thingDef);
				}
				if (containedAndAdjacentThing.def == ThingDefOfLocal.Agrarian)
				{
					(containedAndAdjacentThing as Building_PlantGrower).SetPlantDefToGrow(thingDef);
				}
				if (containedAndAdjacentThing.def == ThingDefOfLocal.PrimitiveHydroponic)
				{
					(containedAndAdjacentThing as Building_PlantGrower).SetPlantDefToGrow(thingDef);
				}
			}
		}
	}
}


