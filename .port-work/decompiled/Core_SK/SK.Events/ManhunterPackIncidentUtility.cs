using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public static class ManhunterPackIncidentUtility
{
	public const int MinAnimalCount = 2;

	public const int MaxAnimalCount = 100;

	public const float MinPoints = 70f;

	public static float ManhunterAnimalWeight(PawnKindDef animal, float points)
	{
		points = Mathf.Max(points, 70f);
		if (animal.combatPower * 2f > points)
		{
			return 0f;
		}
		int num = Mathf.Min(Mathf.RoundToInt(points / animal.combatPower), 100);
		return Mathf.Clamp01(Mathf.InverseLerp(100f, 10f, num));
	}

	public static bool TryFindManhunterAnimalKind(float points, int tile, out PawnKindDef animalKind)
	{
		IEnumerable<PawnKindDef> source = DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef k) => CanArriveManhunter(k) && (tile == -1 || Find.World.tileTemperatures.SeasonAndOutdoorTemperatureAcceptableFor(tile, k.race)));
		if (source.Any())
		{
			if (source.TryRandomElementByWeight((PawnKindDef a) => ManhunterAnimalWeight(a, points), out animalKind))
			{
				return true;
			}
			if (points > source.Min((PawnKindDef a) => a.combatPower) * 2f)
			{
				animalKind = source.MaxBy((PawnKindDef a) => a.combatPower);
				return true;
			}
		}
		animalKind = null;
		return false;
	}

	public static int GetAnimalsCount(PawnKindDef animalKind, float points)
	{
		return Mathf.Clamp(Mathf.RoundToInt(points / animalKind.combatPower), 2, 100);
	}

	public static List<Pawn> GenerateAnimals(PawnKindDef animalKind, int tile, float points, int animalCount = 0)
	{
		List<Pawn> list = new List<Pawn>();
		int num = ((animalCount > 0) ? animalCount : GetAnimalsCount(animalKind, points));
		for (int i = 0; i < num; i++)
		{
			Pawn item = PawnGenerator.GeneratePawn(new PawnGenerationRequest(animalKind, (Faction)null, PawnGenerationContext.NonPlayer, tile, false, false, false, true, false, 1f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false));
			list.Add(item);
		}
		return list;
	}

	private static bool CanArriveManhunter(PawnKindDef kind)
	{
		if (kind.RaceProps.Animal && kind.canArriveManhunter)
		{
			return kind.RaceProps.CanPassFences;
		}
		return false;
	}
}


