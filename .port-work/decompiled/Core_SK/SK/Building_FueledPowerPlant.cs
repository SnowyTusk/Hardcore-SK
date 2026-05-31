using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_FueledPowerPlant : Building
{
	private CompPowerTrader powerComp;

	private string FramePath = "Things/Building/Power/FueledPowerPlant/Fuelpowerplant_motion";

	private static int FrameCount = 10;

	private int timer;

	private int cycle;

	private const int multispeed = 4;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	protected CompFueled fueledComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private bool Powered
	{
		get
		{
			if (fueledComp != null && fueledComp.ReadyForWork && flickableComp != null && flickableComp.SwitchIsOn)
			{
				if (breakdownableComp != null)
				{
					if (breakdownableComp != null)
					{
						return !breakdownableComp.BrokenDown;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		fueledComp = GetComp<CompFueled>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(FueledFrame);
	}

	public void FueledFrame()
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
			if (cycle == 0 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (cycle == 1 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer--;
			}
			if (timer >= TexResFrames.Count() * 4)
			{
				cycle = 1;
			}
			handleAnimation();
		}
		else
		{
			TexMain = TexResFrames[4];
			TexMain.color = base.Graphic.color;
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 4)
		{
			if (timer <= 0)
			{
				cycle = 0;
			}
			int num = timer / 4;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(3f, 1f, 2f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


