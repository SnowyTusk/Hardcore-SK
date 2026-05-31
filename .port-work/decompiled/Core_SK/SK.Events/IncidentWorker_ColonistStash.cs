using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_ColonistStash : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		int num = Rand.Range(0, 2);
		if (map.mapPawns.FreeColonists.Where((Pawn col) => (col.IsColonist && col.GetBirthParent() == null) || (!col.GetBirthParent().IsColonist && col.DevelopmentalStage == DevelopmentalStage.Adult) || col.DevelopmentalStage == DevelopmentalStage.Child).TryRandomElement(out var result))
		{
			if (num == 1 && result.DevelopmentalStage != DevelopmentalStage.Child)
			{
				_ = Find.ResearchManager;
				TechLevel tLevel = TechLevel.Neolithic;
				Dictionary<TechLevel, int> dict = new Dictionary<TechLevel, int>();
				Dictionary<TechLevel, int> dict2 = new Dictionary<TechLevel, int>();
				foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
				{
					dict.SetOrAdd(item.techLevel, dict.TryGetValue(item.techLevel, 0) + 1);
					if (item.ProgressPercent >= 1f && (int)item.techLevel > (int)tLevel)
					{
						dict2.SetOrAdd(item.techLevel, dict2.TryGetValue(item.techLevel, 0) + 1);
					}
					if ((int)item.techLevel > (int)tLevel && (float)(dict2.TryGetValue(item.techLevel, 0) / dict.TryGetValue(item.techLevel, 0)) > 0.25f)
					{
						tLevel = item.techLevel;
					}
				}
				TechLevel techLevel = ((result.kindDef.defaultFactionDef != null) ? result.kindDef.defaultFactionDef.techLevel : TechLevel.Undefined);
				if ((int)techLevel > (int)tLevel && (int)techLevel > 3)
				{
					tLevel++;
				}
				int min = 100;
				int max = 2500;
				switch (tLevel)
				{
				case TechLevel.Animal:
					min = 0;
					max = 300;
					break;
				case TechLevel.Neolithic:
					min = 100;
					max = 500;
					break;
				case TechLevel.Medieval:
					min = 100;
					max = 800;
					break;
				case TechLevel.Industrial:
					min = 100;
					max = 1500;
					break;
				case TechLevel.Spacer:
					min = 100;
					max = 2000;
					break;
				case TechLevel.Ultra:
					min = 100;
					max = 2500;
					break;
				case TechLevel.Archotech:
					min = 100;
					max = 3000;
					break;
				}
				ThingDef thingDef = DefDatabase<ThingDef>.AllDefsListForReading.Where((ThingDef d) => d.BaseMass < 12f && d.generateAllowChance != 0f && d.IsWeapon && !d.destroyOnDrop && d.techLevel == tLevel && Enumerable.Range(min, max).Contains(ThingMaker.MakeThing(d, (d.stuffCategories != null) ? GenStuff.RandomStuffFor(d) : null).MarketValue.RoundToAsInt(1))).RandomElement();
				Thing thing = ThingMaker.MakeThing(thingDef, (thingDef.stuffCategories != null) ? GenStuff.RandomStuffFor(thingDef) : null);
				thing.SetForbidden(value: true);
				GenPlace.TryPlaceThing(thing, result.Position, map, ThingPlaceMode.Direct, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
				if (result.gender == Gender.Male)
				{
					Find.LetterStack.ReceiveLetter("FoundTreasure".Translate(), string.Concat(result.Name?.ToString(), "HeStash".Translate(), thing.def.label), LetterDefOf.PositiveEvent, result);
				}
				else
				{
					Find.LetterStack.ReceiveLetter("FoundTreasure".Translate(), string.Concat(result.Name?.ToString(), "SheStash".Translate(), thing.def.label), LetterDefOf.PositiveEvent, result);
				}
			}
			else
			{
				Thing thing2 = ThingMaker.MakeThing(ThingDefOf.Silver);
				thing2.stackCount = Rand.Range(100, 400);
				GenPlace.TryPlaceThing(thing2, result.Position, map, ThingPlaceMode.Direct, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
				thing2.SetForbidden(value: true);
				if (result.gender == Gender.Male)
				{
					Find.LetterStack.ReceiveLetter("FoundTreasure".Translate(), string.Concat(result.Name?.ToString(), "HeMoney".Translate(), thing2.stackCount.ToString()) + "SilverStash".Translate(), LetterDefOf.PositiveEvent, result);
				}
				else
				{
					Find.LetterStack.ReceiveLetter("FoundTreasure".Translate(), string.Concat(result.Name?.ToString(), "SheMoney".Translate(), thing2.stackCount.ToString()) + "SilverStash".Translate(), LetterDefOf.PositiveEvent, result);
				}
			}
		}
		return true;
	}
}


