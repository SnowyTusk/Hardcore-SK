using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class StripMiner : Designator_Mine
{
	private IntVec3 startPoint;

	private int spacing = 5;

	private int spacingY = 5;

	public StripMiner()
	{
		defaultLabel = "StripMinerLabel".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/StripMine");
		});
		defaultDesc = "StripMinerDesc".Translate();
		useMouseIcon = true;
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		soundSucceeded = SoundDefOf.Designate_Mine;
	}

	public override void SelectedUpdate()
	{
		base.SelectedUpdate();
		if (Input.GetMouseButtonDown(0))
		{
			startPoint = UI.MouseCell();
		}
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		IntVec3 intVec = c - startPoint;
		if (intVec.x % spacing == 0 || intVec.z % spacingY == 0)
		{
			return base.CanDesignateCell(c);
		}
		return AcceptanceReport.WasRejected;
	}

	public override void DrawMouseAttachments()
	{
		base.DrawMouseAttachments();
		checked
		{
			if (Input.GetKeyUp(KeyCode.Alpha8))
			{
				spacingY++;
			}
			if (Input.GetKeyUp(KeyCode.Alpha7))
			{
				spacing++;
			}
			if (Input.GetKeyUp(KeyCode.Alpha5) && spacingY > 1)
			{
				spacing--;
			}
			if (Input.GetKeyUp(KeyCode.Alpha6) && spacing > 1)
			{
				spacingY--;
			}
		}
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		spacing = 5;
		spacingY = 5;
	}
}


