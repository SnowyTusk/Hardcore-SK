using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal static class TicksPerSecond
{
	private static DateTime PrevTime;

	private static int PrevTicks;

	private static int TPSActual;

	public static int gameTick;

	public static int newGameTick;

	public static float raidPoints;

	static TicksPerSecond()
	{
		PrevTicks = -1;
		TPSActual = 0;
	}

	public static void RimWorld_GlobalControlsUtility_DoTimespeedControls_Postfix(float leftX, float width, ref float curBaseY)
	{
		float tickRateMultiplier = Find.TickManager.TickRateMultiplier;
		int num = (int)Math.Round((tickRateMultiplier == 0f) ? 0f : (60f * tickRateMultiplier));
		if (PrevTicks == -1)
		{
			PrevTicks = GenTicks.TicksAbs;
			PrevTime = DateTime.Now;
		}
		else
		{
			DateTime now = DateTime.Now;
			if (now.Second != PrevTime.Second)
			{
				PrevTime = now;
				TPSActual = GenTicks.TicksAbs - PrevTicks;
				PrevTicks = GenTicks.TicksAbs;
			}
		}
		Rect rect = new Rect(leftX - 20f, curBaseY - 26f, width + 20f - 7f, 26f);
		Text.Anchor = TextAnchor.MiddleRight;
		gameTick = Find.TickManager.TicksGame;
		if (gameTick >= newGameTick)
		{
			Map currentMap = Find.CurrentMap;
			raidPoints = ((currentMap != null) ? Mathf.Round(StorytellerUtility.DefaultThreatPointsNow(currentMap)) : 0f);
			newGameTick = Find.TickManager.TicksGame + 2000;
		}
		Widgets.Label(rect, "TPS: " + TPSActual + "(" + num + ") P: " + raidPoints);
		Text.Anchor = TextAnchor.UpperLeft;
		curBaseY -= 26f;
	}
}


