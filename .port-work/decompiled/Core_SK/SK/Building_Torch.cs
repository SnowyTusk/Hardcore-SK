using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Torch : Building_WorkTable
{
	private static Graphic FireGraphic = GraphicDatabase.Get<Graphic_Flicker>("Things/Special/Fire", ShaderDatabase.TransparentPostLight, Vector2.one, Color.white);

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		Graphic.Draw(drawLoc, Rot4.North, this);
		FireGraphic.Draw(drawLoc, Rot4.North, this);
	}
}


