using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

[StaticConstructorOnStartup]
internal class OrbitalPowerShield : Building
{
	public CompPowerTrader power;

	public CompBreakdownable breakdownable;

	private float spinPosition;

	private static readonly Material BladesMat = MaterialPool.MatFrom("Things/Building/OrbitalShield/ShieldAnim");

	public bool IsFlareActive => base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.EMIField);

	public bool Powered
	{
		get
		{
			if (power != null && power.PowerOn && !IsFlareActive && breakdownable != null)
			{
				return !breakdownable.BrokenDown;
			}
			return false;
		}
	}

	public override Graphic Graphic
	{
		get
		{
			if (Powered)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Single>(def.graphic.path + "_On", def.graphic.Shader, def.graphic.drawSize, def.graphic.Color);
				if (graphic != null)
				{
					return SK_Utility.GraphicColoredFor(this, graphic);
				}
			}
			return base.Graphic;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		power = GetComp<CompPowerTrader>();
		breakdownable = GetComp<CompBreakdownable>();
	}

	protected override void Tick()
	{
		if (Powered)
		{
			handleAnimation();
		}
	}

	private void handleAnimation()
	{
		if ((float)Find.TickManager.TicksGame % TimeScale.timescalefloat == 0f)
		{
			spinPosition += 8f;
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(s: new Vector3(def.size.x, 0f, def.size.z), pos: DrawPos + Altitudes.AltIncVect, q: spinPosition.ToQuat());
		Graphics.DrawMesh(MeshPool.plane10, matrix, BladesMat, 0);
	}
}


