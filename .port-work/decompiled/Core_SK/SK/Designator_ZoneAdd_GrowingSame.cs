using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Designator_ZoneAdd_GrowingSame : Designator_ZoneAdd_Growing
{
	private IntVec3 startPoint;

	private static readonly Texture2D ico = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate_Growing");

	public Designator_ZoneAdd_GrowingSame()
	{
		zoneTypeToPlace = typeof(Zone_Growing);
		defaultLabel = "UniformGrowZoneLabel".Translate();
		defaultDesc = "UniformGrowZoneDesc".Translate();
		icon = ico;
		hotKey = KeyBindingDefOf.Misc12;
		tutorTag = "ZoneAdd_Growing";
	}

	public override void SelectedUpdate()
	{
		base.SelectedUpdate();
		if (Find.Selector.SelectedZone != null && Find.Selector.SelectedZone.GetType() != zoneTypeToPlace)
		{
			Find.Selector.Deselect(Find.Selector.SelectedZone);
		}
		if (Input.GetMouseButtonDown(0))
		{
			startPoint = UI.MouseCell();
		}
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		if (!base.CanDesignateCell(c).Accepted)
		{
			return false;
		}
		if (base.Map.fertilityGrid.FertilityAt(c) != base.Map.fertilityGrid.FertilityAt(startPoint))
		{
			return false;
		}
		return true;
	}
}


