using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class FleckDefOfLocal
{
	public static FleckDef MusicNote;

	public static FleckDef ShieldEffect;

	public static FleckDef MicroSparksRed;

	public static FleckDef MicroSparksGreen;

	public static FleckDef ScanBlue;

	public static FleckDef HealGreen;

	public static FleckDef LightningGlowGreen;

	public static FleckDef LightningGlowBlue;

	public static FleckDef SmokeWhite;

	public static FleckDef SmokeBlack;

	public static FleckDef SmokeBlack_Signal;

	public static FleckDef PoisonSmoke;

	public static FleckDef IonPulse;

	public static FleckDef IonGlow;

	static FleckDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(FleckDefOfLocal));
	}
}


