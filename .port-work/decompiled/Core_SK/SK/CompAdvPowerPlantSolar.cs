using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class CompAdvPowerPlantSolar : CompPowerPlant
{
	private const float FullSunPower = 3000f;

	private const float NightPower = 0f;

	private static Vector2 BarSize;

	private static readonly Material PowerPlantSolarBarFilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.5f, 0.475f, 0.1f));

	private static readonly Material PowerPlantSolarBarUnfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.15f, 0.15f, 0.15f));

	private CompPowerTrader powerComp;

	private float SolarPlateAngle;

	private string FramePath = "Things/Building/Power/Advanced_solarpanel/advSolarPanel_anim";

	private static int FrameCount = 5;

	private int timer;

	private const int multispeed = 1;

	private static Graphic[] TexResFrames;

	private Graphic TexMain;

	private bool PanelWorking;

	private int ticksSinceUpdate;

	public int updateEveryXTicks = 50;

	protected override float DesiredPowerOutput
	{
		get
		{
			float rainRate = parent.Map.weatherManager.RainRate;
			if (rainRate > 0.01f)
			{
				float num = parent.Map.skyManager.CurSkyGlow - rainRate / 3f;
				if (num < 0f)
				{
					num = 0f;
				}
				return Mathf.Lerp(0f, 3000f, num) * RoofedPowerOutputFactor;
			}
			return Mathf.Lerp(0f, 3000f, parent.Map.skyManager.CurSkyGlow) * RoofedPowerOutputFactor;
		}
	}

	private float RoofedPowerOutputFactor
	{
		get
		{
			int num = 0;
			int num2 = 0;
			checked
			{
				foreach (IntVec3 item in parent.OccupiedRect())
				{
					num++;
					if (parent.Map.roofGrid.Roofed(item))
					{
						num2++;
					}
				}
				return (float)(num - num2) / (float)num;
			}
		}
	}

	private bool SunGlare
	{
		get
		{
			if ((double)parent.Map.skyManager.CurSkyGlow > 0.1)
			{
				return !parent.Map.roofGrid.Roofed(parent.Position);
			}
			return false;
		}
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		powerComp = parent.GetComp<CompPowerTrader>();
		BarSize = new Vector2(2.3f, 0.14f);
		SolarPlateAngle = 120f;
		timer = 0;
		PanelWorking = false;
		LongEventHandler.ExecuteWhenFinished(AnimFrame);
	}

	public void AnimFrame()
	{
		Graphic[] texResFrames = new Graphic_Single[FrameCount];
		TexResFrames = texResFrames;
		for (int i = 0; i < FrameCount; i++)
		{
			TexResFrames[i] = GraphicDatabase.Get<Graphic_Single>(FramePath + (i + 1), parent.def.graphicData.Graphic.Shader);
			TexResFrames[i].drawSize = parent.def.graphicData.drawSize;
		}
	}

	private void handleAnimation()
	{
		if (timer < TexResFrames.Count())
		{
			int num = timer / 1;
			TexMain = TexResFrames[num];
			TexMain.color = parent.Graphic.color;
		}
	}

	public override void CompTick()
	{
		base.CompTick();
		if (powerComp == null || !powerComp.PowerOn)
		{
			return;
		}
		ticksSinceUpdate++;
		if (ticksSinceUpdate < updateEveryXTicks)
		{
			return;
		}
		handleAnimation();
		if (timer < 0)
		{
			timer = 0;
		}
		if (SunGlare)
		{
			if (!PanelWorking && timer < FrameCount)
			{
				timer++;
				if (timer >= FrameCount)
				{
					PanelWorking = true;
				}
			}
		}
		else if (PanelWorking && timer > 0)
		{
			timer--;
			if (timer <= 0)
			{
				PanelWorking = false;
			}
		}
		int num = 300;
		int num2 = 420;
		if (GenLocalDate.HourInteger(parent.Map) > 3 && GenLocalDate.HourInteger(parent.Map) < 21)
		{
			SolarPlateAngle = Mathf.Lerp(num, num2, GenLocalDate.DayPercent(parent.Map));
		}
		if (GenLocalDate.HourInteger(parent.Map) >= 21 && SolarPlateAngle > (float)num)
		{
			SolarPlateAngle -= 1f;
		}
		ticksSinceUpdate = 0;
	}

	public override void PostDraw()
	{
		base.PostDraw();
		GenDraw.FillableBarRequest r = new GenDraw.FillableBarRequest
		{
			center = parent.DrawPos + new Vector3(-0.75f, 0.1f, -1.75f),
			size = BarSize,
			fillPercent = base.PowerOutput / 3000f,
			filledMat = PowerPlantSolarBarFilledMat,
			unfilledMat = PowerPlantSolarBarUnfilledMat,
			margin = 0.02f
		};
		Rot4 east = Rot4.East;
		east.Rotate(RotationDirection.Clockwise);
		r.rotation = east;
		GenDraw.DrawFillableBar(r);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(4f, 0f, 4f), pos: parent.DrawPos + Vector3.up + Altitudes.AltIncVect, q: SolarPlateAngle.ToQuat());
		if (TexMain != null)
		{
			Graphics.DrawMesh(MeshPool.plane10, matrix, TexMain.MatAt(parent.Rotation), 0);
		}
	}
}


