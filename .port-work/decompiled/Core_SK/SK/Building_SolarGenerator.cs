using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_SolarGenerator : Building
{
	private string FramePath = "Things/Building/Power/SolarCollector/SolarCollector_anim";

	private static int FrameCount = 12;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	protected CompBreakdownable breakdownableComp;

	private CompGlower glowerComp;

	private CompPowerTrader powerComp;

	private int ticksSinceUpdate;

	public int updateEveryXTicks = 50;

	private bool SunGlare
	{
		get
		{
			if ((double)base.Map.skyManager.CurSkyGlow > 0.1)
			{
				return !base.Map.roofGrid.Roofed(base.Position);
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		breakdownableComp = GetComp<CompBreakdownable>();
		glowerComp = this.TryGetComp<CompGlower>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(AnimFrame);
	}

	public override void ExposeData()
	{
		base.ExposeData();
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

	public void handleAnimation()
	{
		float num = GenLocalDate.DayPercent(base.Map);
		if ((double)num >= 0.15 && (double)num < 0.25)
		{
			TexMain = TexResFrames[0];
		}
		else if ((double)num >= 0.25 && (double)num < 0.3)
		{
			TexMain = TexResFrames[1];
		}
		else if ((double)num >= 0.3 && (double)num < 0.35)
		{
			TexMain = TexResFrames[2];
		}
		else if ((double)num >= 0.35 && (double)num < 0.4)
		{
			TexMain = TexResFrames[3];
		}
		else if ((double)num >= 0.4 && (double)num < 0.45)
		{
			TexMain = TexResFrames[4];
		}
		else if ((double)num >= 0.45 && (double)num < 0.5)
		{
			TexMain = TexResFrames[5];
		}
		else if ((double)num >= 0.5 && (double)num < 0.55)
		{
			TexMain = TexResFrames[6];
		}
		else if ((double)num >= 0.55 && (double)num < 0.6)
		{
			TexMain = TexResFrames[7];
		}
		else if ((double)num >= 0.6 && (double)num < 0.65)
		{
			TexMain = TexResFrames[8];
		}
		else if ((double)num >= 0.65 && (double)num < 0.7)
		{
			TexMain = TexResFrames[9];
		}
		else if ((double)num >= 0.7 && (double)num < 0.75)
		{
			TexMain = TexResFrames[10];
		}
		else if ((double)num >= 0.75 && (double)num < 0.85)
		{
			TexMain = TexResFrames[11];
		}
		if (TexMain != null)
		{
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		ticksSinceUpdate++;
		if (ticksSinceUpdate >= updateEveryXTicks)
		{
			if (SunGlare)
			{
				glowerComp.ReceiveCompSignal("PowerTurnedOn");
				handleAnimation();
			}
			else
			{
				glowerComp.ReceiveCompSignal("PowerTurnedOff");
			}
			ticksSinceUpdate = 0;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && SunGlare)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(4f, 1f, 4f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


