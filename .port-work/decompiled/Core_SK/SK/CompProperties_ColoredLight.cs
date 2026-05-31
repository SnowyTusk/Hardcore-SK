using System.Collections.Generic;
using Verse;

namespace SK;

public class CompProperties_ColoredLight : CompProperties
{
	public string requiredResearch = "ColoredLights";

	public int Default;

	public List<ColorName> color;

	public bool useColorPicker;

	public bool hideGizmos;

	public List<string> colors;

	public CompProperties_ColoredLight()
	{
		compClass = typeof(CompColoredLight);
	}
}


