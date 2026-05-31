using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_SteamGenerator : Building
{
	private CompPowerTrader powerComp;

	private string FramePath = "Things/Building/Power/SteamGenerator/heatgenerator_anim";

	private static int FrameCount = 12;

	private int timer;

	private const int multispeed = 7;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	protected CompFueled fueledComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private bool Powered
	{
		get
		{
			if (fueledComp != null && fueledComp.ReadyForWork && flickableComp != null && flickableComp.SwitchIsOn && breakdownableComp != null)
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
			if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
			}
			if (timer >= TexResFrames.Count() * 7)
			{
				timer = 0;
			}
			handleAnimation();
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * 7)
		{
			int num = timer / 7;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(2f, 1f, 2f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
		if (TexMain != null && Powered)
		{
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


