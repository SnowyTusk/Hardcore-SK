using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_PlantsHarvestEdibles : Designator_Plants
{
	public Designator_PlantsHarvestEdibles()
	{
		defaultLabel = "DesignatorPlantsHarvestEdibles".Translate();
		defaultDesc = "DesignatorPlantsHarvestEdiblesDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Harvest");
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		useMouseIcon = true;
		soundSucceeded = SoundDefOf.Designate_HarvestPlants;
		designationDef = DesignationDefOf.HarvestPlant;
	}

	public override AcceptanceReport CanDesignateThing(Thing t)
	{
		AcceptanceReport result = base.CanDesignateThing(t);
		if (!result.Accepted)
		{
			return result;
		}
		Plant plant = (Plant)t;
		if (t.def.plant.isStump || !plant.HarvestableNow || plant.LifeStage != PlantLifeStage.Mature || plant.def.plant.harvestedThingDef.ingestible == null || !plant.def.plant.harvestedThingDef.ingestible.HumanEdible)
		{
			return "MessageMustDesignateHarvestableFruits".Translate();
		}
		return true;
	}
}


