using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_DeconstructPowerConduit : Designator_Deconstruct
{
	public override void DesignateThing(Thing t)
	{
		if (t.def.CanHaveFaction && t.Faction != Faction.OfPlayer)
		{
			t.SetFaction(Faction.OfPlayer);
		}
		if (t.def.IsFrame || t.def.IsBlueprint)
		{
			t.Destroy(DestroyMode.Deconstruct);
		}
		else
		{
			base.Map.designationManager.AddDesignation(new Designation(t, DesignationDefOf.Deconstruct));
		}
	}

	public override AcceptanceReport CanDesignateThing(Thing t)
	{
		return (base.CanDesignateThing(t).Accepted && (t.def == ThingDefOf.PowerConduit || t.def == ThingDefOfLocal.HeavyPowerConduit || t.def == ThingDefOf.HiddenConduit)) || (t is Blueprint_Build && t.def.entityDefToBuild as ThingDef == ThingDefOf.PowerConduit) || t.def.entityDefToBuild as ThingDef == ThingDefOfLocal.HeavyPowerConduit || t.def.entityDefToBuild as ThingDef == ThingDefOf.HiddenConduit;
	}

	public override void SelectedUpdate()
	{
		base.SelectedUpdate();
		OverlayDrawHandler.DrawPowerGridOverlayThisFrame();
	}

	public Designator_DeconstructPowerConduit()
	{
		defaultLabel = "DeconstructConduitsLabel".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/ConduitDeconstructIcon");
		hotKey = null;
	}
}


