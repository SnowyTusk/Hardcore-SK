using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Building_Battery : RimWorld.Building_Battery
{
	private int ticksToExplode;

	private Sustainer wickSustainer;

	private static readonly Vector2 BarSize = new Vector2(0.5f, 0.15f);

	private const float MinEnergyToExplode = 500f;

	private static readonly Material BatteryBarFilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.9f, 0.85f, 0.2f));

	private static readonly Material BatteryBarUnfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.3f, 0.3f, 0.3f));

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToExplode, "ticksToExplode", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (ticksToExplode > 0)
		{
			if (wickSustainer == null)
			{
				StartWickSustainer();
			}
			else
			{
				wickSustainer.Maintain();
			}
			ticksToExplode--;
			if (ticksToExplode == 0)
			{
				IntVec3 randomCell = this.OccupiedRect().RandomCell;
				float num = Rand.Range(0.5f, 1f) * 3f;
				GenExplosion.DoExplosion(randomCell, base.Map, num, DamageDefOf.Flame, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
				GetComp<CompPowerBattery>().DrawPower(400f);
			}
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		CompPowerBattery comp = GetComp<CompPowerBattery>();
		GenDraw.FillableBarRequest r = new GenDraw.FillableBarRequest
		{
			center = DrawPos + Vector3.up * 0.1f,
			size = BarSize,
			fillPercent = comp.StoredEnergy / comp.Props.storedEnergyMax,
			filledMat = BatteryBarFilledMat,
			unfilledMat = BatteryBarUnfilledMat,
			margin = 0.15f
		};
		Rot4 rotation = Rot4.FromAngleFlat(base.Rotation.AsAngle + 90f);
		rotation.Rotate(RotationDirection.Clockwise);
		r.rotation = rotation;
		GenDraw.DrawFillableBar(r);
		if (ticksToExplode > 0 && base.Spawned)
		{
			base.Map.overlayDrawer.DrawOverlay(this, OverlayTypes.BurningWick);
		}
	}

	public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
	{
		base.PostApplyDamage(dinfo, totalDamageDealt);
		if (!base.Destroyed && ticksToExplode == 0 && dinfo.Def == DamageDefOf.Flame && Rand.Value < 0.05f && GetComp<CompPowerBattery>().StoredEnergy > 500f)
		{
			ticksToExplode = Rand.Range(70, 150);
			StartWickSustainer();
		}
	}

	private void StartWickSustainer()
	{
		SoundInfo info = SoundInfo.InMap(this, MaintenanceType.PerTick);
		wickSustainer = SoundDefOf.HissSmall.TrySpawnSustainer(info);
	}
}


