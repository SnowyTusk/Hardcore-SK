using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

[StaticConstructorOnStartup]
public class WeatherOverlay_DustCloud : SkyOverlay
{
	private static readonly Material DustCloudOverlay = (Material)AccessTools.Field(typeof(WeatherOverlay_Fog), "FogOverlayWorld").GetValue(new WeatherOverlay_Fog());

	private readonly Material worldOverlayMat;

	public WeatherOverlay_DustCloud()
	{
		worldOverlayMat = DustCloudOverlay;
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


