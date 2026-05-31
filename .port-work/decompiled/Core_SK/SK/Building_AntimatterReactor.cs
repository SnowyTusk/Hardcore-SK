using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_AntimatterReactor : Building
{
	private int Stage;

	private int Work;

	private int Cool;

	private string FramePath = "Things/Building/Power/AntimatterReactor/AntimatterReactor_anim";

	private static int FrameCount = 12;

	private int timer;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	private const int multispeed = 7;

	protected CompPowerTrader powerComp;

	private CompGlower glowerComp;

	protected CompFueled fueledComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	protected CompHeatPusherAdvanced heatPusher;

	protected float heatPerSecondOriginal;

	protected virtual float DesiredPowerOutput => 0f - powerComp.Props.PowerConsumption;

	private float FuelPercent => fueledComp.internalTemp / fueledComp.currentFuelMaxTemp * (fueledComp.currentFuelMaxTemp / fueledComp.SKProps.operatingTemp);

	private bool Powered
	{
		get
		{
			if (fueledComp != null && fueledComp.ReadyForWork && flickableComp != null && flickableComp.SwitchIsOn && breakdownableComp != null && !breakdownableComp.BrokenDown)
			{
				return FuelPercent > 0f;
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		glowerComp = GetComp<CompGlower>();
		fueledComp = GetComp<CompFueled>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		heatPusher = GetComp<CompHeatPusherAdvanced>();
		if (heatPusher != null)
		{
			heatPerSecondOriginal = heatPusher.Props.heatPerSecond;
		}
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(AMRFueledFrame);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref Work, "Work", 0);
		Scribe_Values.Look(ref Cool, "Cool", 0);
		Scribe_Values.Look(ref Stage, "Stage", 0);
	}

	public void AMRFueledFrame()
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
		if (Powered)
		{
			if (Stage <= 0)
			{
				if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
				{
					timer++;
				}
				Work++;
				if (timer >= TexResFrames.Count() * 7)
				{
					timer = 0;
				}
				float num = Mathf.Min(fueledComp.internalTemp / fueledComp.SKProps.operatingTemp, 1f);
				powerComp.PowerOutput = Mathf.Lerp(5000f, DesiredPowerOutput, num);
				if (heatPusher != null)
				{
					heatPusher.Props.heatPerSecond = heatPerSecondOriginal * num;
				}
				if (Work >= 15000)
				{
					Stage = 1;
					Cool = 0;
				}
				handleAnimation();
				glowerComp.ReceiveCompSignal("PowerTurnedOn");
			}
			if (Stage > 0 && fueledComp != null && fueledComp.Fuel > 0f)
			{
				Cool++;
				timer = 0;
				powerComp.PowerOutput = 0f;
				GenTemperature.PushHeat(this, -30f);
				if (Cool >= 5000)
				{
					Stage = 0;
					Work = 0;
				}
				SK_Motes.ThrowSmokeWhite(this.TrueCenter(), 3f, base.Map, 100);
				glowerComp.ReceiveCompSignal("PowerTurnedOff");
			}
		}
		else
		{
			glowerComp.ReceiveCompSignal("PowerTurnedOff");
			powerComp.PowerOutput = 0f;
			timer = 0;
		}
	}

	private void handleAnimation()
	{
		if (Powered && Stage <= 0 && timer < TexResFrames.Count() * 7)
		{
			int num = timer / 7;
			TexMain = TexResFrames[num];
			TexMain.color = base.Graphic.color;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (TexMain != null && Powered && Stage <= 0)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(6f, 1f, 6f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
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
}


