using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class OrbitalStrikeIncoming : Thing
{
	protected int ticksToImpact = 150;

	protected int tickssmoke = 1200;

	private float ticksaffectint = 1f;

	private float smokevolt = 42f;

	private float lightvolt = 28f;

	public Thing impactResultThing;

	private bool soundPlayed;

	private System.Random random = new System.Random();

	private static readonly SoundDef LandSound = SoundDefOfLocal.MortarRound_PreImpact;

	private bool shouldBreachRoof;

	public bool hasDamagedRoof;

	public override Vector3 DrawPos
	{
		get
		{
			Vector3 result = base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MoteOverhead);
			float num = (float)(ticksToImpact * ticksToImpact) * 0.01f;
			result.x -= num * 0.8f;
			result.z += num * 0.6f;
			return result;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		ticksToImpact = UnityEngine.Random.Range(500, 700);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
		Scribe_Values.Look(ref tickssmoke, "tickssmoke", 0);
		Scribe_Values.Look(ref ticksaffectint, "ticksaffectint", 0f);
		Scribe_Values.Look(ref shouldBreachRoof, "shouldBreachRoof", defaultValue: false);
		Scribe_Values.Look(ref hasDamagedRoof, "hasDamagedRoof", defaultValue: false);
	}

	protected override void Tick()
	{
		FleckMaker.ThrowSmoke(DrawPos, base.Map, 2f);
		FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 2f);
		ticksToImpact--;
		if (!soundPlayed && ticksToImpact < 100)
		{
			float mag = UnityEngine.Random.Range(250f, 800f);
			Find.CameraDriver.shaker.DoShake(mag);
			soundPlayed = true;
			LandSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
		if (ticksToImpact > 0 && ticksToImpact <= 200)
		{
			Find.CameraDriver.shaker.DoShake(100f);
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 7f);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, 14f);
		}
		if (ticksToImpact == 0)
		{
			SoundDefOfLocal.NukeExplosion.PlayOneShotOnCamera();
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 8f);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, 15f);
			shouldBreachRoof = SK_Utility.ShouldBreachRoof(base.Position, base.Map);
		}
		if (ticksToImpact <= 0)
		{
			tickssmoke--;
			Find.CameraDriver.shaker.DoShake(10000f);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, smokevolt);
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, lightvolt);
			if (shouldBreachRoof)
			{
				NuclearStrikeUtility.Impact(this, base.Map, impactResultThing);
				if (ticksaffectint <= 0f)
				{
					smokevolt -= 1f;
					lightvolt -= 1f;
					ticksaffectint = 10f;
				}
				SK_Utility.GiantExplosionEffect(base.Position, base.Map);
			}
			else if (!hasDamagedRoof)
			{
				float radius = 5f + Rand.Value;
				foreach (IntVec3 item in GenRadial.RadialCellsAround(base.Position, radius, useCenter: true))
				{
					if (item.InBounds(base.Map))
					{
						SK_Utility.DamageRoof(item, base.Map, Rand.RangeInclusive(2500, 3500));
					}
				}
				hasDamagedRoof = true;
			}
		}
		if (tickssmoke <= 0)
		{
			Destroy();
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc);
		float num = 1f + Mathf.Min(ticksToImpact, 0f) / 100f;
		Vector3 s = new Vector3(num, 1f, num);
		Matrix4x4 matrix4x = default(Matrix4x4);
		drawLoc.y = AltitudeLayer.LowPlant.AltitudeFor();
		matrix4x.SetTRS(this.TrueCenter(), base.Rotation.AsQuat, s);
	}
}


