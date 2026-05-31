using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public static class Icon
{
	public static readonly Texture2D GrowZone;

	public static readonly Texture2D ShareSowTag;

	public static readonly Texture2D ShareLightColor;

	public static readonly Texture2D SelectLightColor;

	public static readonly Texture2D HelpMenuArrowUp;

	public static readonly Texture2D HelpMenuArrowDown;

	public static readonly Texture2D HelpMenuArrowRight;

	static Icon()
	{
		ShareLightColor = ContentFinder<Texture2D>.Get("UI/Icons/Commands/ShareLightColor");
		SelectLightColor = ContentFinder<Texture2D>.Get("UI/Icons/Commands/SelectLightColor");
	}
}


