using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

internal class TimersTab : MainTabWindow
{
	private static float hourWidth = 20.833334f;

	private bool currentState;

	public TimeOfDaySwitch CurrentTimer { get; set; }

	public override Vector2 RequestedTabSize => new Vector2(550f, 160f);

	public override void DoWindowContents(Rect fillRect)
	{
		GUI.BeginGroup(fillRect);
		Rect position = new Rect(0f, 0f, fillRect.width, 65f);
		GUI.BeginGroup(position);
		Rect rect = new Rect(0f, 0f, 191f, position.height);
		drawTimeAssignmentSelectorGrid(rect);
		float num = 0f;
		Text.Font = GameFont.Tiny;
		Text.Anchor = TextAnchor.LowerLeft;
		for (int i = 0; i < 24; i++)
		{
			Widgets.Label(new Rect(num + 4f, 0f, hourWidth, position.height + 3f), i.ToString());
			num += hourWidth;
		}
		GUI.EndGroup();
		Text.Font = GameFont.Small;
		Text.Anchor = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		Rect rect2 = new Rect(0f, position.height, fillRect.width, fillRect.height - position.height);
		drawTimerRow(rect2);
		GUI.EndGroup();
	}

	private void drawTimeAssignmentSelectorGrid(Rect rect)
	{
		rect.yMax -= 2f;
		Rect rect2 = rect;
		rect2.xMax = rect2.center.x;
		rect2.yMax = rect2.center.y;
		drawTimeAssignmentSelectorFor(rect2, state: true);
		rect2.x += rect2.width;
		drawTimeAssignmentSelectorFor(rect2, state: false);
	}

	private void drawTimeAssignmentSelectorFor(Rect rect, bool state)
	{
		rect = rect.ContractedBy(2f);
		GUI.DrawTexture(rect, state ? TimeOfDaySwitch.OnColor : TimeOfDaySwitch.OffColor);
		if (Widgets.ButtonInvisible(rect, doMouseoverSound: false))
		{
			currentState = state;
			SoundDefOf.Tick_High.PlayOneShotOnCamera();
		}
		GUI.color = Color.white;
		if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}
		Text.Font = GameFont.Small;
		Text.Anchor = TextAnchor.MiddleCenter;
		GUI.color = Color.white;
		Widgets.Label(rect, (state ? "onLabel".Translate() : "OffLabel".Translate()).CapitalizeFirst());
		Text.Anchor = TextAnchor.UpperLeft;
		if (currentState == state)
		{
			Widgets.DrawBox(rect, 2);
		}
	}

	private void drawTimerRow(Rect rect)
	{
		GUI.BeginGroup(rect);
		float num = 0f;
		for (int i = 0; i < 24; i++)
		{
			Rect rect2 = new Rect(num, 0f, hourWidth, 30f);
			DoTimeAssignment(rect2, i);
			num += hourWidth;
		}
		GUI.EndGroup();
	}

	private void DoTimeAssignment(Rect rect, int hour)
	{
		rect = rect.ContractedBy(1f);
		bool state = CurrentTimer.GetState(hour);
		GUI.DrawTexture(rect, state ? TimeOfDaySwitch.OnColor : TimeOfDaySwitch.OffColor);
		if (Mouse.IsOver(rect))
		{
			Widgets.DrawBox(rect, 2);
			if (state != currentState && Input.GetMouseButton(0))
			{
				SoundDefOf.Designate_DragStandard_Changed.PlayOneShotOnCamera();
				CurrentTimer.SetState(hour, currentState);
			}
		}
	}
}


