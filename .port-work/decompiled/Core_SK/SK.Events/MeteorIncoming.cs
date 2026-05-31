using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK.Events;

[StaticConstructorOnStartup]
public class MeteorIncoming : Thing
{
	protected const int MinTicksToImpact = 220;

	protected const int MaxTicksToImpact = 300;

	private const int SoundAnticipationTicks = 100;

	public MeteorInfo contents;

	public float radius;

	public float explosion;

	protected int ticksToImpact = 220;

	private bool soundPlayed;

	private static readonly SoundDef LandSound = SoundDefOfLocal.DropPod_Fall_OneShot;

	private static readonly SoundDef ExplodeSound = SoundDefOfLocal.MortarRound_PreImpact;

	private Material cachedShadowMaterial;

	private static string shadow = "Things/Skyfaller/SkyfallerShadowDropPod";

	public override Vector3 DrawPos
	{
		get
		{
			Vector3 result = base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MoteOverhead);
			float num = (float)(ticksToImpact * ticksToImpact) * 0.01f;
			result.x -= num * 0.4f;
			result.z += num * 0.6f;
			return result;
		}
	}

	private Material ShadowMaterial
	{
		get
		{
			if (cachedShadowMaterial == null && !shadow.NullOrEmpty())
			{
				cachedShadowMaterial = MaterialPool.MatFrom(shadow, ShaderDatabase.Transparent);
			}
			return cachedShadowMaterial;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		ticksToImpact = Rand.RangeInclusive(220, 300);
		map.roofGrid.Roofed(base.Position);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
		Scribe_Deep.Look(ref contents, "contents");
	}

	protected override void Tick()
	{
		FleckMaker.ThrowSmoke(DrawPos, base.Map, 1f);
		FleckMaker.ThrowLightningGlow(DrawPos, base.Map, 1f);
		ticksToImpact--;
		if (ticksToImpact == 15 && !contents.ignoreThickRoof)
		{
			SkyfallerUtil.HitRoof(this);
		}
		if (ticksToImpact <= 0)
		{
			PodImpact();
		}
		if (!soundPlayed && ticksToImpact < 100)
		{
			soundPlayed = true;
			LandSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc);
		DrawDropSpotShadow();
	}

	private void PodImpact()
	{
		bool flag = SK_Utility.ShouldBreachRoof(base.Position, base.Map);
		for (int i = 0; i < 6; i++)
		{
			FleckMaker.ThrowDustPuff(base.Position.ToVector3Shifted() + Gen.RandomHorizontalVector(1f), base.Map, 1.2f);
		}
		FleckMaker.ThrowLightningGlow(base.Position.ToVector3Shifted(), base.Map, 2f);
		FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted(), base.Map, 2f);
		ExplodeSound.PlayOneShot(new TargetInfo(base.Position, base.Map));
		foreach (IntVec3 item in GenAdj.CellsAdjacent8Way(this))
		{
			FleckMaker.ThrowAirPuffUp(item.ToVector3Shifted(), base.Map);
		}
		if (flag)
		{
			Meteor meteor = (Meteor)ThingMaker.MakeThing(ThingDefOfLocal.Meteor);
			meteor.info = contents;
			if (radius != 0f)
			{
				meteor.customRange = radius;
			}
			GenSpawn.Spawn(meteor, base.Position, base.Map, base.Rotation);
			if (!base.Map.terrainGrid.TerrainAt(base.Position).HasTag("Water"))
			{
				Crater obj = (Crater)ThingMaker.MakeThing(ThingDefOfLocal.Crater);
				float impactRadius = radius + Rand.Value;
				obj.impactRadius = impactRadius;
				MapCompCameraShaker.DoShake(obj.impactRadius * 0.02f);
				GenSpawn.Spawn(obj, base.Position, base.Map, Rot4.North);
			}
		}
		else
		{
			float num = radius + Rand.Value;
			foreach (IntVec3 item2 in GenRadial.RadialCellsAround(base.Position, num, useCenter: true))
			{
				if (item2.InBounds(base.Map))
				{
					SK_Utility.DamageRoof(item2, base.Map, Rand.RangeInclusive(3750, 5050));
				}
			}
		}
		Destroy();
	}

	private void DrawDropSpotShadow()
	{
		Material shadowMaterial = ShadowMaterial;
		if (!(shadowMaterial == null))
		{
			SkyfallerUtil.DrawDropSpotShadow(base.Position.ToVector3Shifted(), base.Rotation, shadowMaterial, new Vector2(def.size.x * 3, def.size.z * 3), ticksToImpact);
		}
	}
}


