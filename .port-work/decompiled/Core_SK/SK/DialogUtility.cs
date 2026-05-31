using System;
using UnityEngine;
using Verse;

namespace SK;

public static class DialogUtility
{
	public const float BottomAreaHeight = 38f;

	private static readonly Vector2 BottomButSize = new Vector2(150f, 38f);

	public static void DoNextBackButtons(Rect innerRect, string nextLabel, Action nextAct, Action backAct)
	{
		float y = innerRect.height - 38f;
		Text.Font = GameFont.Small;
		if (backAct != null && Widgets.ButtonText(new Rect(0f, y, BottomButSize.x, BottomButSize.y), "Back".Translate(), drawBackground: true, doMouseoverSound: false))
		{
			backAct();
		}
		if (nextAct != null && Widgets.ButtonText(new Rect(innerRect.width - BottomButSize.x, y, BottomButSize.x, BottomButSize.y), nextLabel, drawBackground: true, doMouseoverSound: false))
		{
			nextAct();
		}
	}

	public static bool DoMiddleButton(Rect innerRect, string label)
	{
		float y = innerRect.height - 38f;
		return Widgets.ButtonText(new Rect(innerRect.width / 2f - BottomButSize.x / 2f, y, BottomButSize.x, BottomButSize.y), label, drawBackground: true, doMouseoverSound: false);
	}
}


