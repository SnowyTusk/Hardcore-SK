using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class SoundDefOfLocal
{
	public static SoundDef MortarRound_PreImpact;

	public static SoundDef EqEvent;

	public static SoundDef SaEvent;

	public static SoundDef EnergyShield_AbsorbDamage;

	public static SoundDef EnergyShield_Broken;

	public static SoundDef EnergyShield_Reset;

	public static SoundDef DropPod_Fall;

	public static SoundDef DropPod_Fall_OneShot;

	public static SoundDef DropPod_Open;

	public static SoundDef PowerShieldReset;

	public static SoundDef PowerShieldBroken;

	public static SoundDef Building_Complete;

	public static SoundDef Door_OpenPowered;

	public static SoundDef Door_ClosePowered;

	public static SoundDef PickHit;

	public static SoundDef MetalHitImportant;

	public static SoundDef Roof_Collapse;

	public static SoundDef ChunkRock_Drop;

	public static SoundDef FeralEvent;

	public static SoundDef NukeExplosion;

	public static SoundDef NukeSiren;

	public static SoundDef NukeLaunch;

	public static SoundDef IceVortex;

	public static SoundDef Sandstorm;

	public static SoundDef Pawn_Insectoid_Landing;

	public static SoundDef FishTrap_Splash;

	static SoundDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(SoundDefOfLocal));
	}
}


