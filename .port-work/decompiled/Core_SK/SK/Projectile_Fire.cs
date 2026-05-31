using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Projectile_Fire : Projectile
{
	public override Quaternion ExactRotation
	{
		get
		{
			Vector3 forward = destination - origin;
			forward.y = 0f;
			return Quaternion.LookRotation(forward);
		}
	}

	protected override void Impact(Thing hitThing, bool blockedByShield = false)
	{
		Ignite();
	}

	protected virtual void Ignite()
	{
		Map map = base.Map;
		Destroy();
		float explosionChanceToStartFire = def.projectile.explosionChanceToStartFire;
		float explosionRadius = def.projectile.explosionRadius;
		List<IntVec3> list = SimplePool<List<IntVec3>>.Get();
		list.Clear();
		list.AddRange(def.projectile.damageDef.Worker.ExplosionCellsToHit(base.Position, map, explosionRadius));
		FleckMaker.Static(base.Position, map, FleckDefOf.ExplosionFlash, explosionRadius * 4f);
		for (int i = 0; i < 4; i++)
		{
			FleckMaker.ThrowSmoke(base.Position.ToVector3Shifted() + Gen.RandomHorizontalVector(explosionRadius * 0.7f), map, explosionRadius * 0.6f);
		}
		if (Rand.Chance(explosionChanceToStartFire))
		{
			foreach (IntVec3 item in list)
			{
				float num = explosionRadius - item.DistanceTo(base.Position);
				if (num > 0.1f)
				{
					FireUtility.TryStartFireIn(item, map, num, null);
				}
			}
		}
		if (def.projectile.explosionEffect != null)
		{
			Effecter effecter = def.projectile.explosionEffect.Spawn();
			effecter.Trigger(new TargetInfo(base.Position, map), new TargetInfo(base.Position, map));
			effecter.Cleanup();
		}
		GenExplosion.DoExplosion(base.Position, map, def.projectile.explosionRadius, def.projectile.damageDef, launcher, DamageAmount, -1f, def.projectile.soundExplode, equipmentDef, def, intendedTarget.Thing, def.projectile.postExplosionSpawnThingDef, def.projectile.postExplosionSpawnChance, def.projectile.postExplosionSpawnThingCount, def.projectile.postExplosionGasType, (float?)null, 255, def.projectile.applyDamageToExplosionCellsNeighbors, def.projectile.preExplosionSpawnThingDef, def.projectile.preExplosionSpawnChance, def.projectile.preExplosionSpawnThingCount, def.projectile.explosionChanceToStartFire, def.projectile.explosionDamageFalloff, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
	}
}


