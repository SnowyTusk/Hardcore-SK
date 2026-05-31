using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class RazorRainIncoming : Thing
{
	protected int ticksToImpact = 150;

	private bool soundPlayed;

	private System.Random random = new System.Random();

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
		ticksToImpact = UnityEngine.Random.Range(120, 200);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
	}

	protected override void Tick()
	{
		FleckMaker.ThrowSmoke(DrawPos, base.Map, 0.5f);
		FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 0.5f);
		ticksToImpact--;
		if (!soundPlayed && ticksToImpact < 100)
		{
			soundPlayed = true;
			SoundDefOfLocal.MortarRound_PreImpact.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
		if (ticksToImpact > 0)
		{
			return;
		}
		if (base.Position.IsValid)
		{
			GenExplosion.DoExplosion(base.Position, base.Map, 2f, DamageDefOf.Bomb, (Thing)null, Mathf.RoundToInt(DamageDefOf.Bomb.defaultDamage / 8 * 2), -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			if (Rand.Chance(0.15f))
			{
				GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOf.ChunkSlagSteel), base.Position, base.Map, base.Rotation);
			}
			if (!base.Map.terrainGrid.TerrainAt(base.Position).HasTag("Water"))
			{
				Crater obj = (Crater)ThingMaker.MakeThing(ThingDefOfLocal.Crater);
				float impactRadius = Rand.Value + 0.2f;
				obj.impactRadius = impactRadius;
				GenSpawn.Spawn(obj, base.Position, base.Map, Rot4.North);
			}
		}
		Destroy();
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc);
		float num = 2f + (float)ticksToImpact / 100f;
		Vector3 s = new Vector3(num, 1f, num);
		Matrix4x4 matrix4x = default(Matrix4x4);
		drawLoc.y = AltitudeLayer.LowPlant.AltitudeFor();
		matrix4x.SetTRS(this.TrueCenter(), base.Rotation.AsQuat, s);
	}
}


