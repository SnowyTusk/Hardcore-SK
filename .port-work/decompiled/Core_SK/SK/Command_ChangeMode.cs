using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Command_ChangeMode : Command
{
	public Func<int> Mode;

	public Action toggleAction;

	public SoundDef turnOnSound = SoundDefOf.Checkbox_TurnedOn;

	public override SoundDef CurActivateSound => turnOnSound;

	public string Abbrevs(int a)
	{
		string text = "";
		return a switch
		{
			1 => "PS", 
			2 => "NM", 
			3 => "FC", 
			_ => "PS", 
		};
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		toggleAction();
	}

	public override GizmoResult GizmoOnGUI(Vector2 loc, float maxWidth, GizmoRenderParms parms)
	{
		GizmoResult result = base.GizmoOnGUI(loc, GetWidth(maxWidth), parms);
		Rect rect = new Rect(loc.x, loc.y, GetWidth(maxWidth), 75f);
		Rect rect2 = new Rect(rect.x + rect.width - 24f, rect.y, 24f, 24f);
		string label = Abbrevs(Mode()).ToString();
		Widgets.Label(rect2, label);
		return result;
	}

	public override bool InheritInteractionsFrom(Gizmo other)
	{
		if (other is Command_ChangeMode command_ChangeMode)
		{
			return command_ChangeMode.Mode() == Mode();
		}
		return false;
	}
}


