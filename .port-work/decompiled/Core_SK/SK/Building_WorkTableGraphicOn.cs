using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_WorkTableGraphicOn : Building_WorkTable
{
	public bool DisabledGraphicOn;

	public bool ManuallyOperated
	{
		get
		{
			if (base.Map == null)
			{
				return false;
			}
			Pawn pawn = base.Map.thingGrid.ThingAt<Pawn>(InteractionCell);
			if (pawn != null && !pawn.pather.Moving && pawn.CurJob != null && pawn.CurJob.targetA != null && pawn.CurJob.targetA.HasThing && pawn.CurJob.targetA.Thing == this)
			{
				return pawn.RaceProps.Humanlike;
			}
			return false;
		}
	}

	public string GraphicOnPath => def.graphic.path + "_on";

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		LongEventHandler.ExecuteWhenFinished(FindTexture);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref DisabledGraphicOn, "DisabledGraphicOn", defaultValue: true, forceSave: true);
	}

	public void FindTexture()
	{
		Texture2D texture2D = ContentFinder<Texture2D>.Get(GraphicOnPath + "_north", reportFailure: false);
		DisabledGraphicOn = texture2D == null;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (DisabledGraphicOn || !ManuallyOperated)
		{
			return;
		}
		Graphic graphic = GraphicDatabase.Get<Graphic_Multi>(GraphicOnPath, def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
		if (graphic != null)
		{
			Graphic graphic2 = SK_Utility.GraphicColoredFor(this, graphic);
			Mesh mesh = graphic2.MeshAt(base.Rotation);
			Material material = graphic2.MatAt(base.Rotation);
			if (def.graphic is Graphic_Single)
			{
				Graphics.DrawMesh(mesh, DrawPos + Altitudes.AltIncVect, base.Rotation.AsQuat, material, 0);
			}
			if (def.graphic is Graphic_Multi)
			{
				Graphics.DrawMesh(mesh, DrawPos + Altitudes.AltIncVect, Quaternion.identity, material, 0);
			}
		}
	}
}


