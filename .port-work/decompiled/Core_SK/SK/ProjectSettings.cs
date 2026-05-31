using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class ProjectSettings : ModSettings
{
	public static Vector2 scrollPosition = Vector2.zero;

	public int tab;

	public bool makeIncidentDesperate;

	public bool enableInsectoidJumps = true;

	public bool enableVEFIntegration = true;

	public bool disableStoryTellerExpanded = true;

	public bool disableBarghestEclipse;

	public bool shipOrStargateFrenzy = true;

	public bool sortFiltersByMarketValue;

	public float deathRattleChance = 1f;

	public float RaidWeightDelay = 300f;

	public float RaidDaysDelay = 4f;

	public float RaidDaysVariationMin = -1f;

	public float RaidDaysVariationMax = 4f;

	public float RaidPointsMultiplier = 0.8f;

	public float RaidDoubleChance = 0.15f;

	public float DefaultRaidLandingChance = 0.05f;

	public float MaxRaidLandingChance = 0.15f;

	public bool DestroyMechanoidAmmo = true;

	public float ChanceToInstantDestroyAmmo;

	public float ChanceToInstantDestroyEnemyItem;

	public float ChanceToDamageEnemyItem = 0.25f;

	public float MinAmountDeterioration = 0.1f;

	public float MaxAmountDeterioration = 0.5f;

	public int MaxRaidCount = 130;

	public int MaxCountToReduce = 50;

	public bool EnableRaidAssistant = true;

	public int EnableAfterDaysPassed = 120;

	public float AverageAssistDelay = 2500f;

	public float AssistantRaidPointsMultiplier = 0.6f;

	public bool EnableBombardament = true;

	public bool EnablePowerBeamStrike;

	public bool EnableFireGlow;

	public bool EnableRoofDamage;

	public bool PassionUpdate = true;

	public bool DebugPassionUpdate;

	public bool UseCustomSkillDecay = true;

	internal Dictionary<SkillDef, SkillDecayExtension> skillDecayExtensions = new Dictionary<SkillDef, SkillDecayExtension>();

	internal List<SkillDecayExtension> skillDecayExtensionsList;

	private SkillDef skillDef;

	private string thresholdStringBuffer;

	private SkillDef SkillDef
	{
		get
		{
			return skillDef ?? (skillDef = DefDatabase<SkillDef>.GetNamed("Shooting"));
		}
		set
		{
			skillDef = value;
		}
	}

	public void DoWindowContents(Rect canvas)
	{
		canvas.yMin += 10f;
		canvas.yMax -= 10f;
		_ = canvas.width;
		Texture2D previewImage = ModLister.GetModWithIdentifier(Controller.Instance.Content.PackageId, ignorePostfix: true).PreviewImage;
		float num = 0f;
		if (previewImage != null)
		{
			float width = canvas.width;
			float num2 = width / (float)previewImage.width;
			num = (float)previewImage.height * num2;
			float x = 0f;
			if ((float)previewImage.width < width)
			{
				x = (width - (float)previewImage.width) / 2f;
			}
			float y = 0f;
			GUI.DrawTexture(new Rect(x, y, width, num), previewImage, ScaleMode.StretchToFill, alphaBlend: true);
		}
		Rect rect = canvas;
		float num3 = 0.7f;
		rect.y += num * num3;
		rect.height -= num * num3;
		Widgets.DrawMenuSection(rect);
		List<TabRecord> tabs = new List<TabRecord>
		{
			new TabRecord("MainTabLabel".Translate(), delegate
			{
				tab = 0;
				Write();
			}, tab == 0),
			new TabRecord("RaidHelperTabLabel".Translate(), delegate
			{
				tab = 1;
				Write();
			}, tab == 1)
		};
		TabDrawer.DrawTabs(rect, tabs, 250f);
		if (tab == 0)
		{
			DoMainTab(canvas.ContractedBy(10f));
		}
		if (tab == 1)
		{
			DoRaidHelperTab(canvas.ContractedBy(10f));
		}
	}

	public void DoMainTab(Rect canvas)
	{
		canvas.yMin += 2f;
		canvas.yMax -= 2f;
		float columnWidth = canvas.width - 50f;
		Listing_Standard listing_Standard = new Listing_Standard
		{
			ColumnWidth = columnWidth
		};
		Rect outRect = new Rect(canvas.x, canvas.y + 150f, canvas.width, canvas.height - 150f);
		Rect rect = new Rect(0f, 150f, canvas.width - 16f, canvas.height * 2.2f + 50f);
		Widgets.BeginScrollView(outRect, ref scrollPosition, rect);
		listing_Standard.ColumnWidth = (canvas.width - 40f) / 2f;
		listing_Standard.Begin(rect);
		Text.Font = GameFont.Medium;
		listing_Standard.Label("MainSettingsLabel".Translate());
		Text.Font = GameFont.Small;
		listing_Standard.GapLine(10f);
		listing_Standard.CheckboxLabeled("enableInsectoidJumpsLabel".Translate(), ref enableInsectoidJumps, "enableInsectoidJumpsDesc".Translate());
		if (ModsConfig.IsActive("oskarpotocki.vanillafactionsexpanded.core"))
		{
			listing_Standard.CheckboxLabeled("enableVEFIntegrationLabel".Translate(), ref enableVEFIntegration, "enableVEFIntegrationDesc".Translate());
			listing_Standard.CheckboxLabeled("disableStoryTellerExpandedLabel".Translate(), ref disableStoryTellerExpanded, "disableStoryTellerExpandedDesc".Translate());
		}
		listing_Standard.Gap(5f);
		listing_Standard.Label("deathRattleChanceLabel".Translate(deathRattleChance.ToStringPercent()), -1f, "deathRattleChanceDesc".Translate());
		listing_Standard.Slider(ref deathRattleChance, 0f, 1f, null, 0.05f);
		listing_Standard.CheckboxLabeled("disableBarghestEclipseLabel".Translate(), ref disableBarghestEclipse, "disableBarghestEclipseDesc".Translate());
		listing_Standard.CheckboxLabeled("shipOrStargateFrenzyLabel".Translate(), ref shipOrStargateFrenzy, "shipOrStargateFrenzyDesc".Translate());
		listing_Standard.CheckboxLabeled("sortFiltersByMarketValueLabel".Translate(), ref sortFiltersByMarketValue, "sortFiltersByMarketValueDesc".Translate());
		listing_Standard.CheckboxLabeled("EnableFireGlowLabel".Translate(), ref EnableFireGlow, "EnableFireGlowDesc".Translate());
		listing_Standard.CheckboxLabeled("EnableRoofDamageLabel".Translate(), ref EnableRoofDamage, "EnableRoofDamageDesc".Translate());
		listing_Standard.CheckboxLabeled("PassionUpdateLabel".Translate(), ref PassionUpdate, "PassionUpdateDesc".Translate());
		if (PassionUpdate)
		{
			listing_Standard.Indent();
			listing_Standard.CheckboxLabeled("DebugPassionUpdateLabel".Translate(), ref DebugPassionUpdate, "DebugPassionUpdateDesc".Translate());
			listing_Standard.Outdent();
		}
		listing_Standard.CheckboxLabeled("UseCustomSkillDecayLabel".Translate(), ref UseCustomSkillDecay, "UseCustomSkillDecayDesc".Translate());
		if (UseCustomSkillDecay)
		{
			listing_Standard.Gap(5f);
			if (listing_Standard.ButtonText(SkillDef.LabelCap))
			{
				FloatMenuUtility.MakeMenu(skillDecayExtensions.Keys.ToList(), (SkillDef skill) => skill.LabelCap, (SkillDef skill) => delegate
				{
					SkillDef = skill;
				});
			}
			listing_Standard.Label((string)"SkillDailyThresholdLabel".Translate(), -1f, (TipSignal?)null);
			listing_Standard.IntEntry(ref skillDecayExtensions[SkillDef].xpThresholdPerDay, ref thresholdStringBuffer, 1);
			listing_Standard.GapLine();
			Rect rect2 = listing_Standard.GetRect(300f);
			SimpleCurve decayCurve = skillDecayExtensions[SkillDef].decayCurve;
			DoCurveEditor(rect2, decayCurve);
		}
		listing_Standard.NewColumn();
		Text.Font = GameFont.Medium;
		listing_Standard.Label("UsefulFunctionsLabel".Translate());
		Text.Font = GameFont.Small;
		listing_Standard.GapLine(10f);
		listing_Standard.Label("RestoreToDefaultLabel".Translate());
		if (listing_Standard.ButtonText("RestoreToDefaultDesc".Translate()))
		{
			DefaultSettings();
		}
		listing_Standard.Gap(5f);
		listing_Standard.End();
		Widgets.EndScrollView();
	}

	private void DoCurveEditor(Rect CurveRect, SimpleCurve curve)
	{
		SimpleCurveDrawer.DrawCurves(CurveRect, new List<SimpleCurveDrawInfo>
		{
			new SimpleCurveDrawInfo
			{
				curve = curve
			},
			new SimpleCurveDrawInfo
			{
				curve = SkillDecayPatch.defaultDecayCurve,
				color = Color.gray
			}
		});
		Vector2 screenPoint = Event.current.mousePosition - CurveRect.position;
		Vector2 vector = SimpleCurveDrawer.ScreenToCurveCoords(CurveRect, curve.View.rect, screenPoint);
		if (!Mouse.IsOver(CurveRect) || Event.current.type != EventType.MouseDown || Event.current.button != 0)
		{
			return;
		}
		Vector2 clampedCoords = vector;
		clampedCoords.x = Mathf.Clamp(Mathf.Round(clampedCoords.x), 0f, 20f);
		clampedCoords.y = Mathf.Clamp((float)Math.Round(clampedCoords.y, 2), -20f, 0f);
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (!curve.Any((CurvePoint point) => point.x == clampedCoords.x))
		{
			list.Add(new FloatMenuOption($"Add point at [{clampedCoords.x} - {clampedCoords.y}]", delegate
			{
				curve.Add(new CurvePoint(clampedCoords));
			}));
		}
		else
		{
			CurvePoint existingPoint = curve.First((CurvePoint point) => point.x == clampedCoords.x);
			list.Add(new FloatMenuOption($"Move point at [{existingPoint.x} - {existingPoint.y}] to [{clampedCoords.x} - {clampedCoords.y}]", delegate
			{
				curve.RemovePointNear(existingPoint);
				curve.Add(new CurvePoint(clampedCoords));
			}));
			if (Mathf.RoundToInt(existingPoint.x) != 0 && Mathf.RoundToInt(existingPoint.x) != 20)
			{
				list.Add(new FloatMenuOption($"Remove point at [{existingPoint.x} - {existingPoint.y}]", delegate
				{
					curve.RemovePointNear(existingPoint);
				}));
			}
		}
		Find.WindowStack.Add(new FloatMenu(list));
		Event.current.Use();
	}

	public void DoRaidHelperTab(Rect canvas)
	{
		canvas.yMin += 2f;
		canvas.yMax -= 2f;
		float columnWidth = canvas.width - 50f;
		Listing_Standard obj = new Listing_Standard
		{
			ColumnWidth = columnWidth
		};
		Rect outRect = new Rect(canvas.x, canvas.y + 150f, canvas.width, canvas.height - 150f);
		Rect rect = new Rect(0f, 150f, canvas.width - 16f, canvas.height * 2.2f + 50f);
		Widgets.BeginScrollView(outRect, ref scrollPosition, rect);
		obj.ColumnWidth = (canvas.width - 40f) / 2f;
		obj.Begin(rect);
		Text.Font = GameFont.Medium;
		obj.Label("RaidHelperSettingsLabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("EnableRaidAssistantLabel".Translate(), ref EnableRaidAssistant, "EnableRaidAssistantDesc".Translate());
		obj.Gap(5f);
		obj.Label((TaggedString)(string)string.Concat("EnableAfterDaysPassedLabel".Translate() + ": ", EnableAfterDaysPassed.ToString()), -1f, (string)"EnableAfterDaysPassedDesc".Translate());
		obj.Slider(ref EnableAfterDaysPassed, 0, 1000, null, 10);
		obj.Label((TaggedString)(string)string.Concat("AverageAssistDelayLabel".Translate() + ": ", AverageAssistDelay.ToString()), -1f, (string)"AverageAssistDelayDesc".Translate());
		obj.Slider(ref AverageAssistDelay, 1800f, 3000f, null, 100f);
		obj.Label((TaggedString)(string)(string)"AssistantRaidPointsMultiplierLabel".Translate(AssistantRaidPointsMultiplier.ToStringPercent()), -1f, (string)"AssistantRaidPointsMultiplierDesc".Translate());
		obj.Slider(ref AssistantRaidPointsMultiplier, 0.5f, 1f, null, 0.05f);
		obj.Gap(5f);
		obj.Label((TaggedString)(string)string.Concat("RaidWeightDelayLabel".Translate() + ": ", RaidWeightDelay.ToString()), -1f, (string)"RaidWeightDelayDesc".Translate());
		obj.Slider(ref RaidWeightDelay, 100f, 300f, null, 10f);
		obj.Label((TaggedString)(string)string.Concat("RaidDaysDelayLabel".Translate() + ": ", RaidDaysDelay.ToString()), -1f, (string)"RaidDaysDelayDesc".Translate());
		obj.Slider(ref RaidDaysDelay, -4f, 4f, null, 1f);
		obj.Label((TaggedString)(string)string.Concat("RaidDaysVariationMinLabel".Translate() + ": ", RaidDaysVariationMin.ToString()), -1f, (string)"RaidDaysVariationMinDesc".Translate());
		obj.Slider(ref RaidDaysVariationMin, -4f, 0f, null, 1f);
		obj.Label((TaggedString)(string)string.Concat("RaidDaysVariationMaxLabel".Translate() + ": ", RaidDaysVariationMax.ToString()), -1f, (string)"RaidDaysVariationMaxDesc".Translate());
		obj.Slider(ref RaidDaysVariationMax, 0f, 4f, null, 1f);
		obj.Gap(5f);
		obj.Label((TaggedString)(string)(string)"RaidPointsMultiplierLabel".Translate(RaidPointsMultiplier.ToStringPercent()), -1f, (string)"RaidPointsMultiplierDesc".Translate());
		obj.Slider(ref RaidPointsMultiplier, 0.5f, 2f, null, 0.1f);
		obj.Gap(5f);
		obj.Label((TaggedString)(string)(string)"RaidDoubleChanceLabel".Translate(RaidDoubleChance.ToStringPercent()), -1f, (string)"RaidDoubleChanceDesc".Translate());
		obj.Slider(ref RaidDoubleChance, 0f, 0.25f, null, 0.01f);
		obj.Gap(5f);
		obj.Label((TaggedString)(string)(string)"DefaultRaidLandingChanceLabel".Translate(DefaultRaidLandingChance.ToStringPercent()), -1f, (string)"DefaultRaidLandingChanceDesc".Translate());
		obj.Slider(ref DefaultRaidLandingChance, 0f, MaxRaidLandingChance, null, 0.01f);
		obj.Label((TaggedString)(string)(string)"MaxRaidLandingChanceLabel".Translate(MaxRaidLandingChance.ToStringPercent()), -1f, (string)"MaxRaidLandingChanceDesc".Translate());
		obj.Slider(ref MaxRaidLandingChance, DefaultRaidLandingChance, 0.5f, null, 0.01f);
		obj.NewColumn();
		Text.Font = GameFont.Medium;
		Text.Font = GameFont.Small;
		obj.CheckboxLabeled("EnableBombardamentLabel".Translate(), ref EnableBombardament, "EnableBombardamentDesc".Translate());
		obj.CheckboxLabeled("EnablePowerBeamStrikeLabel".Translate(), ref EnablePowerBeamStrike, "EnablePowerBeamStrikeDesc".Translate());
		obj.Gap(5f);
		obj.CheckboxLabeled("DestroyMechanoidAmmoLabel".Translate(), ref DestroyMechanoidAmmo, "DestroyMechanoidAmmoDesc".Translate());
		obj.Label((TaggedString)(string)(string)"ChanceToInstantDestroyAmmoLabel".Translate(ChanceToInstantDestroyAmmo.ToStringPercent()), -1f, (string)"ChanceToInstantDestroyAmmoDesc".Translate());
		obj.Slider(ref ChanceToInstantDestroyAmmo, 0f, 1f, null, 0.05f);
		obj.Label((TaggedString)(string)(string)"ChanceToInstantDestroyEnemyItemLabel".Translate(ChanceToInstantDestroyEnemyItem.ToStringPercent()), -1f, (string)"ChanceToInstantDestroyEnemyItemDesc".Translate());
		obj.Slider(ref ChanceToInstantDestroyEnemyItem, 0f, 1f, null, 0.05f);
		obj.Label((TaggedString)(string)(string)"ChanceToDamageEnemyItemLabel".Translate(ChanceToDamageEnemyItem.ToStringPercent()), -1f, (string)"ChanceToDamageEnemyItemDesc".Translate());
		obj.Slider(ref ChanceToDamageEnemyItem, 0f, 1f, null, 0.05f);
		obj.Label((TaggedString)(string)(string)"MinAmountDeteriorationLabel".Translate(MinAmountDeterioration.ToStringPercent()), -1f, (string)"MinAmountDeteriorationDesc".Translate());
		obj.Slider(ref MinAmountDeterioration, 0f, MaxAmountDeterioration, null, 0.05f);
		obj.Label((TaggedString)(string)(string)"MaxAmountDeteriorationLabel".Translate(MaxAmountDeterioration.ToStringPercent()), -1f, (string)"MaxAmountDeteriorationDesc".Translate());
		obj.Slider(ref MaxAmountDeterioration, MinAmountDeterioration, 1f, null, 0.05f);
		obj.Gap(10f);
		obj.Label((TaggedString)(string)string.Concat("MaxRaidCountLabel".Translate() + ": ", MaxRaidCount.ToString()), -1f, (string)"MaxRaidCountDesc".Translate());
		obj.Slider(ref MaxRaidCount, 10, 500, null, 10);
		obj.Label((TaggedString)(string)string.Concat("MaxCountToReduceLabel".Translate() + ": ", MaxCountToReduce.ToString()), -1f, (string)"MaxCountToReduceDesc".Translate());
		obj.Slider(ref MaxCountToReduce, 1, MaxRaidCount - 1, null, 1);
		obj.End();
		Widgets.EndScrollView();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref enableInsectoidJumps, "enableInsectoidJumps", defaultValue: true);
		Scribe_Values.Look(ref enableVEFIntegration, "enableVEFIntegration", defaultValue: true);
		Scribe_Values.Look(ref disableStoryTellerExpanded, "disableStoryTellerExpanded", defaultValue: true);
		Scribe_Values.Look(ref deathRattleChance, "deathRattleChance", 1f);
		Scribe_Values.Look(ref disableBarghestEclipse, "disableBarghestEclipse", defaultValue: false);
		Scribe_Values.Look(ref shipOrStargateFrenzy, "shipOrStargateFrenzy", defaultValue: true);
		Scribe_Values.Look(ref sortFiltersByMarketValue, "sortFiltersByMarketValue", defaultValue: false);
		Scribe_Values.Look(ref RaidWeightDelay, "RaidWeightDelay", 300f);
		Scribe_Values.Look(ref RaidDaysDelay, "RaidDaysDelay", 4f);
		Scribe_Values.Look(ref RaidDaysVariationMin, "RaidDaysVariationMin", -1f);
		Scribe_Values.Look(ref RaidDaysVariationMax, "RaidDaysVariationMax", 4f);
		Scribe_Values.Look(ref RaidPointsMultiplier, "RaidPointsMultiplier", 0.8f);
		Scribe_Values.Look(ref RaidDoubleChance, "RaidDoubleChance", 0.15f);
		Scribe_Values.Look(ref DefaultRaidLandingChance, "DefaultRaidLandingChance", 0.05f);
		Scribe_Values.Look(ref MaxRaidLandingChance, "MaxRaidLandingChance", 0.15f);
		Scribe_Values.Look(ref DestroyMechanoidAmmo, "DestroyMechanoidAmmo", defaultValue: true);
		Scribe_Values.Look(ref ChanceToInstantDestroyAmmo, "ChanceToInstantDestroyAmmo", 0f);
		Scribe_Values.Look(ref ChanceToInstantDestroyEnemyItem, "ChanceToInstantDestroyEnemyItem", 0f);
		Scribe_Values.Look(ref ChanceToDamageEnemyItem, "ChanceToDamageEnemyItem", 0.25f);
		Scribe_Values.Look(ref MinAmountDeterioration, "MinAmountDeterioration", 0.1f);
		Scribe_Values.Look(ref MaxAmountDeterioration, "MaxAmountDeterioration", 0.5f);
		Scribe_Values.Look(ref MaxRaidCount, "MaxRaidCount", 130);
		Scribe_Values.Look(ref MaxCountToReduce, "MaxCountToReduce", 50);
		Scribe_Values.Look(ref EnableRaidAssistant, "EnableRaidAssistant", defaultValue: true);
		Scribe_Values.Look(ref EnableAfterDaysPassed, "EnableAfterDaysPassed", 120);
		Scribe_Values.Look(ref AverageAssistDelay, "AverageAssistDelay", 2500f);
		Scribe_Values.Look(ref AssistantRaidPointsMultiplier, "AssistantRaidPointsMultiplier", 0.6f);
		Scribe_Values.Look(ref EnableBombardament, "EnableBombardament", defaultValue: true);
		Scribe_Values.Look(ref EnablePowerBeamStrike, "EnablePowerBeamStrike", defaultValue: false);
		Scribe_Values.Look(ref EnableFireGlow, "EnableFireGlow", defaultValue: false);
		Scribe_Values.Look(ref EnableRoofDamage, "EnableRoofDamage", defaultValue: false);
		Scribe_Values.Look(ref PassionUpdate, "PassionUpdate", defaultValue: true);
		Scribe_Values.Look(ref DebugPassionUpdate, "DebugPassionUpdate", defaultValue: false);
		Scribe_Values.Look(ref UseCustomSkillDecay, "UseCustomSkillDecay", defaultValue: true);
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			skillDecayExtensionsList = skillDecayExtensions.Values.ToList();
		}
		Scribe_Collections.Look(ref skillDecayExtensionsList, "SkillDecayExtensions", LookMode.Deep);
	}

	public void DefaultSettings()
	{
		enableInsectoidJumps = true;
		enableVEFIntegration = true;
		disableBarghestEclipse = false;
		shipOrStargateFrenzy = true;
		sortFiltersByMarketValue = false;
		deathRattleChance = 1f;
		RaidWeightDelay = 300f;
		RaidDaysDelay = 4f;
		RaidDaysVariationMin = -1f;
		RaidDaysVariationMax = 4f;
		RaidPointsMultiplier = 0.8f;
		RaidDoubleChance = 0.15f;
		DefaultRaidLandingChance = 0.05f;
		MaxRaidLandingChance = 0.15f;
		DestroyMechanoidAmmo = true;
		ChanceToInstantDestroyAmmo = 0f;
		ChanceToInstantDestroyEnemyItem = 0f;
		ChanceToDamageEnemyItem = 0.25f;
		MinAmountDeterioration = 0.1f;
		MaxAmountDeterioration = 0.5f;
		MaxRaidCount = 130;
		MaxCountToReduce = 50;
		EnableRaidAssistant = true;
		EnableAfterDaysPassed = 120;
		AverageAssistDelay = 2500f;
		AssistantRaidPointsMultiplier = 0.6f;
		EnableBombardament = true;
		EnablePowerBeamStrike = false;
		EnableFireGlow = false;
		EnableRoofDamage = false;
		PassionUpdate = true;
		DebugPassionUpdate = false;
		foreach (SkillDecayExtension skillDecayExtension in ConfigDefOf.Config.skillDecayExtensions)
		{
			skillDecayExtensions.SetOrAdd(DefDatabase<SkillDef>.GetNamed(skillDecayExtension.skillDef), skillDecayExtension);
		}
	}
}


