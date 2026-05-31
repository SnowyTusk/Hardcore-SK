using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(GenRecipe), "MakeRecipeProducts", new Type[]
{
	typeof(RecipeDef),
	typeof(Pawn),
	typeof(List<Thing>),
	typeof(Thing),
	typeof(IBillGiver),
	typeof(Precept_ThingStyle),
	typeof(ThingStyleDef),
	typeof(int)
})]
internal class Patch2_GenRecipe_MakeRecipeProducts
{
	private static void Postfix(ref IEnumerable<Thing> __result, RecipeDef recipeDef, Pawn worker, List<Thing> ingredients, Precept_ThingStyle precept, ThingStyleDef style, int? overrideGraphicIndex)
	{
		if (__result == null)
		{
			return;
		}
		List<Thing> list = new List<Thing>();
		if (recipeDef.specialProducts == null)
		{
			return;
		}
		foreach (SpecialProductType specialProduct in recipeDef.specialProducts)
		{
			if (specialProduct != SpecialProductType.Smelted)
			{
				continue;
			}
			foreach (Thing ingredient in ingredients)
			{
				foreach (Thing item2 in ingredient.SmeltProducts(1f))
				{
					float num = (float)ingredient.HitPoints / (float)ingredient.MaxHitPoints;
					int stackCount = GenMath.RoundRandom((float)item2.stackCount * num);
					item2.stackCount = stackCount;
					object[] parameters = new object[6] { item2, recipeDef, worker, precept, style, overrideGraphicIndex };
					Thing item = (Thing)typeof(GenRecipe).GetMethod("PostProcessProduct", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, parameters);
					list.Add(item);
				}
			}
			__result = list;
		}
	}
}


