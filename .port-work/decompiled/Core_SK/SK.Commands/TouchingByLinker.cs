using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Commands;

public class TouchingByLinker : Command
{
	private readonly Thing parentThing;

	private readonly Action_OnThings ClickLeft;

	private readonly Action_OnThings ClickRight;

	public override string Desc
	{
		get
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (ClickLeft != null && parentThing.Position.IsInRoom(parentThing.Map))
			{
				stringBuilder.Append("SK_CommandGroupOfThingsLClick".Translate());
				flag = true;
			}
			if (ClickRight != null)
			{
				if (flag)
				{
					stringBuilder.AppendLine(";");
				}
				stringBuilder.Append("SK_CommandGroupOfThingsRClick".Translate());
			}
			return stringBuilder.ToString();
		}
	}

	public override SoundDef CurActivateSound => SoundDefOf.Click;

	public TouchingByLinker(Thing parent, Texture2D designatorIcon, Action_OnThings LeftClick = null, Action_OnThings RightClick = null)
	{
		parentThing = parent;
		icon = designatorIcon;
		ClickLeft = LeftClick;
		ClickRight = RightClick;
		defaultDesc = Desc;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SK_CommandGroupOfThingsByLinkerLabel".Translate(), parent.def.label);
		defaultLabel = stringBuilder.ToString();
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		if (parentThing.IsSameGraphicLinkerTouching())
		{
			if (ClickLeft != null && ev.button == 0 && parentThing.Position.IsInRoom(parentThing.Map))
			{
				ClickLeft(parentThing.ListSameGraphicLinkerTouching(RoomBound: true));
			}
			else if (ClickRight != null && ev.button == 1)
			{
				ClickRight(parentThing.ListSameGraphicLinkerTouching());
			}
		}
	}
}


