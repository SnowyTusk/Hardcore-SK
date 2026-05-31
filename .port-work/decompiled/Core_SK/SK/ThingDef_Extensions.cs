using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace SK;

public static class ThingDef_Extensions
{
	internal static FieldInfo _allRecipesCached;

	public static List<Def> nullDefs;

	public static void RecacheRecipes(this ThingDef thingDef, Map map, bool validateBills)
	{
		if (_allRecipesCached == null)
		{
			_allRecipesCached = typeof(ThingDef).GetField("allRecipesCached", BindingFlags.Instance | BindingFlags.NonPublic);
		}
		_allRecipesCached.SetValue(thingDef, null);
		if (!validateBills || Current.ProgramState != ProgramState.Playing)
		{
			return;
		}
		List<RecipeDef> allRecipes = thingDef.AllRecipes;
		foreach (Building item in map.listerBuildings.AllBuildingsColonistOfDef(thingDef))
		{
			if (!(item is IBillGiver billGiver))
			{
				continue;
			}
			for (int i = 0; i < billGiver.BillStack.Count; i++)
			{
				Bill bill = billGiver.BillStack[i];
				if (!allRecipes.Exists((RecipeDef r) => bill.recipe == r))
				{
					billGiver.BillStack.Delete(bill);
				}
			}
		}
	}

	public static bool IsIngestible(this ThingDef thingDef)
	{
		return thingDef.ingestible != null;
	}

	public static bool IsImplant(this ThingDef thingDef)
	{
		return DefDatabase<RecipeDef>.AllDefsListForReading.Exists((RecipeDef r) => r.addsHediff != null && r.IsIngredient(thingDef));
	}

	public static RecipeDef GetImplantRecipeDef(this ThingDef thingDef)
	{
		return DefDatabase<RecipeDef>.AllDefsListForReading.Find((RecipeDef r) => r.addsHediff != null && r.IsIngredient(thingDef));
	}

	public static HediffDef GetImplantHediffDef(this ThingDef thingDef)
	{
		return thingDef.GetImplantRecipeDef()?.addsHediff;
	}

	public static List<JoyGiverDef> GetJoyGiverDefsUsing(this ThingDef thingDef)
	{
		return DefDatabase<JoyGiverDef>.AllDefsListForReading.Where((JoyGiverDef def) => !def.thingDefs.NullOrEmpty() && def.thingDefs.Contains(thingDef)).ToList();
	}

	public static T GetCompProperty<T>(this ThingDef thingDef) where T : CompProperties
	{
		foreach (CompProperties comp in thingDef.comps)
		{
			if (comp.GetType() == typeof(T))
			{
				return comp as T;
			}
		}
		return null;
	}

	public static CompProperties GetCompProperty(this ThingDef thingDef, Type propertyClass)
	{
		foreach (CompProperties comp in thingDef.comps)
		{
			if (comp.GetType() == propertyClass)
			{
				return comp;
			}
		}
		return null;
	}

	public static CompProperties_ColoredLight CompProperties_ColoredLight(this ThingDef thingDef)
	{
		return thingDef.GetCompProperties<CompProperties_ColoredLight>();
	}

	public static CompProperties_LowIdleDraw CompProperties_LowIdleDraw(this ThingDef thingDef)
	{
		return thingDef.GetCompProperties<CompProperties_LowIdleDraw>();
	}

	public static CompProperties_Rottable CompProperties_Rottable(this ThingDef thingDef)
	{
		return thingDef.GetCompProperties<CompProperties_Rottable>();
	}
}


