using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class HorizontalWindTurbine : ThingComp
{
	private static Vector2 BarSize;

	private static readonly Material WindTurbineBarFilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.5f, 0.475f, 0.1f));

	private static readonly Material WindTurbineBarUnfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.15f, 0.15f, 0.15f));

	private float cachedPowerOutput;

	private int ticksSinceWeatherUpdate;

	public int updateWeatherEveryXTicks = 250;

	private CompPowerTrader powerComp;

	private float spinPosition;

	private static readonly Material WindTurbineBladesMat = MaterialPool.MatFrom("Things/Building/Power/HorizontalWindTurbine/HorizontalWindTurbineF1");

	private float PowerPercent => powerComp.PowerOutput / ((0f - powerComp.Props.PowerConsumption) * 1.5f);

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		powerComp = parent.GetComp<CompPowerTrader>();
		BarSize = new Vector2(2.05f, 0.14f);
	}

	public override void CompTick()
	{
		base.CompTick();
		if (powerComp == null || !powerComp.PowerOn)
		{
			cachedPowerOutput = 0f;
			return;
		}
		ticksSinceWeatherUpdate++;
		if (ticksSinceWeatherUpdate >= updateWeatherEveryXTicks)
		{
			float num = Mathf.Min(parent.Map.windManager.WindSpeed, 1.5f);
			ticksSinceWeatherUpdate = 0;
			cachedPowerOutput = 0f - powerComp.Props.PowerConsumption * num;
			powerComp.PowerOutput = cachedPowerOutput;
		}
		if (cachedPowerOutput > 0.01f)
		{
			spinPosition += PowerPercent * 3f;
		}
	}

	public override void PostDraw()
	{
		base.PostDraw();
		GenDraw.FillableBarRequest r = new GenDraw.FillableBarRequest
		{
			center = parent.DrawPos + new Vector3(0f, 0.1f, -1.7f),
			size = BarSize,
			fillPercent = PowerPercent,
			filledMat = WindTurbineBarFilledMat,
			unfilledMat = WindTurbineBarUnfilledMat,
			margin = 0.15f
		};
		Rot4 east = Rot4.East;
		east.Rotate(RotationDirection.Clockwise);
		r.rotation = east;
		GenDraw.DrawFillableBar(r);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(5f, 0f, 5f), pos: parent.DrawPos + Vector3.up + Altitudes.AltIncVect, q: spinPosition.ToQuat());
		Graphics.DrawMesh(MeshPool.plane10, matrix, WindTurbineBladesMat, 0);
	}
}


