using System;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Commands;

public class DefOrThingCompInRoom : Command
{
	private readonly Type parentType;

	private readonly Thing parentThing;

	public string LabelByDef;

	public string LabelByThingComp;

	public Action_OnThings ClickByDef;

	public Action_OnThings ClickByThingComp;

	public override string Desc
	{
		get
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (ClickByDef != null && parentThing.IsSameThingDefInRoom())
			{
				stringBuilder.Append(LabelByDef);
				flag = true;
			}
			if (ClickByThingComp != null && parentThing.IsSameThingCompInRoom(parentType))
			{
				if (flag)
				{
					stringBuilder.AppendLine(";");
				}
				stringBuilder.Append(LabelByThingComp);
			}
			return stringBuilder.ToString();
		}
	}

	public override SoundDef CurActivateSound => SoundDefOf.Click;

	public DefOrThingCompInRoom(Thing parent, Type RequiredType, string label, Texture2D designatorIcon)
	{
		parentThing = parent;
		icon = designatorIcon;
		parentType = RequiredType;
		defaultLabel = label;
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		if (parentThing.Position.IsInRoom(parentThing.Map))
		{
			if (ClickByDef != null && ev.button == 0 && parentThing.IsSameThingDefInRoom())
			{
				ClickByDef(parentThing.ListSameThingDefInRoom());
			}
			else if (ClickByThingComp != null && ev.button == 1 && parentThing.IsSameThingCompInRoom(parentType))
			{
				ClickByThingComp(parentThing.ListSameThingCompInRoom(parentType));
			}
		}
	}
}


