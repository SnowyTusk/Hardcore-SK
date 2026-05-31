using System;
using System.Collections.Generic;
using System.Linq;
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
internal static class Patch_GenRecipe_MakeRecipeProducts
{
	private static void Postfix(ref IEnumerable<Thing> __result, RecipeDef recipeDef, Pawn worker, List<Thing> ingredients)
	{
		if (__result == null)
		{
			return;
		}
		List<Thing> list = __result.ToList();
		foreach (Thing item in list)
		{
			CompIngredients compIngredients = item.TryGetComp<CompIngredients>();
			if (compIngredients == null)
			{
				continue;
			}
			foreach (Thing ingredient in ingredients)
			{
				CompIngredients compIngredients2 = ingredient.TryGetComp<CompIngredients>();
				if (compIngredients2 == null || compIngredients2.ingredients.Count <= 0)
				{
					continue;
				}
				foreach (ThingDef ingredient2 in compIngredients2.ingredients)
				{
					if (!compIngredients.ingredients.Contains(ingredient2))
					{
						compIngredients.ingredients.Add(ingredient2);
					}
				}
				compIngredients.ingredients.Remove(ingredient.def);
			}
		}
		__result = list;
	}
}


