using UnityEngine;
using Verse;

namespace SK;

public class Window_ThingFilter : Window
{
	private readonly CompFueled burner;

	private ThingFilterUI.UIState thingFilterState = new ThingFilterUI.UIState();

	public Window_ThingFilter(CompFueled burner, float offsetY)
	{
		closeOnAccept = true;
		closeOnCancel = true;
		closeOnClickedOutside = true;
		windowRect.width = 280f;
		windowRect.height = 200f;
		windowRect.x = 0f;
		windowRect.y = offsetY + windowRect.height;
		this.burner = burner;
	}

	public override void PreOpen()
	{
		base.PreOpen();
		thingFilterState.quickSearch.Reset();
	}

	public override void DoWindowContents(Rect inRect)
	{
		ThingFilterUI.DoThingFilterConfigWindow(inRect, thingFilterState, burner.filterFuelCurrent, burner.FuelFilter);
	}
}


