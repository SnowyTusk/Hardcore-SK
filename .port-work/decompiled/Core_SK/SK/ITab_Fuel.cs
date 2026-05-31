using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class ITab_Fuel : ITab
{
	public CompFueled burner;

	public override bool IsVisible
	{
		get
		{
			if (base.SelThing.Faction != null && base.SelThing.Faction == Faction.OfPlayer)
			{
				return true;
			}
			return false;
		}
	}

	public ITab_Fuel()
	{
		labelKey = "Fuel";
	}

	public override void TabUpdate()
	{
		base.TabUpdate();
		if (burner != null && burner.parent != null)
		{
			burner.TryDrawIngredientSearchRadiusOnMap(burner.parent.Position);
		}
	}

	protected override void FillTab()
	{
		burner = base.SelThing.TryGetComp<CompFueled>();
		size = new Vector2(432f, 242f);
		Rect position = new Rect(0f, 0f, size.x, size.y).ContractedBy(8f);
		Text.Anchor = TextAnchor.MiddleCenter;
		GUI.BeginGroup(position);
		Rect rect = new Rect(0f, 0f, position.width / 2f, 30f);
		if (Widgets.ButtonText(rect, "FuelFilter".Translate()))
		{
			Find.WindowStack.Add(new Window_ThingFilter(burner, 105f));
		}
		burner.filterFuelCurrent.SetDisallowAll(burner.FuelFilter.AllowedThingDefs);
		Rect rect2 = new Rect(0f, rect.height + 8f, rect.width, position.height - (rect.height + 8f));
		Widgets.DrawMenuSection(rect2);
		rect2 = rect2.ContractedBy(8f);
		if (burner.currentFuelDef != null && burner.Fuel > 0f)
		{
			if (Widgets.ButtonInvisible(rect2))
			{
				List<FloatMenuOption> options = new List<FloatMenuOption>
				{
					new FloatMenuOption("FuelInfo".Translate(), delegate
					{
						Find.WindowStack.Add(new Dialog_InfoCard(burner.currentFuelDef));
					}),
					new FloatMenuOption("FuelDrop".Translate(), delegate
					{
						burner.DropFuel();
					})
				};
				Find.WindowStack.Add(new FloatMenu(options, string.Empty));
			}
			GUI.BeginGroup(rect2);
			Rect rect3 = new Rect(0f, 0f, 60f, 60f);
			Widgets.DrawTextureFitted(rect3, (Texture)CommonTextures.IconBGTex, 1f);
			Widgets.ThingIcon(rect3.ContractedBy(2f), burner.currentFuelDef, (ThingDef)null, (ThingStyleDef)null, 1f, (Color?)null, (int?)null);
			Rect rect4 = new Rect(rect3.width + 8f, 0f, rect2.width - (rect3.width + 8f), rect3.height / 2f);
			Widgets.Label(rect4, "BurningProgress".Translate());
			Rect rect5 = new Rect(rect4.x, rect4.height, rect4.width, rect4.height);
			float fillPercent = (float)burner.currentFuelBurnDuration / (burner.SKProps.FuelMultiplierCurrentDifficulty * 2500f * burner.BurnDuration * burner.SKProps.burnFuelMultiplier);
			Widgets.FillableBar(rect5, fillPercent, CommonTextures.FullTexFuel, CommonTextures.EmptyTex, doBorder: false);
			Rect rect6 = new Rect(0f, rect5.yMax + 8f, rect2.width, 20f);
			float fillPercent2 = burner.Fuel / burner.Props.fuelCapacity;
			Widgets.FillableBar(rect6, fillPercent2, CommonTextures.FullTexFuelCount, CommonTextures.EmptyTex, doBorder: false);
			Widgets.Label(rect6, string.Format("FuelAmount".Translate() + "{0}/{1}", Mathf.RoundToInt(burner.Fuel), burner.Props.fuelCapacity));
			Text.Anchor = TextAnchor.MiddleLeft;
			float ticks = burner.Fuel * burner.BurnDuration * burner.SKProps.FuelMultiplierCurrentDifficulty * 2500f * burner.SKProps.burnFuelMultiplier / (burner.RainEffect ? burner.rainPenalty : 1f);
			Rect rect7 = new Rect(0f, rect6.yMax + 4f, rect2.width, 20f);
			Widgets.Label(rect7, string.Format("DepletesAfter".Translate() + "\t{0}", TInfo(ticks)));
			Rect rect8 = new Rect(0f, rect7.yMax, rect2.width, rect7.height);
			Widgets.Label(rect8, string.Format("MaxTempertarure".Translate() + "\t{0} °C", burner.MaxBurningTempCelsius));
			if (burner.RainEffect)
			{
				Widgets.Label(new Rect(0f, rect8.yMax, rect2.width, rect8.height), string.Format("RainPenalty".Translate() + "\tx{0}", burner.rainPenalty));
			}
			GUI.EndGroup();
		}
		else
		{
			Text.Anchor = TextAnchor.MiddleCenter;
			Text.Font = GameFont.Medium;
			Widgets.Label(rect2, "NoFuel".Translate());
			Text.Font = GameFont.Small;
		}
		Rect position2 = new Rect(rect.width + 8f, 0f, position.width - (rect2.width + 24f), position.height);
		GUI.BeginGroup(position2);
		Text.Anchor = TextAnchor.MiddleCenter;
		Rect rect9 = new Rect(0f, 0f, position2.width, 30f);
		Widgets.Label(rect9, string.Concat("LimitMaxFuelTo".Translate(), burner.TargetFuelLevel.ToString()));
		Rect position3 = new Rect(0f, rect9.yMax, position2.width, 15f);
		burner.TargetFuelLevel = GUI.HorizontalSlider(position3, burner.TargetFuelLevel, 0f, burner.Props.fuelCapacity).RoundToAsInt(1);
		Rect rect10 = new Rect(0f, position3.yMax, position2.width, 30f);
		Widgets.Label(rect10, "RefuelAt".Translate() + (burner.AutoRefuelLevel / burner.SKProps.fuelCapacity).ToStringPercent());
		Rect position4 = new Rect(0f, rect10.yMax, position2.width, 15f);
		burner.AutoRefuelLevel = GUI.HorizontalSlider(position4, burner.AutoRefuelLevel, 0f, burner.Props.fuelCapacity);
		Rect rect11 = new Rect(0f, position4.yMax, position2.width, 30f);
		Widgets.Label(rect11, string.Concat("FuelSearchDistance".Translate(), burner.ingredientSearchRadius.ToString()));
		Rect position5 = new Rect(0f, rect11.yMax, position2.width, 15f);
		burner.ingredientSearchRadius = GUI.HorizontalSlider(position5, burner.ingredientSearchRadius, 0f, 100f).RoundToAsInt(1);
		float num = Mathf.Min(burner.MaxBurningTempCelsius, burner.SKProps.operatingTemp);
		bool isWorking = burner.IsWorking;
		Rect rect12 = new Rect(0f, position5.yMax, position2.width, 30f);
		float num2 = Mathf.Min(burner.internalTemp / num, 1f);
		Widgets.FillableBar(rect12, num2, (num2 == 1f && isWorking) ? CommonTextures.FullTexBurnerHight : CommonTextures.FullTexBurnerLow, CommonTextures.EmptyTex, doBorder: false);
		if (num2 == 1f && isWorking)
		{
			Widgets.DrawLineVertical(rect12.x + rect12.width * (1f - burner.SKProps.operatingTemp / burner.internalTemp), rect12.y, rect12.height);
		}
		Widgets.Label(rect12, burner.internalTemp.ToString("F1") + " °C");
		Rect rect13 = new Rect(0f, rect12.yMax, position2.width, 30f);
		Widgets.Label(rect13, string.Concat("OperatingTemperature".Translate(), num.ToString(), " °C"));
		Rect rect14 = new Rect(0f, rect13.yMax, position2.width * 0.55f, position2.height - rect13.yMax);
		Text.Anchor = TextAnchor.MiddleRight;
		Widgets.Label(rect14, "CurrentStatus".Translate());
		Rect rect15 = new Rect(rect14.xMax, rect14.y, position2.width - rect14.width, rect14.height);
		string label;
		if (isWorking)
		{
			label = "WStatus".Translate();
			GUI.color = Color.green;
		}
		else
		{
			label = "LTStatus".Translate();
			GUI.color = Color.red;
		}
		Text.Anchor = TextAnchor.MiddleLeft;
		Widgets.Label(rect15, label);
		GUI.color = Color.white;
		GUI.EndGroup();
		GUI.EndGroup();
		GenUI.ResetLabelAlign();
	}

	public string TInfo(float ticks)
	{
		int numTicks = Mathf.FloorToInt(ticks);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(numTicks.ToStringTicksToPeriod());
		return stringBuilder.ToString();
	}
}


