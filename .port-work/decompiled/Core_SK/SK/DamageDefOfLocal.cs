using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class DamageDefOfLocal
{
	public static DamageDef Optic;

	public static DamageDef Plasma;

	public static DamageDef PlasmaFlame;

	public static DamageDef Microwave;

	public static DamageDef LaserBurn;

	static DamageDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DamageDefOfLocal));
	}
}


