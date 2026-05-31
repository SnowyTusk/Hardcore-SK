using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SkyMind;

[HarmonyPatch(typeof(Thing))]
[HarmonyPatch("SpawnSetup")]
internal class Patch_Thing_SpawnSetup
{
	[HarmonyPostfix]
	public static void Postfix(Thing __instance)
	{
		if (SkyAiCore.Settings.debugDisableSkyAI || !(__instance is Pawn pawn))
		{
			return;
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			if (raidData.raidDoctors == null || (raidData.raidDoctors != null && !raidData.raidDoctors.Contains(pawn)))
			{
				CompDoctorRole compDoctorRole = pawn.TryGetComp<CompDoctorRole>();
				if (compDoctorRole != null)
				{
					pawn.AllComps.Remove(compDoctorRole);
				}
			}
			if (raidData.raidLeader == null || (raidData.raidLeader != null && raidData.raidLeader != pawn))
			{
				CompLeaderRole compLeaderRole = pawn.TryGetComp<CompLeaderRole>();
				if (compLeaderRole != null)
				{
					pawn.AllComps.Remove(compLeaderRole);
				}
			}
			if (raidData.squadCommanders == null || (raidData.squadCommanders != null && (!raidData.squadCommanders.Contains(pawn) || pawn == raidData.raidLeader)))
			{
				CompSquadCommanderRole compSquadCommanderRole = pawn.TryGetComp<CompSquadCommanderRole>();
				if (compSquadCommanderRole != null)
				{
					pawn.AllComps.Remove(compSquadCommanderRole);
				}
			}
			if (raidData.leaderGuards == null || (raidData.leaderGuards != null && !raidData.leaderGuards.Contains(pawn)))
			{
				CompGuardRole compGuardRole = pawn.TryGetComp<CompGuardRole>();
				if (compGuardRole != null)
				{
					pawn.AllComps.Remove(compGuardRole);
				}
			}
		}
		else
		{
			CompDoctorRole compDoctorRole2 = pawn.TryGetComp<CompDoctorRole>();
			if (compDoctorRole2 != null)
			{
				pawn.AllComps.Remove(compDoctorRole2);
			}
			CompLeaderRole compLeaderRole2 = pawn.TryGetComp<CompLeaderRole>();
			if (compLeaderRole2 != null)
			{
				pawn.AllComps.Remove(compLeaderRole2);
			}
			CompSquadCommanderRole compSquadCommanderRole2 = pawn.TryGetComp<CompSquadCommanderRole>();
			if (compSquadCommanderRole2 != null)
			{
				pawn.AllComps.Remove(compSquadCommanderRole2);
			}
			CompGuardRole compGuardRole2 = pawn.TryGetComp<CompGuardRole>();
			if (compGuardRole2 != null)
			{
				pawn.AllComps.Remove(compGuardRole2);
			}
		}
		if (!pawn.RaceProps.packAnimal || pawn.Dead || pawn.HomeFaction == null || pawn.HomeFaction.IsPlayer)
		{
			return;
		}
		ThingOwner<Thing> thingOwner = pawn.inventory?.innerContainer;
		float num = 0f;
		foreach (Thing item3 in thingOwner)
		{
			float statValue = item3.GetStatValue(StatDefOf.Mass);
			num += statValue;
		}
		float num2 = MassUtility.Capacity(pawn);
		if (!(MassUtility.EncumbrancePercent(pawn) >= 1f))
		{
			return;
		}
		IOrderedEnumerable<Thing> source = thingOwner.OrderByDescending((Thing t) => t.GetStatValue(StatDefOf.Mass) * (float)t.stackCount);
		List<Thing> list = new List<Thing>();
		float num3 = 0f;
		for (int num4 = 0; num4 < source.Count(); num4++)
		{
			Thing thing = source.ElementAt(num4);
			if (thing.def.Equals((object)ThingDefOf.Silver))
			{
				continue;
			}
			float statValue2 = thing.GetStatValue(StatDefOf.Mass);
			float num5 = (float)thing.stackCount * statValue2;
			if (num3 + num5 > num2)
			{
				int num6 = Mathf.FloorToInt((num2 - num3) / statValue2);
				if (num6 <= 1)
				{
					list.Add(thing);
					continue;
				}
				num3 += statValue2 * (float)num6;
				Thing item = thing;
				if (thing.stackCount - num6 > 1)
				{
					item = thing.SplitOff(thing.stackCount - num6);
				}
				list.Add(item);
			}
			else
			{
				num3 += num5;
			}
		}
		if (list.NullOrEmpty())
		{
			return;
		}
		for (int num7 = 0; num7 < list.Count(); num7++)
		{
			Thing item2 = list[num7];
			if (!pawn.Downed)
			{
				thingOwner.Remove(item2);
			}
		}
	}
}

