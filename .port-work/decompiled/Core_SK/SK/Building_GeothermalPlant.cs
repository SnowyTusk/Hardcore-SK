using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_GeothermalPlant : Building
{
	private CompPowerTrader powerComp;

	private string FramePath = "Things/Building/Power/GeothermalPlant/GeothermalPlant_anim";

	private static int FrameCount = 4;

	private int timer;

	private const int multispeed = 6;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private bool Powered
	{
		get
		{
			if (breakdownableComp != null)
			{
				return !breakdownableComp.BrokenDown;
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(AnimFrame);
	}

	public void AnimFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame % 250 == 0)
		{
			TickRare();
		}
		if (Powered)
		{
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * 6)
			{
				timer = 0;
			}
			handleAnimation();
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 6)
		{
			int num = timer / 6;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && Powered)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(6f, 1f, 6f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


