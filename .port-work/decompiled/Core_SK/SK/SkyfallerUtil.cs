using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public static class SkyfallerUtil
{
	public static readonly SoundDef ImpactSound = SoundDefOfLocal.MortarRound_PreImpact;

	private static MaterialPropertyBlock shadowPropertyBlock = new MaterialPropertyBlock();

	public static void MakeMeteoriteCrashingAt(IntVec3 loc, Map map)
	{
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.MeteoriteFlying), loc, map);
	}

	public static void MakeDebrisCrashingAt(IntVec3 loc, Map map)
	{
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.DebrisFlying), loc, map);
	}

	public static void MakeDropPodCrashingAt(IntVec3 loc, ActiveTransporterInfo cargo, Map map)
	{
		DropPodFlying obj = (DropPodFlying)ThingMaker.MakeThing(ThingDefOfLocal.DropPodFlying);
		obj.cargo = cargo;
		GenSpawn.Spawn(obj, loc, map);
	}

	public static void MakeShipWreckPodCrashingAt(IntVec3 dropCenter, Map map, ActiveTransporterInfo cargo, int openDelay = 120, bool canInstaDropDuringInit = true, bool leaveSlag = false, bool canRoofPunch = false)
	{
		if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out var _, allowFogged: true, canRoofPunch))
		{
			CellFinderLoose.RandomCellWith((IntVec3 cell) => cell.Walkable(map), map);
		}
		cargo.openDelay = openDelay;
		ShipWreckFlying obj = (ShipWreckFlying)ThingMaker.MakeThing(ThingDefOfLocal.ShipWreckFlying);
		obj.cargo = cargo;
		GenSpawn.Spawn(obj, dropCenter, map);
	}

	public static void MakeShipWreckCrashingAt(IntVec3 dropCenter, Map map, List<List<Thing>> thingsGroups, int openDelay = 120, bool canInstaDropDuringInit = true, bool leaveSlag = false, bool canRoofPunch = false)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out var _, allowFogged: true, canRoofPunch))
		{
			CellFinderLoose.RandomCellWith((IntVec3 cell) => cell.Walkable(map), map);
		}
		ActiveTransporterInfo val = new ActiveTransporterInfo();
		foreach (List<Thing> thingsGroup in thingsGroups)
		{
			foreach (Thing item in thingsGroup)
			{
				val.innerContainer.TryAdd(item, item.stackCount);
			}
		}
		val.openDelay = openDelay;
		ShipWreckFlying obj = (ShipWreckFlying)ThingMaker.MakeThing(ThingDefOfLocal.ShipWreckFlying);
		obj.cargo = val;
		GenSpawn.Spawn(obj, dropCenter, map);
	}

	public static void MakeShipPartCrashingAt(IntVec3 dropCenter, ThingDef td, Map map, bool canRoofPunch = false)
	{
		if (!DropCellFinder.TryFindDropSpotNear(dropCenter, map, out var _, allowFogged: true, canRoofPunch))
		{
			CellFinderLoose.RandomCellWith((IntVec3 cell) => cell.Walkable(map), map);
		}
		GenSpawn.Spawn((ShipWreckFlying)ThingMaker.MakeThing(td), dropCenter, map);
	}

	public static void Impact(Thing skyfaller, Map map, Thing resultThing)
	{
		float num = Mathf.Max(Mathf.Max(skyfaller.def.Size.x, skyfaller.def.Size.z), Mathf.Max(skyfaller.Graphic.drawSize.x, skyfaller.Graphic.drawSize.y)) * 2f;
		for (int i = 0; i < 6; i++)
		{
			FleckMaker.ThrowDustPuff(skyfaller.TrueCenter() + Gen.RandomHorizontalVector(1f), map, 1.2f);
		}
		bool flag = SK_Utility.ShouldBreachRoof(skyfaller.Position, skyfaller.Map);
		if (flag)
		{
			GenExplosion.DoExplosion(skyfaller.Position, skyfaller.Map, num, DamageDefOf.Bomb, (Thing)null, GenMath.RoundRandom(num * 5f), -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
		}
		ImpactSound.PlayOneShot(new TargetInfo(skyfaller.Position, skyfaller.Map));
		FleckMaker.ThrowLightningGlow(skyfaller.TrueCenter(), map, num);
		FleckMaker.ThrowSmoke(skyfaller.Position.ToVector3Shifted(), skyfaller.Map, num * 0.25f);
		if (!map.terrainGrid.TerrainAt(skyfaller.Position).HasTag("Water"))
		{
			if (flag)
			{
				Crater obj = (Crater)ThingMaker.MakeThing(ThingDefOfLocal.Crater);
				obj.impactRadius = num;
				DoImpactExplosion(skyfaller, map, num);
				if (!map.components.Exists((MapComponent component) => component.GetType() == typeof(MapCompCameraShaker)))
				{
					map.components.Add(new MapCompCameraShaker(map));
				}
				MapCompCameraShaker.DoShake(num * 0.02f);
				if (num > 6f)
				{
					SK_Utility.GiantExplosionEffect(skyfaller.Position, skyfaller.Map);
				}
				GenSpawn.Spawn(obj, skyfaller.Position, map, Rot4.North);
			}
			else
			{
				if (!map.components.Exists((MapComponent component) => component.GetType() == typeof(MapCompCameraShaker)))
				{
					map.components.Add(new MapCompCameraShaker(map));
				}
				MapCompCameraShaker.DoShake(num * 0.02f);
				foreach (IntVec3 item in GenRadial.RadialCellsAround(skyfaller.Position, num, useCenter: true))
				{
					if (item.InBounds(skyfaller.Map))
					{
						SK_Utility.DamageRoof(item, skyfaller.Map, Rand.RangeInclusive(3750, 5050));
					}
				}
			}
		}
		if (resultThing != null && flag)
		{
			GenSpawn.Spawn(resultThing, skyfaller.Position, map);
		}
		skyfaller.Destroy();
	}

	public static void DoImpactExplosion(Thing instigator, Map map, float radius)
	{
		Explosion explosion = (Explosion)GenSpawn.Spawn(ThingDefOf.Explosion, instigator.Position, map);
		explosion.radius = radius;
		explosion.damType = DamageDefOf.Bomb;
		explosion.instigator = instigator;
		explosion.damAmount = Mathf.RoundToInt((float)(DamageDefOf.Bomb.defaultDamage / 8) * radius);
		explosion.weapon = instigator.def;
		explosion.damageFalloff = true;
		explosion.applyDamageToExplosionCellsNeighbors = true;
		if (instigator.def == ThingDefOfLocal.MeteoriteFlying)
		{
			explosion.postExplosionSpawnChance = 0.25f;
			explosion.postExplosionSpawnThingDef = ThingDefOfLocal.ShipMechChunk;
		}
		explosion.StartExplosion(null, null);
	}

	public static void HitRoof(Thing skyfaller)
	{
		if (skyfaller == null || !SK_Utility.ShouldBreachRoof(skyfaller.Position, skyfaller.Map))
		{
			return;
		}
		CellRect cr = skyfaller.OccupiedRect();
		if (!cr.Cells.Any((IntVec3 x) => x.Roofed(skyfaller.Map)))
		{
			return;
		}
		RoofDef roof = cr.Cells.First((IntVec3 x) => x.Roofed(skyfaller.Map)).GetRoof(skyfaller.Map);
		if (!roof.soundPunchThrough.NullOrUndefined())
		{
			roof.soundPunchThrough.PlayOneShot(new TargetInfo(skyfaller.Position, skyfaller.Map));
		}
		if (roof.filthLeaving != null)
		{
			for (int num = 0; num < 3; num++)
			{
				FilthMaker.TryMakeFilth(skyfaller.Position.RandomAdjacentCell8Way(), skyfaller.Map, roof.filthLeaving);
			}
		}
		RoofCollapserImmediate.DropRoofInCells(cr.ExpandedBy(1).ClipInsideMap(skyfaller.Map).Cells.Where(delegate(IntVec3 c)
		{
			if (!c.IsValid)
			{
				return false;
			}
			if (skyfaller.Map == null)
			{
				return false;
			}
			if (!c.InBounds(skyfaller.Map))
			{
				return false;
			}
			if (cr.Contains(c))
			{
				return true;
			}
			if (c.GetFirstPawn(skyfaller.Map) != null)
			{
				return false;
			}
			Building edifice = c.GetEdifice(skyfaller.Map);
			return edifice == null || !edifice.def.holdsRoof;
		}), skyfaller.Map);
	}

	public static Skyfaller SpawnSkyfaller(ThingDef skyfaller, IEnumerable<Thing> things, IntVec3 pos, Map map)
	{
		Skyfaller skyfaller2 = (Skyfaller)ThingMaker.MakeThing(skyfaller);
		if (things != null)
		{
			skyfaller2.innerContainer.TryAddRangeOrTransfer(things, canMergeWithExistingStacks: false, destroyLeftover: true);
		}
		return (Skyfaller)GenSpawn.Spawn(skyfaller2, pos, map);
	}

	public static void DrawDropSpotShadow(Vector3 center, Rot4 rot, Material material, Vector2 shadowSize, int ticksToImpact)
	{
		if (rot.IsHorizontal)
		{
			Gen.Swap(ref shadowSize.x, ref shadowSize.y);
		}
		ticksToImpact = Mathf.Max(ticksToImpact, 0);
		Vector3 pos = center;
		pos.y = AltitudeLayer.LowPlant.AltitudeFor();
		float num = 1f + (float)ticksToImpact / 100f;
		Vector3 s = new Vector3(num * shadowSize.x, 1f, num * shadowSize.y);
		Color white = Color.white;
		if (ticksToImpact > 150)
		{
			white.a = Mathf.InverseLerp(200f, 150f, ticksToImpact);
		}
		shadowPropertyBlock.SetColor(ShaderPropertyIDs.Color, white);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(pos, rot.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10Back, matrix, material, 0, null, 0, shadowPropertyBlock);
	}

	public static Vector3 SkyfallerPositionChange(IntVec3 position, int ticksBeforeImpact, bool landing = false)
	{
		Vector3 result = position.ToVector3ShiftedWithAltitude(AltitudeLayer.MoteOverhead);
		float num = (landing ? (Mathf.Pow(ticksBeforeImpact, 2f) / 100f) : ((float)ticksBeforeImpact));
		result.x -= num * 0.4f;
		result.z += num * 0.6f;
		return result;
	}

	public static ThingDef GenerateRangedRandomWeapon(float minBaseMarketValue = 1200f)
	{
		return DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == ThingCategory.Item && def.equipmentType == EquipmentType.Primary && def.GetStatValueAbstract(StatDefOf.RangedWeapon_Cooldown) > 0f && !def.destroyOnDrop && def.tradeability != Tradeability.None && def.BaseMarketValue > minBaseMarketValue).RandomElement();
	}

	public static List<Thing> GenerateRandomLootList(float multiplier = 1f, int maxstacks = 8)
	{
		List<Thing> list = new List<Thing>();
		float num = (float)Mathf.FloorToInt(3f + (float)(GenDate.DaysPassed / 50)) * multiplier;
		if (num > (float)maxstacks)
		{
			num = maxstacks;
		}
		for (int i = 0; (float)i < num; i++)
		{
			ThingDef thingDef = RandomPodContentsDef();
			if (thingDef.stackLimit > 1)
			{
				float num2 = (float)Rand.Range(90, 510) * multiplier;
				do
				{
					Thing thing = ThingMaker.MakeThing(thingDef);
					int num3 = (int)((float)Rand.Range(20, 40) * multiplier);
					if (num3 > thing.def.stackLimit)
					{
						num3 = thing.def.stackLimit;
					}
					if ((float)num3 * thing.def.BaseMarketValue > num2)
					{
						num3 = Mathf.FloorToInt(num2 / thing.def.BaseMarketValue);
					}
					if (num3 == 0)
					{
						num3 = 1;
					}
					thing.stackCount = num3;
					list.Add(thing);
					num2 -= (float)num3 * thingDef.BaseMarketValue;
				}
				while (list.Count < maxstacks && num2 > thingDef.BaseMarketValue);
			}
			else if (thingDef.MadeFromStuff)
			{
				ThingDef stuff = GenStuff.RandomStuffFor(thingDef);
				Thing item = ThingMaker.MakeThing(thingDef, stuff);
				list.Add(item);
			}
			else
			{
				Thing item2 = ThingMaker.MakeThing(thingDef);
				list.Add(item2);
			}
		}
		return list;
	}

	public static void GenerateRandomLootNear(IntVec3 position, Map map, float multiplier = 1f, int maxstacks = 8)
	{
		foreach (Thing item in GenerateRandomLootList(multiplier, maxstacks))
		{
			GenPlace.TryPlaceThing(item, position, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		}
	}

	public static ThingDef RandomPodContentsDef()
	{
		Func<ThingDef, bool> isAmmo = (ThingDef d) => d.thingCategories != null && d.thingCategories.Contains(ThingCategoryDefOfLocal.Ammo);
		Func<ThingDef, bool> isNotTrash = (ThingDef d) => d.FirstThingCategory != ThingCategoryDefOf.MeatRaw && d.FirstThingCategory != ThingCategoryDefOf.Leathers && d.FirstThingCategory != ThingCategoryDefOf.Chunks && d.FirstThingCategory != ThingCategoryDefOf.StoneBlocks;
		float value = Rand.Value;
		if ((double)value <= 0.3)
		{
			int numAmmo = DefDatabase<ThingDef>.AllDefs.Where(isAmmo).Count();
			return DefDatabase<ThingDef>.AllDefs.Where((ThingDef d) => d.category == ThingCategory.Item && isNotTrash(d) && d.tradeability != Tradeability.None && d.equipmentType == EquipmentType.None && d.BaseMarketValue >= 1f && d.BaseMarketValue < 40f && !d.HasComp(typeof(CompHatcher))).RandomElementByWeight(delegate(ThingDef d)
			{
				float num = 100f;
				if (isAmmo(d))
				{
					num *= 3f * (float)numAmmo;
				}
				return num;
			});
		}
		if ((double)value <= 0.6)
		{
			return DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == ThingCategory.Item && def.defName.Contains(StaticStrings.AmmoString) && !def.destroyOnDrop && def.tradeability != Tradeability.None && def.BaseMarketValue > 0.5f && def.BaseMarketValue < 6f).RandomElement();
		}
		if ((double)value <= 0.8)
		{
			float weaponcost = 500f + (float)(GenDate.DaysPassed * 5);
			return DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == ThingCategory.Item && isNotTrash(def) && !def.destroyOnDrop && def.tradeability != Tradeability.None && def.BaseMarketValue > 100f && def.BaseMarketValue < weaponcost).RandomElementByWeight((ThingDef def) => 100f);
		}
		return new List<ThingDef>
		{
			ThingDefOf.ComponentIndustrial,
			ThingDefOf.ComponentSpacer,
			ThingDefOf.Silver,
			ThingDefOf.Gold
		}.RandomElement();
	}

	public static bool TryFindCell(out IntVec3 cell, Map map)
	{
		int mineablesCountRange = ThingSetMaker_Meteorite.MineablesCountRange.max;
		ThingDef fixedMeteoriteIncoming = ThingDefOfLocal.FixedMeteoriteIncoming;
		Map map2 = map;
		return CellFinderLoose.TryFindSkyfallerCell(fixedMeteoriteIncoming, map2, TerrainAffordanceDefOf.Walkable, out cell, 10, default(IntVec3), -1, true, false, false, false, true, false, (Predicate<IntVec3>)delegate(IntVec3 x)
		{
			int num = Mathf.CeilToInt(Mathf.Sqrt(mineablesCountRange)) + 2;
			CellRect cellRect = CellRect.CenteredOn(x, num, num);
			int num2 = 0;
			foreach (IntVec3 item in cellRect)
			{
				if (item.InBounds(map) && item.Standable(map))
				{
					num2++;
				}
			}
			return num2 >= mineablesCountRange;
		});
	}
}


