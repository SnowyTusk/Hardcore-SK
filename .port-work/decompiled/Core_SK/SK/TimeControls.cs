using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

[StaticConstructorOnStartup]
public static class TimeControls
{
	public enum Option
	{
		Slow,
		Normal,
		Fast,
		Half,
		Ignore
	}

	public static Option currSetting = Option.Normal;

	private static readonly TimeSpeed[] CachedTimeSpeedValues = (TimeSpeed[])Enum.GetValues(typeof(TimeSpeed));

	private static Texture2D tex;

	private static void PlaySoundOf(TimeSpeed speed)
	{
		SoundDef soundDef = null;
		switch (speed)
		{
		case TimeSpeed.Paused:
			soundDef = SoundDefOf.Clock_Stop;
			break;
		case TimeSpeed.Normal:
			soundDef = SoundDefOf.Clock_Normal;
			break;
		case TimeSpeed.Fast:
			soundDef = SoundDefOf.Clock_Fast;
			break;
		case TimeSpeed.Superfast:
			soundDef = SoundDefOf.Clock_Superfast;
			break;
		case TimeSpeed.Ultrafast:
			soundDef = SoundDefOf.Clock_Superfast;
			break;
		}
		soundDef?.PlayOneShotOnCamera();
	}

	public static void DoConfigGUI(Rect timeRect)
	{
		if (Mouse.IsOver(timeRect) && Event.current.button == 1 && Event.current.type == EventType.MouseDown)
		{
			FloatMenu window = new FloatMenu(new List<FloatMenuOption>
			{
				new FloatMenuOption(string.Format("Slow".Translate() + " {0}", (currSetting == Option.Slow) ? "V" : ""), delegate
				{
					currSetting = Option.Slow;
				}),
				new FloatMenuOption(string.Format("Normal".Translate() + " {0}", (currSetting == Option.Normal) ? "V" : ""), delegate
				{
					currSetting = Option.Normal;
				}),
				new FloatMenuOption(string.Format("Fast".Translate() + " {0}", (currSetting == Option.Fast) ? "V" : ""), delegate
				{
					currSetting = Option.Fast;
				}),
				new FloatMenuOption(string.Format("Half".Translate() + " {0}", (currSetting == Option.Half) ? "V" : ""), delegate
				{
					currSetting = Option.Half;
				}),
				new FloatMenuOption(string.Format("Ignore".Translate() + " {0}", (currSetting == Option.Ignore) ? "V" : ""), delegate
				{
					currSetting = Option.Ignore;
				})
			}, "EventSpeed".Translate());
			Find.WindowStack.Add(window);
			Event.current.Use();
		}
	}

	public static void DoTimeControlsGUI(Rect timerRect)
	{
		DoConfigGUI(timerRect);
		timerRect.x -= 14f;
		TickManager tickManager = Find.TickManager;
		GUI.BeginGroup(timerRect);
		Rect rect = new Rect(0f, 0f, 28f, 24f);
		for (int i = 0; i < CachedTimeSpeedValues.Length; i++)
		{
			TimeSpeed timeSpeed = CachedTimeSpeedValues[i];
			LongEventHandler.ExecuteWhenFinished(delegate
			{
				tex = TimeControlsTex._SpeedButtonTextures[(uint)timeSpeed];
			});
			if (Widgets.ButtonImage(rect, tex))
			{
				if (timeSpeed == TimeSpeed.Paused)
				{
					tickManager.TogglePaused();
				}
				else
				{
					tickManager.CurTimeSpeed = timeSpeed;
				}
				PlaySoundOf(tickManager.CurTimeSpeed);
				PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.TimeControls, KnowledgeAmount.SpecificInteraction);
			}
			if (tickManager.CurTimeSpeed == timeSpeed)
			{
				GUI.DrawTexture(rect, TexUI.HighlightTex);
			}
			rect.x += rect.width;
		}
		if (Find.TickManager.slower.ForcedNormalSpeed)
		{
			Widgets.DrawLineHorizontal(rect.width * 2f, rect.height / 2f, rect.width * 3f);
		}
		GUI.EndGroup();
		GenUI.AbsorbClicksInRect(timerRect);
		UIHighlighter.HighlightOpportunity(timerRect, "TimeControls");
		if (Event.current.type == EventType.KeyDown)
		{
			if (KeyBindingDefOf.TogglePause.KeyDownEvent)
			{
				Find.TickManager.TogglePaused();
				PlaySoundOf(Find.TickManager.CurTimeSpeed);
				PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.Pause, KnowledgeAmount.SpecificInteraction);
				Event.current.Use();
			}
			if (KeyBindingDefOf.TimeSpeed_Normal.KeyDownEvent)
			{
				Find.TickManager.CurTimeSpeed = TimeSpeed.Normal;
				PlaySoundOf(Find.TickManager.CurTimeSpeed);
				PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.TimeControls, KnowledgeAmount.SpecificInteraction);
				Event.current.Use();
			}
			if (KeyBindingDefOf.TimeSpeed_Fast.KeyDownEvent)
			{
				Find.TickManager.CurTimeSpeed = TimeSpeed.Fast;
				PlaySoundOf(Find.TickManager.CurTimeSpeed);
				PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.TimeControls, KnowledgeAmount.SpecificInteraction);
				Event.current.Use();
			}
			if (KeyBindingDefOf.TimeSpeed_Superfast.KeyDownEvent)
			{
				Find.TickManager.CurTimeSpeed = TimeSpeed.Superfast;
				PlaySoundOf(Find.TickManager.CurTimeSpeed);
				PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.TimeControls, KnowledgeAmount.SpecificInteraction);
				Event.current.Use();
			}
			if (KeyBindingDefOf.TimeSpeed_Ultrafast.KeyDownEvent)
			{
				Find.TickManager.CurTimeSpeed = TimeSpeed.Ultrafast;
				PlaySoundOf(Find.TickManager.CurTimeSpeed);
				Event.current.Use();
			}
			if (Prefs.DevMode && KeyBindingDefOf.Dev_TickOnce.KeyDownEvent && tickManager.CurTimeSpeed == TimeSpeed.Paused)
			{
				tickManager.DoSingleTick();
				SoundDefOf.Clock_Stop.PlayOneShotOnCamera();
			}
		}
	}
}


