using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_HaulPriority : Designator
{

	public Designator_HaulPriority()
	{
		defaultLabel = "IncHaulPriorityLabel".Translate();
		defaultDesc = "IncHaulPriorityDesc".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Haulmisc");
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
		if (base.Map.designationManager.DesignationOn(misc, DefDatabase<DesignationDef>.GetNamed("Haulprioritymisc")) != null)
		{
			return "AlreadyDesignated".Translate();
		}
		if (base.Map.designationManager.DesignationOn(misc, DefDatabase<DesignationDef>.GetNamed("Haulpriorityhighpriorityoverride")) != null)
		{
			return "PlsCancelOD".Translate();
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

	public override void DesignateThing(Thing t)
	{
		if (t.def.alwaysHaulable)
		{
			base.Map.designationManager.AddDesignation(new Designation(t, DefDatabase<DesignationDef>.GetNamed("Haulprioritymisc")));
		}
		else if (t.def.EverHaulable)
		{
			base.Map.designationManager.AddDesignation(new Designation(t, DesignationDefOf.Haul));
			base.Map.designationManager.AddDesignation(new Designation(t, DefDatabase<DesignationDef>.GetNamed("Haulprioritymisc")));
		}
	}

	public override void SelectedUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}


