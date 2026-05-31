using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

public class NuclearStrikeIncoming : Thing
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
	}

	protected override void Tick()
	{
		FleckMaker.ThrowSmoke(DrawPos, base.Map, 6f);
		FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 6f);
		ticksToImpact--;
		if (!soundPlayed && ticksToImpact < 100)
		{
			float mag = UnityEngine.Random.Range(250f, 800f);
			Find.CameraDriver.shaker.DoShake(mag);
			soundPlayed = true;
			LandSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
			Find.LetterStack.ReceiveLetter("LabelNF".Translate(), "DescNF".Translate(), LetterDefOf.NegativeEvent, new TargetInfo(base.Position, base.Map));
		}
		if (ticksToImpact > 0 && ticksToImpact <= 200)
		{
			Find.CameraDriver.shaker.DoShake(10000f);
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 28f);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, 42f);
		}
		if (ticksToImpact == 5)
		{
			GenExplosion.DoExplosion(base.Position, base.Map, 42f, DamageDefOf.Bomb, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			GenExplosion.DoExplosion(base.Position, base.Map, 45f, DamageDefOf.Flame, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			SoundDefOfLocal.NukeExplosion.PlayOneShotOnCamera();
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 28f);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, 42f);
			base.Map.gameConditionManager.RegisterCondition(GameConditionMaker.MakeCondition(GameConditionDefOfLocal.NuclearFallout, 7200000));
		}
		if (ticksToImpact <= 0)
		{
			if (ticksToImpact <= 0)
			{
				ticksToImpact = 0;
			}
			tickssmoke--;
			NuclearStrikeUtility.Impact(this, base.Map, impactResultThing);
			FleckMaker.ThrowSmoke(DrawPos, base.Map, smokevolt);
			FleckMaker.ThrowLightningGlow(DrawPos, base.Map, lightvolt);
			Find.CameraDriver.shaker.DoShake(10000f);
			if (ticksaffectint <= 0f)
			{
				smokevolt -= 1f;
				lightvolt -= 1f;
				ticksaffectint = 10f;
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
		float num = 2f + (float)ticksToImpact / 100f;
		Vector3 s = new Vector3(num, 1f, num);
		Matrix4x4 matrix4x = default(Matrix4x4);
		drawLoc.y = AltitudeLayer.LowPlant.AltitudeFor();
		matrix4x.SetTRS(this.TrueCenter(), base.Rotation.AsQuat, s);
	}
}


