using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using RimWorld;
using Verse;

namespace SkyMind;

public static class AdvancedAI_BreachingUtility
{
	public static List<PawnKindDef> GetSiegePawnKindsForFaction(Faction faction)
	{
		if (faction == null)
		{
			return null;
		}
		return (from kind in DefDatabase<PawnKindDef>.AllDefsListForReading
			where kind.defaultFactionDef == faction.def
			where kind != null && kind.weaponTags != null && (kind.weaponTags.ContainsString("Grenade") || kind.weaponTags.ContainsString("Norbhammar"))
			select kind).ToList();
	}

	public static bool ContainsString(this List<string> strTags, string tag)
	{
		if (strTags.NullOrEmpty())
		{
			return false;
		}
		foreach (string strTag in strTags)
		{
			if (strTag.Equals(tag, StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static List<string> GetWeaponTagsFromPawnKindList(List<PawnKindDef> list)
	{
		if (list.NullOrEmpty())
		{
			return null;
		}
		List<string> list2 = new List<string>();
		foreach (PawnKindDef item in list)
		{
			foreach (string weaponTag in item.weaponTags)
			{
				if (!list2.Contains(weaponTag))
				{
					list2.Add(weaponTag);
				}
			}
		}
		return list2;
	}

	public static bool TryDistributeAdditionalSiegeWeaponForRaidPawns(List<Pawn> pawns)
	{
		bool result = false;
		if (pawns.Count <= 0)
		{
			return result;
		}
		List<PawnKindDef> siegePawnKindsForFaction = GetSiegePawnKindsForFaction(pawns.FirstOrDefault().Faction);
		List<string> factionGrenadeTags = GetWeaponTagsFromPawnKindList(siegePawnKindsForFaction);
		foreach (Pawn item in pawns.Where((Pawn x) => !PawnHasImportantRole(x)))
		{
			CompInventory comp = ((ThingWithComps)item).GetComp<CompInventory>();
			if (comp == null || !AdvancedAI.InventorySiegeWeaponList(comp).NullOrEmpty() || factionGrenadeTags.EnumerableNullOrEmpty())
			{
				continue;
			}
			IEnumerable<ThingDef> enumerable = DefDatabase<ThingDef>.AllDefsListForReading.Where((ThingDef t) => (double)t.generateAllowChance > 0.4 && t.weaponTags != null && !t.weaponTags.NullOrEmpty() && t.weaponTags.Any((string tag) => factionGrenadeTags.Contains(tag)) && t.weaponTags.Contains("CE_AI_Grenade"));
			if (!enumerable.EnumerableNullOrEmpty())
			{
				ThingDef thingDef = enumerable.RandomElementByWeight((ThingDef x) => x.generateAllowChance);
				ThingDef stuff = (thingDef.MadeFromStuff ? thingDef.defaultStuff : null);
				Thing thing = ThingMaker.MakeThing(thingDef, stuff);
				int num = Rand.RangeInclusive(5, 10);
				comp.container.TryAdd(thing, num);
				result = true;
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"{item} {item.Position}: BreachingAI. Add equpment: {thing} with count: {num}");
				}
			}
		}
		return result;
		static bool PawnHasImportantRole(Pawn p)
		{
			if (!AdvancedAI.PawnIsDoctor(p) && !AdvancedAI.IsRaidLeaderOrSquadCommander(p))
			{
				return AdvancedAI.PawnIsSniper(p);
			}
			return true;
		}
	}
}

