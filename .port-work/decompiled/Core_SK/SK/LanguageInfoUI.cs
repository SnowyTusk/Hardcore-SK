using UnityEngine;
using Verse;

namespace SK;

public class LanguageInfoUI : Window
{
	private string text;

	public static void Open()
	{
		Find.WindowStack.Add(new LanguageInfoUI());
	}

	private LanguageInfoUI()
	{
		drawShadow = true;
		draggable = false;
		doCloseX = false;
		doCloseButton = false;
	}

	public override void DoWindowContents(Rect inRect)
	{
		DrawNormal(inRect);
	}

	public override void Close(bool doCloseSound = true)
	{
		base.Close(doCloseSound);
	}

	private void DrawNormal(Rect inRect)
	{
		if (text == null)
		{
			text = LanguageInfo.LoadText();
		}
		Texture2D texture2D = ContentFinder<Texture2D>.Get("UI/hsk");
		int width = texture2D.width;
		int num = 2;
		Widgets.DrawTextureFitted(new Rect((inRect.width - (float)width) * 0.5f, inRect.y, width, 75f), (Texture)texture2D, (float)num);
		Widgets.TextArea(new Rect(inRect.x, inRect.y + 80f, inRect.width, inRect.height - 50f - 80f), text, readOnly: true);
		Vector2 vector = Text.CalcSize("OK");
		vector.x += 20f;
		if (Widgets.ButtonText(new Rect(inRect.xMax - vector.x - 10f, inRect.yMax - 40f, vector.x, 30f), "OK"))
		{
			Close();
		}
	}
}


