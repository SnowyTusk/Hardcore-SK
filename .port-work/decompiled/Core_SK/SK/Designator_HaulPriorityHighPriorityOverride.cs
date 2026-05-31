using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_HaulPriorityHighPriorityOverride : Designator
{

	public Designator_HaulPriorityHighPriorityOverride()
	{
		defaultLabel = "OverHaulPriorityLabel".Translate();
		defaultDesc = "OverHaulPriorityDesc".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Haul");
		});
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		useMouseIcon = true;
		soundSucceeded = SoundDefOf.Designate_Haul;
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		if (!c.InBounds(base.Map) || c.Fogged(base.Map))
		{
			return false;
		}
		Thing misc = SK_Utility.GetMisc(c, base.Map);
		if (misc == null || misc.IsInValidStorage())
		{
			return "NothingTohaul".Translate();
		}
		if (base.Map.designationManager.DesignationOn(misc, DefDatabase<DesignationDef>.GetNamed("Haulpriorityhighpriorityoverride")) != null)
		{
			return "AlreadyHighPriority".Translate();
		}
		AcceptanceReport result = CanDesignateThing(misc);
		if (!result.Accepted)
		{
			return result;
		}
		return true;
	}

	public override void DesignateSingleCell(IntVec3 c)
	{
		DesignateThing(SK_Utility.GetMisc(c, base.Map));
	}

	public override AcceptanceReport CanDesignateThing(Thing t)
	{
		if (!t.def.EverHaulable)
		{
			return false;
		}
		if (t.IsInValidStorage())
		{
			return "MessageAlreadyInStorage".Translate();
		}
		return true;
	}

	public override void DesignateThing(Thing firstHaulable)
	{
		base.Map.designationManager.RemoveAllDesignationsOn(firstHaulable);
		if (firstHaulable.def.alwaysHaulable)
		{
			base.Map.designationManager.AddDesignation(new Designation(firstHaulable, DefDatabase<DesignationDef>.GetNamed("Haulpriorityhighpriorityoverride")));
		}
		else if (firstHaulable.def.EverHaulable)
		{
			base.Map.designationManager.AddDesignation(new Designation(firstHaulable, DesignationDefOf.Haul));
			base.Map.designationManager.AddDesignation(new Designation(firstHaulable, DefDatabase<DesignationDef>.GetNamed("Haulpriorityhighpriorityoverride")));
		}
	}

	public override void SelectedUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}


