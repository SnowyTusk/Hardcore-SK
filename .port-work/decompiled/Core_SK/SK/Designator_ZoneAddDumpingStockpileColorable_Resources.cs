using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_ZoneAddDumpingStockpileColorable_Resources : Designator_ZoneAddColorableStockpile
{
	public override string Label => "DumpingStockpileLabel".Translate() + " (" + colorName + ")";

	public Designator_ZoneAddDumpingStockpileColorable_Resources()
	{
		preset = StorageSettingsPreset.DumpingStockpile;
		defaultLabel = preset.PresetName();
		defaultDesc = "DesignatorZoneCreateStorageDumpingDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate_Stockpile");
		hotKey = KeyBindingDefOf.Misc3;
		DesignationCategoryDef named = DefDatabase<DesignationCategoryDef>.GetNamed("Zone");
		if (named.specialDesignatorClasses.Find((Type x) => x == GetType()) == null)
		{
			int index = named.specialDesignatorClasses.FindIndex((Type x) => x == typeof(Designator_ZoneAddStockpile_Dumping));
			named.specialDesignatorClasses[index] = GetType();
			named.ResolveReferences();
			DesignationCategoryDef named2 = DefDatabase<DesignationCategoryDef>.GetNamed("DumpingZonesColor");
			DefDatabase<DesignationCategoryDef>.AllDefsListForReading.Remove(named2);
			DefDatabase<DesignationCategoryDef>.ResolveAllReferences();
		}
	}

	protected override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		LessonAutoActivator.TeachOpportunity(ConceptDefOf.StorageTab, OpportunityType.GoodToKnow);
	}

	public override void ProcessInput(Event ev)
	{
		base.ProcessInput(ev);
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		list.Add(new FloatMenuOption("DefaultLabel".Translate(), delegate
		{
			ProcessInput(ev);
			colorName = "DefaultLabel".Translate();
			Find.DesignatorManager.Select(this);
		}));
		FieldInfo[] fields = typeof(ColorLibrary).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo prop in fields)
		{
			Color c = (Color)prop.GetValue(null);
			list.Add(new FloatMenuOption(prop.Name, delegate
			{
				ProcessInput(ev);
				StockpileColor = new Color(c.r, c.g, c.b, 0.1f);
				colorName = prop.Name;
				Find.DesignatorManager.Select(this);
			}));
		}
		list.Add(new FloatMenuOption("CustomLabel".Translate(), delegate
		{
			Find.WindowStack.Add(new Dialog_StockpileColorCustom(this));
			colorName = "CustomLabel".Translate();
		}));
		FloatMenu floatMenu = new FloatMenu(list);
		floatMenu.vanishIfMouseDistant = true;
		Find.WindowStack.Add(floatMenu);
		Find.DesignatorManager.Select(this);
	}

	protected override Zone MakeNewZone()
	{
		Zone zone = new Zone_Stockpile(preset, Find.CurrentMap.zoneManager);
		if (!(colorName == "DefaultLabel".Translate()))
		{
			zone.color = StockpileColor;
		}
		return zone;
	}
}


