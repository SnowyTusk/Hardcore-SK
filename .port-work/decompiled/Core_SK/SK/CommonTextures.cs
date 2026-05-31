using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public static class CommonTextures
{
	public static Texture2D FullTexFuel;

	public static Texture2D FullTexFuelCount;

	public static Texture2D FullTexBurnerLow;

	public static Texture2D FullTexBurnerHight;

	public static Texture2D EmptyTex;

	public static Texture2D IconBGTex;

	static CommonTextures()
	{
		IconBGTex = ContentFinder<Texture2D>.Get("UI/Widgets/DesButBG");
		FullTexFuel = SolidColorMaterials.NewSolidColorTexture(new Color(0.7f, 0.7f, 1f));
		FullTexFuelCount = SolidColorMaterials.NewSolidColorTexture(new Color(0f, 0.7f, 1f));
		FullTexBurnerLow = SolidColorMaterials.NewSolidColorTexture(new Color(1f, 0.41f, 0f));
		FullTexBurnerHight = SolidColorMaterials.NewSolidColorTexture(new Color(0.75f, 0f, 0f));
		EmptyTex = SolidColorMaterials.NewSolidColorTexture(Color.gray);
	}
}


