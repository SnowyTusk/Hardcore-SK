using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_PlantsChopWood : Designator_PlantsHarvestWood
{
	public Designator_PlantsChopWood()
	{
		defaultLabel = "ChopWoodLabel".Translate();
		defaultDesc = "ChopWoodDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/HarvestWood");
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
		if (plant.LifeStage != PlantLifeStage.Mature || !plant.def.plant.IsTree || t.def.plant.isStump)
		{
			return "MessageMustDesignateHarvestableWood".Translate();
		}
		return true;
	}
}


