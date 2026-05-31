using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public abstract class Designator_Collect : Designator
{
	public DesignationDef designationDef;

	public List<TerrainDef> allowedTerrain;

	public override bool DragDrawMeasurements => true;

	public Designator_Collect()
	{
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		soundSucceeded = SoundDefOf.Designate_HarvestPlants;
		activateSound = SoundDefOf.Click;
		useMouseIcon = true;
	}

	public override void SelectedUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 loc)
	{
		if (!loc.InBounds(base.Map))
		{
			return false;
		}
		if (loc.Fogged(base.Map))
		{
			return false;
		}
		if (base.Map.designationManager.DesignationAt(loc, designationDef) != null)
		{
			return false;
		}
		if (!allowedTerrain.Contains(base.Map.terrainGrid.TerrainAt(loc)))
		{
			return "WrongTerrainType".Translate();
		}
		return AcceptanceReport.WasAccepted;
	}

	public override void DesignateSingleCell(IntVec3 c)
	{
		base.Map.designationManager.AddDesignation(new Designation(c, designationDef));
	}
}


