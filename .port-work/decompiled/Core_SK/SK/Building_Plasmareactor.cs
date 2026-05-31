using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Plasmareactor : Building
{
	private float temperature;

	private float delta;

	private float powerpercent;

	private float poweroutput;

	protected CompPowerTrader powerComp;

	protected CompFueled fueledComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private string FramePath = "Things/Building/Power/PlasmaGeothermal/PlasmaGeothermal_anim";

	private static int FrameCount = 6;

	private int timer;

	private int multispeed = 3;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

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
		fueledComp = GetComp<CompFueled>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		LongEventHandler.ExecuteWhenFinished(ReactorFrame);
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	public void ReactorFrame()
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
		if (!Powered)
		{
			powerComp.PowerOutput = 0f;
			return;
		}
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			timer++;
		}
		if (timer >= TexResFrames.Count() * multispeed)
		{
			timer = 0;
		}
		handleAnimation();
		temperature = ((base.Position.GetTemperature(base.Map) < 0f) ? base.Position.GetTemperature(base.Map) : 0f);
		delta = 0f - temperature / 273f;
		powerpercent = delta * 100f;
		poweroutput = Mathf.Lerp(0f, DesiredPowerOutput, delta);
		powerComp.PowerOutput = (4000f + poweroutput) * FuelPercent;
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count() * multispeed)
		{
			int num = timer / multispeed;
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
			matrix.SetTRS(s: new Vector3(4f, 1f, 4f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.GetInspectString());
		stringBuilder.AppendLine(string.Format(string.Concat("EfficiencyTEG".Translate(), ((int)powerpercent).ToString(), "%")));
		return stringBuilder.ToString().TrimEndNewlines();
	}
}


