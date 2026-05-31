using RimWorld;

namespace SkyMind;

[DefOf]
public static class TraitDefOfAI
{
	public static TraitDef Dumb;

	public static TraitDef Paranoid;

	public static TraitDef Reaver;

	public static TraitDef ChaoticGenius;

	public static TraitDef Ignorant;

	public static TraitDef Strong;

	public static TraitDef Weak;

	public static TraitDef Pragmatist;

	public static TraitDef Personality;

	public static TraitDef Constitution;

	public static TraitDef Masochist;

	public static TraitDef Wimp;

	public static TraitDef Neurotic;

	public static TraitDef Bravery;

	static TraitDefOfAI()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(TraitDefOfAI));
	}
}

