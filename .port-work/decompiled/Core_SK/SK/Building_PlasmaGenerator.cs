using System;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Building_PlasmaGenerator : Building
{
	private int Stage;

	private int ChargesString;

	private int Charges;

	private int ChargesInt = 90000;

	private int StepInt = 20;

	private CompGlower glowerComp;

	private CompPowerTrader powerComp;

	protected CompBreakdownable breakdownableComp;

	protected CompFlickable flickableComp;

	private string FramePath = "Things/Building/Power/PlasmaGen/PlasmaGen_on_work";

	private static int FrameCount = 12;

	private const int multispeed = 16;

	private string FramePath2 = "Things/Building/Power/PlasmaGen/PlasmaGen_on_charge";

	private static int FrameCount2 = 4;

	private const int multispeed2 = 4;

	private int timer;

	private int cycle;

	private static Graphic[] TexResFrames;

	private static Graphic[] TexResFrames2;

	private Graphic TexMain;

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
		glowerComp = this.TryGetComp<CompGlower>();
		breakdownableComp = GetComp<CompBreakdownable>();
		flickableComp = GetComp<CompFlickable>();
		if (!this.IsBrokenDown())
		{
			powerComp.PowerOn = true;
		}
		cycle = 0;
		LongEventHandler.ExecuteWhenFinished(PlasmaFrame);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref timer, "timer", 0);
		Scribe_Values.Look(ref Charges, "Charges", 0);
		Scribe_Values.Look(ref ChargesString, "ChargesString", 0);
		Scribe_Values.Look(ref Stage, "Stage", 0);
	}

	public void PlasmaFrame()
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

	protected override void Tick()
	{
		base.Tick();
		if (Powered)
		{
			if (cycle == 0 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer++;
				this.TryGetComp<CompGlower>().Props.glowRadius = Rand.Range(1, 3);
			}
			if (cycle == 1 && (float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
			{
				timer--;
				this.TryGetComp<CompGlower>().Props.glowRadius = Rand.Range(1, 3);
			}
			handleAnimation();
			if (Charges >= ChargesInt)
			{
				cycle = 0;
				Stage = 1;
			}
			if (Charges < ChargesInt)
			{
				Charges++;
				powerComp.PowerOutput = -1200f;
			}
			if (Stage <= 0)
			{
				if (timer >= TexResFrames2.Count() * 4)
				{
					cycle = 1;
				}
				if (base.Position.GetTemperature(base.Map) > -100f)
				{
					GenTemperature.PushHeat(this, -3f);
				}
				if (Math.IEEERemainder(Charges, ChargesInt / StepInt) == 1.0)
				{
					ChargesString++;
				}
			}
			else if (Stage > 0)
			{
				if (timer >= TexResFrames.Count() * 16)
				{
					timer = 0;
				}
				if (base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.EMIField))
				{
					powerComp.PowerOutput = 2400f;
				}
				else
				{
					powerComp.PowerOutput = 1200f;
				}
				if (base.Position.GetTemperature(base.Map) < 100f)
				{
					GenTemperature.PushHeat(this, 3f);
				}
			}
		}
		else if (!Powered && Stage <= 0)
		{
			Charges = 0;
			ChargesString = 0;
			glowerComp.ReceiveCompSignal("PowerTurnedOff");
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.Append(string.Concat("StringPowerOutput".Translate(), powerComp.PowerOutput.ToString(), " W"));
		if (Stage <= 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append(string.Concat("StringCharging".Translate(), ((int)((float)Charges / (float)ChargesInt * 100f)).ToString(), "%"));
			stringBuilder.AppendLine();
			stringBuilder.Append("[");
			for (int i = 0; i < ChargesString; i++)
			{
				stringBuilder.Append("■");
			}
			for (int num = StepInt; num > ChargesString; num--)
			{
				stringBuilder.Append("□");
			}
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	private void handleAnimation()
	{
		glowerComp.ReceiveCompSignal("PowerTurnedOn");
		if (Stage <= 0 && Powered)
		{
			if (timer < TexResFrames2.Count() * 4)
			{
				if (timer <= 0)
				{
					cycle = 0;
				}
				int num = timer / 4;
				TexMain = TexResFrames2[num];
			}
		}
		else if (Stage > 0 && Powered && timer < TexResFrames.Count() * 16)
		{
			int num2 = timer / 16;
			TexMain = TexResFrames[num2];
		}
		TexMain.color = base.Graphic.color;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (Powered && TexMain != null)
		{
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(s: new Vector3(2f, 1f, 2f), pos: DrawPos + Altitudes.AltIncVect, q: base.Rotation.AsQuat);
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(base.Rotation), 0);
		}
	}
}


