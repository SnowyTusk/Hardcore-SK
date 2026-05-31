using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(SiegeBlueprintPlacer))]
[HarmonyPatch("PlaceArtilleryBlueprints")]
public class Patch_SiegeBlueprintPlacer_PlaceArtilleryBlueprints
{
	public static bool Prefix(ref IEnumerable<Blueprint_Build> __result, Faction ___faction, IntVec3 ___center, float points, Map map)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return true;
		}
		List<Blueprint_Build> list = new List<Blueprint_Build>();
		int value = Mathf.RoundToInt(points / 60f);
		value = Mathf.Clamp(value, 1, 2);
		Pawn pawn = AdvancedAI_SiegeUtility.FirstPawnOfFaction(___center, ___faction, map);
		if (pawn == null)
		{
			__result = list;
			return false;
		}
		IOrderedEnumerable<KeyValuePair<Pawn, int>> source = from sk in AdvancedAI_SiegeUtility.RaidConstuctionLevelSkills(pawn.GetLord(), cheatLevel: true)
			orderby sk.Key.skills.GetSkill(SkillDefOf.Construction).Level descending
			select sk;
		for (int num = 0; num < value; num++)
		{
			int skillLevel = source.ElementAt(num).Key.skills.GetSkill(SkillDefOf.Construction).Level;
			IEnumerable<ThingDef> enumerable = from th in DefDatabase<ThingDef>.AllDefs
				where th.building != null && th.building.IsMortar
				where techLevel(th.techLevel) && th.constructionSkillPrerequisite <= skillLevel
				select th;
			if (enumerable.EnumerableNullOrEmpty())
			{
				break;
			}
			ThingDef thingDef = ((num == 0) ? enumerable.Where((ThingDef t) => AdvancedAI_SiegeUtility.ProjectileFlyOverhead(t)).RandomElementByWeight((ThingDef tch) => (int)tch.techLevel) : enumerable.RandomElementByWeight((ThingDef tch) => (int)tch.techLevel));
			ThingDef stuff = AdvancedAI_SiegeUtility.GetStuff(thingDef, ___faction);
			bool flag = AdvancedAI_SiegeUtility.ProjectileFlyOverhead(thingDef);
			IntVec3 intVec = AdvancedAI_SiegeUtility.FindArtySpot(thingDef, AdvancedAI_SiegeUtility.GetRot(___center, map), map, ___center, stuff, flag);
			if (!intVec.IsValid)
			{
				if (flag)
				{
					break;
				}
				thingDef = enumerable.Where((ThingDef turret) => AdvancedAI_SiegeUtility.ProjectileFlyOverhead(turret)).RandomElementByWeight((ThingDef tch) => (int)tch.techLevel);
				if (thingDef == null)
				{
					break;
				}
				stuff = AdvancedAI_SiegeUtility.GetStuff(thingDef, ___faction);
				intVec = AdvancedAI_SiegeUtility.FindArtySpot(thingDef, AdvancedAI_SiegeUtility.GetRot(___center, map), map, ___center, stuff, flyOverhead: false);
				if (!intVec.IsValid)
				{
					break;
				}
			}
			if (intVec.IsValid)
			{
				Blueprint_Build blueprint_Build = GenConstruct.PlaceBlueprintForBuild(thingDef, intVec, map, AdvancedAI_SiegeUtility.GetRot(intVec, map), ___faction, stuff);
				list.Add(blueprint_Build);
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"Siege prepare. Added thingDef to spawn: {blueprint_Build}");
				}
				points -= 60f;
			}
		}
		__result = list;
		return false;
		bool techLevel(TechLevel tl)
		{
			if ((int)tl >= 4 || tl != AdvancedAI_SiegeUtility.TurretTech(___faction))
			{
				if ((int)tl >= 4)
				{
					return (int)tl <= (int)AdvancedAI_SiegeUtility.TurretTech(___faction);
				}
				return false;
			}
			return true;
		}
	}
}

