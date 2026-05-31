using System;
using UnityEngine;
using Verse;

namespace SK;

public class Dialog_StockpileColorCustom : Window
{
	private Designator_ZoneAddColorableStockpile callingThing;

	public override Vector2 InitialSize => new Vector2(400f, 250f);

	public Dialog_StockpileColorCustom(Designator_ZoneAddColorableStockpile caller)
	{
		callingThing = caller;
		onlyOneOfTypeAllowed = true;
		closeOnClickedOutside = false;
		doCloseButton = false;
		doCloseX = false;
	}

	public override void DoWindowContents(Rect inRect)
	{
		Rect rect = new Rect(10f, 10f, inRect.width - 20f, 25f);
		callingThing.StockpileColor.r = Widgets.HorizontalSlider(rect, callingThing.StockpileColor.r, 0f, 1f, middleAlignment: false, "RedLabel".Translate());
		Rect rect2 = new Rect(10f, 45f, inRect.width - 20f, 25f);
		callingThing.StockpileColor.b = Widgets.HorizontalSlider(rect2, callingThing.StockpileColor.b, 0f, 1f, middleAlignment: false, "BlueLabel".Translate());
		Rect rect3 = new Rect(10f, 80f, inRect.width - 20f, 25f);
		callingThing.StockpileColor.g = Widgets.HorizontalSlider(rect3, callingThing.StockpileColor.g, 0f, 1f, middleAlignment: false, "GreenLabel".Translate());
		Rect rect4 = new Rect(10f, 115f, inRect.width - 20f, 25f);
		callingThing.StockpileColor.a = Widgets.HorizontalSlider(rect4, callingThing.StockpileColor.a, 0f, 1f, middleAlignment: false, "AlphaLabel".Translate());
		Rect rect5 = new Rect(10f, 150f, inRect.width - 20f, 25f);
		Color stockpileColor = callingThing.StockpileColor;
		Widgets.DrawBoxSolid(rect5, stockpileColor);
		if (Widgets.ButtonText(new Rect(inRect.width / 2f - 105f, inRect.height - 35f, 100f, 25f), "UseColorLabel".Translate(), drawBackground: true, doMouseoverSound: false))
		{
			Find.DesignatorManager.Select(callingThing);
			Close();
		}
		if (Widgets.ButtonText(new Rect(inRect.width / 2f + 5f, inRect.height - 35f, 100f, 25f), "RandomColorLabel".Translate(), drawBackground: true, doMouseoverSound: false))
		{
			System.Random random = new System.Random(Rand.Int);
			callingThing.StockpileColor.r = (float)random.NextDouble();
			callingThing.StockpileColor.b = (float)random.NextDouble();
			callingThing.StockpileColor.g = (float)random.NextDouble();
		}
	}
}


