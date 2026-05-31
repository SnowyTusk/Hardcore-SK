using UnityEngine;
using Verse;

namespace SK.Events;

[StaticConstructorOnStartup]
public class WeatherOverlay_StrongWind : SkyOverlay
{
	private static readonly Material FogOverlayWorld = MatLoader.LoadMat("Weather/FogOverlayWorld");

	private readonly Material worldOverlayMat;

	public WeatherOverlay_StrongWind()
	{
		worldOverlayMat = FogOverlayWorld;
	}

	public override void TickOverlay(Map map, float lerpFactor)
	{
	}

	public override void DrawOverlay(Map map)
	{
		DrawWorldOverlay(map, worldOverlayMat);
	}

	public override void SetOverlayColor(Color color)
	{
		ForcedOverlayColor = color;
		worldOverlayMat.color = color;
	}
}


