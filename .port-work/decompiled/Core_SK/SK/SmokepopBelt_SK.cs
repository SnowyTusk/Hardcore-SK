using RimWorld;
using Verse;

namespace SK;

public class SmokepopBelt_SK : Apparel
{
	public override void Notify_BulletImpactNearby(BulletImpactData impactData)
	{
		base.Notify_BulletImpactNearby(impactData);
		Pawn wearer = base.Wearer;
		if (wearer != null && !wearer.Dead && wearer.Spawned && !wearer.IsColonist && !impactData.bullet.def.projectile.damageDef.isExplosive && impactData.bullet.Launcher != null && impactData.bullet.Launcher.HostileTo(wearer))
		{
			wearer.Position.GetGas(wearer.Map);
			if (!impactData.bullet.def.projectile.damageDef.isExplosive && impactData.bullet.Launcher is Building_Turret && impactData.bullet.Launcher != null && impactData.bullet.Launcher.HostileTo(base.Wearer) && !wearer.IsColonist && wearer.Spawned && !wearer.Position.AnyGas(wearer.Map, GasType.BlindSmoke))
			{
				Verb_SmokePop.Pop(this.TryGetComp<CompApparelReloadable>());
			}
		}
	}
}


