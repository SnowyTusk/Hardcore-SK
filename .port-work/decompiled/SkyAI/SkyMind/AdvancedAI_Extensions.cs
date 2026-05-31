using System;
using UnityEngine;
using Verse;

namespace SkyMind;

internal static class AdvancedAI_Extensions
{
	public static void SkyAiDebug(this Pawn pawn, bool debug, string debugLog)
	{
		if (debug && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message(debugLog ?? "");
		}
	}

	public static void Slider(this Listing_Standard list, ref int value, int min, int max, Func<string> label, int roundToAsInt, float gap = 10f)
	{
		float value2 = value;
		float gapHeight = HorizontalSlider(list.GetRect(gap), ref value2, min, max, label?.Invoke(), 1f);
		value = value2.RoundToAsInt(roundToAsInt);
		list.Gap(gapHeight);
	}

	public static void Slider(this Listing_Standard list, ref float value, float min, float max, Func<string> label, float roundTo = -1f, float gap = 10f)
	{
		float gapHeight = HorizontalSlider(list.GetRect(gap), ref value, min, max, label?.Invoke(), roundTo);
		list.Gap(gapHeight);
	}

	public static float HorizontalSlider(Rect rect, ref float value, float leftValue, float rightValue, string label = null, float roundTo = -1f)
	{
		if (label != null)
		{
			TextAnchor anchor = Text.Anchor;
			GameFont font = Text.Font;
			Text.Font = GameFont.Tiny;
			Text.Anchor = TextAnchor.UpperLeft;
			Widgets.Label(rect, label);
			Text.Anchor = anchor;
			Text.Font = font;
			rect.y += 8f;
		}
		value = GUI.HorizontalSlider(rect, value, leftValue, rightValue);
		if (roundTo > 0f)
		{
			value = (float)Mathf.RoundToInt(value / roundTo) * roundTo;
		}
		if (4f + label == null)
		{
			return 0f;
		}
		return 8f;
	}

	public static int RoundToAsInt(this float num, int factor)
	{
		return (int)(Math.Round((double)num / (double)factor, 0) * (double)factor);
	}
}

