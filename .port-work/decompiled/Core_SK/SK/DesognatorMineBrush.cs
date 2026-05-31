using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class DesognatorMineBrush : Designator_Mine
{
	private float radius = ThingDefOf.OrbitalTradeBeacon.specialDisplayRadius;

	private Material CircleMat;

	public DesognatorMineBrush()
	{
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			CircleMat = MaterialPool.MatFrom("UI/CircleTex");
		});
		defaultLabel = "MineBrushLabel".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/MineBrush");
		});
		defaultDesc = "MineBrushDesc".Translate();
		useMouseIcon = true;
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		soundSucceeded = SoundDefOf.Designate_Mine;
	}

	public override void DesignateSingleCell(IntVec3 loc)
	{
		new Designator_Mine().DesignateMultiCell(designateAt(loc));
	}

	private List<IntVec3> designateAt(IntVec3 here)
	{
		return GenRadial.RadialCellsAround(here, radius, useCenter: true).ToList();
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		return AcceptanceReport.WasAccepted;
	}

	public override void DrawMouseAttachments()
	{
		base.DrawMouseAttachments();
		if (Input.GetKeyUp(KeyCode.Q) && radius > 0f)
		{
			radius -= 0.1f;
		}
		if (Input.GetKeyUp(KeyCode.E) && radius < 30f)
		{
			radius += 0.1f;
		}
	}

	public override void SelectedUpdate()
	{
		base.SelectedUpdate();
		IntVec3 pos = UI.MouseCell();
		drawCircle(pos);
	}

	private void drawCircle(IntVec3 pos)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(pos, radius, useCenter: true))
		{
			Graphics.DrawMesh(MeshPool.plane10, item.ToVector3ShiftedWithAltitude(28f), Quaternion.identity, CircleMat, 0);
		}
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		radius = ThingDefOf.OrbitalTradeBeacon.specialDisplayRadius;
	}
}


