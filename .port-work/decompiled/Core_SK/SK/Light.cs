using System.Collections.Generic;
using Verse;

namespace SK;

public static class Light
{
	public static List<ColorName> Color = new List<ColorName>
	{
		new ColorName("white", "SK_colorWhite".Translate(), new ColorInt(217, 217, 217, 0)),
		new ColorName("red", "SK_colorRed".Translate(), new ColorInt(217, 0, 0, 0)),
		new ColorName("green", "SK_colorGreen".Translate(), new ColorInt(0, 217, 0, 0)),
		new ColorName("blue", "SK_colorBlue".Translate(), new ColorInt(0, 0, 217, 0)),
		new ColorName("yellow", "SK_colorYellow".Translate(), new ColorInt(217, 217, 43, 0)),
		new ColorName("orange", "SK_colorOrange".Translate(), new ColorInt(255, 132, 0, 0)),
		new ColorName("purple", "SK_colorPurple".Translate(), new ColorInt(185, 61, 205, 0)),
		new ColorName("warm", "SK_colorWarm".Translate(), new ColorInt(232, 187, 113, 0)),
		new ColorName("cold", "SK_colorCold".Translate(), new ColorInt(113, 187, 232, 0))
	};
}


