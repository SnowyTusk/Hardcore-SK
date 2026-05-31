using System.Linq;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Crematorium : Building_WorkTable_HeatPushAdvanced
{
	private string FramePath = "Things/Building/Production/Crematorium/Crematorium_anim";

	private static int FrameCount = 6;

	private int timer;

	private int cycle;

	private const int multispeed = 7;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		LongEventHandler.ExecuteWhenFinished(CrematoriumFrame);
	}

	public void CrematoriumFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
	}

	public override void UsedThisTick()
	{
		base.UsedThisTick();
		if (cycle == 0 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer++;
		}
		if (cycle == 1 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer--;
		}
		if (timer >= TexResFrames.Count() * 7)
		{
			cycle = 1;
		}
		handleAnimation();
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 7)
		{
			if (timer <= 0)
			{
				cycle = 0;
			}
			int num = timer / 7;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && base.ManuallyOperated)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(def.size.x, 1f, def.size.z), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


