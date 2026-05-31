using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public class Skyfaller : Thing, IThingHolder
{
	public ThingOwner innerContainer;

	public int ticksToImpact;

	public float angle;

	public float shrapnelDirection;

	private Material cachedShadowMaterial;

	private bool anticipationSoundPlayed;

	private static MaterialPropertyBlock shadowPropertyBlock = new MaterialPropertyBlock();

	public const float DefaultAngle = -33.7f;

	private const int RoofHitPreDelay = 15;

	private const int LeaveMapAfterTicks = 220;

	public override Graphic Graphic
	{
		get
		{
			Thing thingForGraphic = GetThingForGraphic();
			if (thingForGraphic == this)
			{
				return base.Graphic;
			}
			return thingForGraphic.Graphic.ExtractInnerGraphicFor(thingForGraphic).GetShadowlessGraphic();
		}
	}

	public override Vector3 DrawPos
	{
		get
		{
			switch (def.skyfaller.movementType)
			{
			case SkyfallerMovementType.Accelerate:
				return SkyfallerDrawPosUtility.DrawPos_Accelerate(base.DrawPos, ticksToImpact, angle, def.skyfaller.speed, false, null);
			case SkyfallerMovementType.ConstantSpeed:
				return SkyfallerDrawPosUtility.DrawPos_ConstantSpeed(base.DrawPos, ticksToImpact, angle, def.skyfaller.speed, false, null);
			case SkyfallerMovementType.Decelerate:
				return SkyfallerDrawPosUtility.DrawPos_Decelerate(base.DrawPos, ticksToImpact, angle, def.skyfaller.speed, false, null);
			default:
				Log.ErrorOnce("SkyfallerMovementType not handled: " + def.skyfaller.movementType, thingIDNumber ^ 0x7424EBC7);
				return SkyfallerDrawPosUtility.DrawPos_Accelerate(base.DrawPos, ticksToImpact, angle, def.skyfaller.speed, false, null);
			}
		}
	}

	private Material ShadowMaterial
	{
		get
		{
			if (cachedShadowMaterial == null && !def.skyfaller.shadow.NullOrEmpty())
			{
				cachedShadowMaterial = MaterialPool.MatFrom(def.skyfaller.shadow, ShaderDatabase.Transparent);
			}
			return cachedShadowMaterial;
		}
	}

	public Skyfaller()
	{
		innerContainer = new ThingOwner<Thing>(this);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.Look(ref innerContainer, "innerContainer", this);
		Scribe_Values.Look(ref ticksToImpact, "ticksToImpact", 0);
		Scribe_Values.Look(ref angle, "angle", 0f);
		Scribe_Values.Look(ref shrapnelDirection, "shrapnelDirection", 0f);
	}

	public override void PostMake()
	{
		base.PostMake();
		if (def.skyfaller.MakesShrapnel)
		{
			shrapnelDirection = Rand.Range(0f, 360f);
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (respawningAfterLoad)
		{
			return;
		}
		ticksToImpact = def.skyfaller.ticksToImpactRange.RandomInRange;
		if (def.skyfaller.MakesShrapnel)
		{
			float num = GenMath.PositiveMod(shrapnelDirection, 360f);
			if (num < 270f && num >= 90f)
			{
				angle = Rand.Range(0f, 33f);
			}
			else
			{
				angle = Rand.Range(-33f, 0f);
			}
		}
		else
		{
			angle = -33.7f;
		}
		if (def.rotatable && innerContainer.Any)
		{
			base.Rotation = innerContainer[0].Rotation;
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		innerContainer.ClearAndDestroyContents();
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		Thing thingForGraphic = GetThingForGraphic();
		float extraRotation = ((!def.skyfaller.rotateGraphicTowardsDirection) ? 0f : angle);
		Graphic.Draw(drawLoc, (!flip) ? thingForGraphic.Rotation : thingForGraphic.Rotation.Opposite, thingForGraphic, extraRotation);
		DrawDropSpotShadow();
	}

	protected override void Tick()
	{
		innerContainer.DoTick();
		if (def.skyfaller.reversed)
		{
			ticksToImpact++;
			if (!anticipationSoundPlayed && def.skyfaller.anticipationSound != null && ticksToImpact > def.skyfaller.anticipationSoundTicks)
			{
				anticipationSoundPlayed = true;
				SoundDefOfLocal.DropPod_Fall_OneShot.PlayOneShot(new TargetInfo(base.Position, base.Map));
			}
			if (ticksToImpact == 220)
			{
				LeaveMap();
			}
			else if (ticksToImpact > 220)
			{
				Log.Error("ticksToImpact > LeaveMapAfterTicks. Was there an exception? Destroying skyfaller.");
				Destroy();
			}
			return;
		}
		ticksToImpact--;
		if (ticksToImpact == 15 && def.skyfaller.hitRoof)
		{
			SkyfallerUtil.HitRoof(this);
		}
		if (!anticipationSoundPlayed && def.skyfaller.anticipationSound != null && ticksToImpact < def.skyfaller.anticipationSoundTicks)
		{
			anticipationSoundPlayed = true;
			SoundDefOfLocal.DropPod_Fall_OneShot.PlayOneShot(new TargetInfo(base.Position, base.Map));
		}
		if (ticksToImpact == 0)
		{
			Impact();
		}
		else if (ticksToImpact < 0)
		{
			Log.Error("ticksToImpact < 0. Was there an exception? Destroying skyfaller.");
			Destroy();
		}
	}

	protected virtual void Impact()
	{
		bool flag = SK_Utility.ShouldBreachRoof(base.Position, base.Map);
		int count = innerContainer.Count;
		if (flag)
		{
			if (def.skyfaller.explosionDamage != null)
			{
				float num = 1.5f + (float)count * 0.5f;
				int num2 = 2;
				for (int i = 0; i < num2; i++)
				{
					GenExplosion.DoExplosion(base.Position, base.Map, num, def.skyfaller.explosionDamage, (Thing)null, GenMath.RoundRandom((float)def.skyfaller.explosionDamage.defaultDamage * def.skyfaller.explosionDamageFactor), -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
				}
			}
			for (int num3 = innerContainer.Count - 1; num3 >= 0; num3--)
			{
				GenPlace.TryPlaceThing(innerContainer[num3], base.Position, base.Map, ThingPlaceMode.Near, (Action<Thing, int>)delegate(Thing thing, int num7)
				{
					PawnUtility.RecoverFromUnwalkablePositionOrKill(thing.Position, thing.Map);
				}, (Predicate<IntVec3>)null, default(Rot4));
			}
			if (!base.Map.terrainGrid.TerrainAt(base.Position).HasTag("Water"))
			{
				float num4 = 1f + (float)count * 0.35f;
				Crater obj = (Crater)ThingMaker.MakeThing(ThingDefOfLocal.Crater);
				obj.impactRadius = num4;
				MapCompCameraShaker.DoShake(obj.impactRadius * 0.03f);
				GenSpawn.Spawn(obj, base.Position, base.Map, Rot4.North);
			}
			innerContainer.ClearAndDestroyContents();
		}
		else
		{
			float num5 = 1f + (float)count * 0.35f;
			MapCompCameraShaker.DoShake(num5 * 0.03f);
			foreach (IntVec3 item in GenRadial.RadialCellsAround(base.Position, num5, useCenter: true))
			{
				if (item.InBounds(base.Map))
				{
					SK_Utility.DamageRoof(item, base.Map, Rand.RangeInclusive(3750, 5050));
				}
			}
		}
		CellRect cellRect = this.OccupiedRect();
		for (int num6 = 0; num6 < cellRect.Area * def.skyfaller.motesPerCell; num6++)
		{
			FleckMaker.ThrowDustPuff(base.Position.ToVector3Shifted() + Gen.RandomHorizontalVector(1f), base.Map, 1.2f);
		}
		FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted(), base.Map, (float)count * 0.25f);
		if (def.skyfaller.MakesShrapnel && flag)
		{
			SkyfallerShrapnelUtility.MakeShrapnel(base.Position, base.Map, shrapnelDirection, def.skyfaller.shrapnelDistanceFactor, def.skyfaller.metalShrapnelCountRange.RandomInRange, def.skyfaller.rubbleShrapnelCountRange.RandomInRange, spawnMotes: true);
		}
		foreach (IntVec3 item2 in GenAdj.CellsAdjacent8Way(this))
		{
			_ = item2;
			FleckMaker.ThrowAirPuffUp(base.Position.ToVector3Shifted(), base.Map);
		}
		if (def.skyfaller.impactSound != null)
		{
			def.skyfaller.impactSound.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.Position, base.Map)));
		}
		Destroy();
	}

	protected virtual void LeaveMap()
	{
		Destroy();
	}

	public ThingOwner GetDirectlyHeldThings()
	{
		return innerContainer;
	}

	public void GetChildHolders(List<IThingHolder> outChildren)
	{
		ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings());
	}

	private Thing GetThingForGraphic()
	{
		if (def.graphicData != null || !innerContainer.Any)
		{
			return this;
		}
		return innerContainer[0];
	}

	private void DrawDropSpotShadow()
	{
		Material shadowMaterial = ShadowMaterial;
		if (!(shadowMaterial == null))
		{
			SkyfallerUtil.DrawDropSpotShadow(base.DrawPos, base.Rotation, shadowMaterial, def.skyfaller.shadowSize, ticksToImpact);
		}
	}
}


