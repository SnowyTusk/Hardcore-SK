using UnityEngine;
using Verse;

namespace SK;

public class Command_AnimalPawnJumper : Command_VerbTarget
{
	private readonly CompPawnJumper comp;

	public Color? overrideColor;

	public override Color IconDrawColor => overrideColor ?? base.IconDrawColor;

	public Command_AnimalPawnJumper(CompPawnJumper comp)
	{
		this.comp = comp;
	}

	public override void GizmoUpdateOnMouseover()
	{
		verb.DrawHighlight(verb.caster);
	}

	public override bool GroupsWith(Gizmo other)
	{
		if (!((Command)this).GroupsWith(other))
		{
			return false;
		}
		if (!(other is Command_AnimalPawnJumper command_AnimalPawnJumper))
		{
			return false;
		}
		return comp.parent.def == command_AnimalPawnJumper.comp.parent.def;
	}
}


