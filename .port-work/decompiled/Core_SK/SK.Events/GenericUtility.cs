using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK.Events;

internal static class GenericUtility
{
	public static Pawn GetAnyRelatedWorldPawn(Func<Pawn, bool> selector, int minImportance)
	{
		var source = from colonist in PawnsFinder.AllMaps_FreeColonistsSpawned
			where !colonist.Dead && colonist.story != null && !colonist.WorkTagIsDisabled(WorkTags.Violent)
			from otherPawn in colonist.relations.RelatedPawns
			where !otherPawn.Dead && !otherPawn.Spawned && otherPawn.Faction != colonist.Faction && selector(otherPawn) && otherPawn.IsWorldPawn()
			select new
			{
				otherPawn = otherPawn,
				colonist = colonist,
				relationDef = colonist.GetMostImportantRelation(otherPawn)
			};
		Dictionary<Pawn, float> dictionary = new Dictionary<Pawn, float>();
		foreach (var item in source.Where(r => r.relationDef.importance >= (float)minImportance))
		{
			if (!dictionary.ContainsKey(item.otherPawn))
			{
				dictionary.Add(item.otherPawn, item.relationDef.importance);
			}
			else
			{
				dictionary[item.otherPawn] += item.relationDef.importance;
			}
		}
		if (dictionary.Count > 0)
		{
			return dictionary.RandomElementByWeight((KeyValuePair<Pawn, float> pair) => pair.Value).Key;
		}
		if (minImportance <= 0)
		{
			return null;
		}
		return GetAnyRelatedWorldPawn(selector, minImportance - 50);
	}
}


