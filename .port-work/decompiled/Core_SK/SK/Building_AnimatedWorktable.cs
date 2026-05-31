using System.Linq;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_AnimatedWorktable : Building_WorkTable_HeatPushAdvanced
{
	private string FramePath = "null";

	private string AnimationType = "standart";

	private int FrameCount = 6;

	private int timer;

	private int cycle;

	private int multispeed = 5;

	private Graphic[] TexResFrames;

	private Graphic TexMain;

	private void SetWorkVariables()
	{
		ThingDef_AnimatedWorktable thingDef_AnimatedWorktable = (ThingDef_AnimatedWorktable)def;
		FramePath = thingDef_AnimatedWorktable.FramePath;
		AnimationType = thingDef_AnimatedWorktable.AnimationType;
		FrameCount = thingDef_AnimatedWorktable.FrameCount;
		multispeed = thingDef_AnimatedWorktable.multispeed;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		SetWorkVariables();
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		SetWorkVariables();
		LongEventHandler.ExecuteWhenFinished(AnimFrame);
	}

	public void AnimFrame()
	{
		if (def.graphic is Graphic_Single)
		{
			Graphic[] texResFrames = new Graphic_Single[FrameCount];
			TexResFrames = texResFrames;
			for (int i = 0; i < FrameCount; i++)
			{
				TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
				TexResFrames[i].drawSize = def.graphicData.drawSize;
			}
		}
		if (def.graphic is Graphic_Multi)
		{
			Graphic[] texResFrames = new Graphic_Multi[FrameCount];
			TexResFrames = texResFrames;
			for (int j = 0; j < FrameCount; j++)
			{
				TexResFrames[j] = GraphicDatabase.Get<Graphic_Multi>(FramePath + (j + 1), def.graphicData.Graphic.Shader);
				TexResFrames[j].drawSize = def.graphicData.drawSize;
			}
		}
	}

	public override void UsedThisTick()
	{
		base.UsedThisTick();
		handleAnimation();
		if (AnimationType == "standart")
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				timer = 0;
			}
		}
		if (AnimationType == "revert")
		{
			if (cycle == 0 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (cycle == 1 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer--;
			}
			if (timer >= TexResFrames.Count() * multispeed)
			{
				cycle = 1;
			}
		}
	}

	private void handleAnimation()
	{
		if (timer >= TexResFrames.Count() * multispeed)
		{
			return;
		}
		if (AnimationType == "standart")
		{
			int num = timer / multispeed;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
		if (AnimationType == "revert")
		{
			if (timer <= 0)
			{
				cycle = 0;
			}
			int num2 = timer / multispeed;
			TexMain = TexResFrames[num2];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && base.ManuallyOperated)
		{
			Mesh mesh = TexMain.MeshAt(base.Rotation);
			Material material = TexMain.MatAt(base.Rotation);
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


