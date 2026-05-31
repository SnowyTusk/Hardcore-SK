using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class TeslaLightningPower : Building
{
	private int Stage;

	private int Work;

	private int Cool;

	private CompGlower glowerComp;

	private CompPowerTrader powerComp;

	private string FramePath = "Things/Building/Power/Tesla/TeslaPP_char_anim";

	private static int FrameCount = 6;

	private string FramePath2 = "Things/Building/Power/Tesla/TeslaPP_work_anim";

	private static int FrameCount2 = 10;

	private int timer;

	private static Graphic[] TexResFrames;

	private static Graphic[] TexResFrames2;

	private Graphic TexMain;

	private const int multispeed = 6;

	private const int multispeed2 = 18;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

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

	private int multispeedint
	{
		get
		{
			if (Stage <= 0)
			{
				return 6;
			}
			return 18;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		powerComp.PowerOn = true;
		glowerComp = this.TryGetComp<CompGlower>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		LongEventHandler.ExecuteWhenFinished(TeslaFueledFrame);
	}

	public void TeslaFueledFrame()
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
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer++;
			this.TryGetComp<CompGlower>().Props.glowRadius = Rand.Range(3, 6);
		}
		if (Stage == 0)
		{
			Work++;
			powerComp.PowerOutput = 6000f;
			glowerComp.ReceiveCompSignal("PowerTurnedOn");
			if (timer >= TexResFrames2.Count() * multispeedint)
			{
				timer = 0;
			}
			if (Work >= 20000)
			{
				Stage = 1;
				if (base.Position.GetTemperature(base.Map) < 100f)
				{
					GenTemperature.PushHeat(this, 75f);
				}
				else
				{
					GenTemperature.PushHeat(this, 0f);
				}
				Cool = 0;
			}
		}
		if (Stage == 1)
		{
			Cool++;
			powerComp.PowerOutput = 0f;
			glowerComp.ReceiveCompSignal("PowerTurnedOff");
			if (timer >= TexResFrames.Count() * multispeedint)
			{
				timer = 0;
			}
			if (Cool >= 20000)
			{
				Stage = 0;
				Work = 0;
				GenTemperature.PushHeat(this, 0f);
			}
		}
		handleAnimation();
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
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
		int num = timer / multispeedint;
		if (Stage <= 0 && timer < TexResFrames2.Count() * multispeedint)
		{
			TexMain = TexResFrames2[num];
		}
		if (Stage > 0 && timer < TexResFrames.Count() * multispeedint)
		{
			TexMain = TexResFrames[num];
		}
		TexMain.color = base.Graphic.color;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (Powered && TexMain != null)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(5f, 1f, 5f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


