using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_XenonIonTurbine : Building
{
	private int Stage;

	private int Work;

	private int Cool;

	private CompGlower glowerComp;

	private CompPowerTrader powerComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private float temperature;

	private float powerpercent;

	private string FramePath = "Things/Building/Power/XenonIonTurbine/XenonIonTurbine_anim";

	private static int FrameCount = 3;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	private const int multispeed = 6;

	private int timer;

	private string FramePath2 = "Things/Building/Power/XenonIonTurbine/XenonIonTurbine_eff";

	private static int FrameCount2 = 7;

	private static Graphic[] TexResFrames2;

	private Graphic TexMain2;

	private bool Powered
	{
		get
		{
			if (powerComp.PowerOn && flickableComp != null && flickableComp.SwitchIsOn && breakdownableComp != null)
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
		glowerComp = GetComp<CompGlower>();
		glowerComp.UpdateLit(base.Map);
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(XIFrame);
	}

	public void XIFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = def.graphicData.drawSize;
		}
		texResFrames = new Graphic_Single[FrameCount2];
		TexResFrames2 = texResFrames;
		for (int j = 0; j < FrameCount2; j++)
		{
			TexResFrames2[j] = GraphicDatabase.Get<Graphic_Single>(FramePath2 + (j + 1), def.graphicData.Graphic.Shader);
			TexResFrames2[j].drawSize = def.graphicData.drawSize;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref Work, "Work", 0);
		Scribe_Values.Look(ref Cool, "Cool", 0);
		Scribe_Values.Look(ref Stage, "Stage", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (!Powered)
		{
			return;
		}
		if (Stage == 0)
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
			Work++;
			glowerComp.ReceiveCompSignal("PowerTurnedOn");
			temperature = ((base.Position.GetTemperature(base.Map) > 0f) ? base.Position.GetTemperature(base.Map) : 0f);
			float num = 7f;
			powerpercent = temperature / 10f;
			if (powerpercent < 100f)
			{
				powerComp.PowerOutput = temperature * num;
			}
			else
			{
				powerComp.PowerOutput = 2000f * num;
			}
			GenTemperature.PushHeat(this, 0f - powerpercent);
			if (Work >= 10000)
			{
				Stage = 1;
				Cool = 0;
			}
		}
		if (Stage == 1)
		{
			Cool++;
			powerComp.PowerOutput = 0f;
			glowerComp.ReceiveCompSignal("PowerTurnedOff");
			powerpercent = 0f;
			SK_Motes.ThrowSmokeWhite(this.TrueCenter(), 2f, base.Map, 100);
			if (Cool >= 2000)
			{
				Stage = 0;
				GenTemperature.PushHeat(this, 0f);
				Work = 0;
			}
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.Append(string.Concat("\r\n" + "EfficiencyTEG".Translate(), ((int)powerpercent).ToString(), "%"));
		if (Stage == 0)
		{
			stringBuilder.Append("\r\n" + "StatusWorking".Translate());
		}
		if (Stage == 1)
		{
			stringBuilder.Append("\r\n" + "StatusCooling".Translate());
		}
		return stringBuilder.ToString();
	}

	private void handleAnimation()
	{
		if (Stage <= 0 && Powered && powerpercent >= 1f)
		{
			if (timer < TexResFrames.Count() * 6)
			{
				int num = timer / 6;
				TexMain = TexResFrames[num];
				TexMain.color = base.Graphic.color;
			}
			if (powerpercent >= 1f && powerpercent < 10f)
			{
				TexMain2 = TexResFrames2[0];
			}
			if (powerpercent >= 10f && powerpercent < 20f)
			{
				TexMain2 = TexResFrames2[1];
			}
			if (powerpercent >= 20f && powerpercent < 35f)
			{
				TexMain2 = TexResFrames2[2];
			}
			if (powerpercent >= 35f && powerpercent < 50f)
			{
				TexMain2 = TexResFrames2[3];
			}
			if (powerpercent >= 50f && powerpercent < 65f)
			{
				TexMain2 = TexResFrames2[4];
			}
			if (powerpercent >= 65f && powerpercent < 80f)
			{
				TexMain2 = TexResFrames2[5];
			}
			if (powerpercent >= 80f)
			{
				TexMain2 = TexResFrames2[6];
			}
			TexMain2.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && Powered && Stage <= 0 && powerpercent >= 1f)
		{
			Vector3 s = new Vector3(4f, 1f, 4f);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(DrawPos + Altitudes.AltIncVect, base.Rotation.AsQuat, s);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
			Matrix4x4 matrix2 = default(Matrix4x4);
			matrix2.SetTRS(DrawPos + new Vector3(0f, 1f, 0f) + Altitudes.AltIncVect, base.Rotation.AsQuat, s);
			Graphics.DrawMesh(MeshPool.plane10, matrix2, TexMain2.MatAt(base.Rotation), 0);
		}
	}
}


