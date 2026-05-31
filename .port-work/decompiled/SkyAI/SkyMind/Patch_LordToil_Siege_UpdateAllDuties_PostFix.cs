using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(LordToil_Siege))]
[HarmonyPatch("UpdateAllDuties")]
public class Patch_LordToil_Siege_UpdateAllDuties_PostFix
{
	public static void Postfix(ref LordToil_Siege __instance)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		Lord lord = __instance.lord;
		Dictionary<Pawn, DutyDef> duties = __instance.rememberedDuties;
		if (lord == null || duties == null)
		{
			return;
		}
		IEnumerable<KeyValuePair<Pawn, int>> enumerable = from p in AdvancedAI_SiegeUtility.RaidConstuctionLevelSkills(lord)
			where p.Key.skills.GetSkill(SkillDefOf.Construction).Level >= 11 && !duties.ContainsKey(p.Key)
			select p;
		if (enumerable.EnumerableNullOrEmpty())
		{
			return;
		}
		foreach (KeyValuePair<Pawn, int> item in enumerable)
		{
			if (item.Key != null)
			{
				if (SkyAiCore.Settings.debugLog)
				{
					Log.Message($"LordToil_Siege. UpdateAllDuties. Set as Builder: {item.Key}");
				}
				__instance.rememberedDuties.Add(item.Key, DutyDefOf.Build);
				Traverse.Create((object)__instance).Method("SetAsBuilder", new Type[1] { typeof(Pawn) }, (object[])null).GetValue(new object[1] { item.Key });
			}
		}
	}
}

