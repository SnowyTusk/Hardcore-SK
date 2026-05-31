using HarmonyLib;
using RimWorld;
using SK;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

[HarmonyPatch(typeof(Pawn), "Tick")]
internal static class Patch_Pawn_Tick
{
	private static void Postfix(Pawn __instance)
	{
		if (__instance.IsHashIntervalTick(300))
		{
			if (SkyAiCore.Settings.debugDisableSkyAI)
			{
				return;
			}
			if (!__instance.Spawned)
			{
				return;
			}
			if (AdvancedAI.IsSuitablePawn(__instance) && !AdvancedAI.IsUniquePawn(__instance) && __instance.Faction != null && !AdvancedAI.HasFobbidenFaction(__instance) && !__instance.IsPrisoner && !__instance.IsSlave && !__instance.IsColonist && !AdvancedAI.InProcessOfTreatmentJob(__instance) && (int)__instance.RaceProps.intelligence >= 2 && __instance.Faction.def.techLevel != TechLevel.Animal)
			{
				Lord lord = __instance.GetLord();
				AdvancedAI_Classes.CheckPawnLord(__instance);
				RaidData raidData = AdvancedAI.PawnRaidData(__instance);
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(__instance))
				{
					string text = "";
					string text2 = "";
					string text3 = "";
					if (__instance.mindState.duty != null)
					{
						text = __instance.mindState.duty.ToString();
						text2 = __instance.mindState.duty.def.ToString();
						if (__instance.mindState.duty.focus != null)
						{
							text3 = __instance.mindState.duty.focus.ToString();
						}
					}
					if (lord != null)
					{
						Log.Message($"{__instance} {__instance.Position}: Duty-Lord log. LordPawns cur/max/percent: {lord.ownedPawns.Count}/{lord.numPawnsEverGained}/{(float)lord.ownedPawns.Count / (float)lord.numPawnsEverGained}  lordJob: {lord.LordJob} curLordToil: {lord.CurLordToil} ticksInToil: {lord.ticksInToil} duty: {text} dutyDef: {text2} dutyFocus: {text3} raidStage: {raidData.raidStage}");
					}
				}
				AdvancedAI_Classes.DutyAttackSubNodes(__instance, lord, raidData);
				if (SkyAiCore.Settings.debugSetDutyAttackColony)
				{
					AdvancedAI_Classes.DebugSetDutyAttackColony(__instance);
				}
				AdvancedAI_Classes.EvacuateSpecialPawn(__instance, raidData);
				if (SkyAiCore.Settings.enableLostThingsData)
				{
					AdvancedAI_Classes.ThingOwnerData(__instance);
				}
				if (__instance.Faction == null || __instance.HostileTo(Faction.OfPlayer))
				{
					if (__instance.IsHashIntervalTick(600) && !AdvancedAI.HasPrimaryWeaponOrSwitchToWeaponFromInventory(__instance))
					{
						AdvancedAI_Classes.EscapeWithoutWeapon(__instance);
					}
					if (!SK_Utility.isMechanical(__instance))
					{
						if (SkyAiCore.Settings.enemiesEscapeChanceExhausted && AdvancedAI.IsExhausted(__instance))
						{
							AdvancedAI_Classes.EscapeChanceExhausted(__instance);
						}
						if (SkyAiCore.Settings.enemiesEscapeDueToTemperatureInjuries && __instance.health != null && __instance.health.hediffSet.HasTemperatureInjury(TemperatureInjuryStage.Minor))
						{
							AdvancedAI_Classes.EscapeDueToTemperatureInjuries(__instance);
						}
					}
					if (AdvancedAI.IsHumanlikeOnly(__instance) && !AdvancedAI.HasFleeingDuty(__instance))
					{
						if (SkyAiCore.Settings.enableFireExtinguishingMode)
						{
							AdvancedAI_Classes.ExtinguishFire(__instance);
						}
						if (SkyAiCore.Settings.checkInventoryForBetterWeapon)
						{
							Thing enemyTarget = __instance.mindState.enemyTarget;
							AdvancedAI_Classes.ScanInventoryForBetterWeapon(__instance, SpecialStatic.EnemyCamperFound(__instance, enemyTarget));
						}
						if (SkyAiCore.Settings.enableSnipersKiteMechanic && AdvancedAI.PawnIsSniper(__instance))
						{
							AdvancedAI_Classes.UseSnipersKiteMechanic(__instance);
						}
					}
				}
				_ = SkyAiCore.Settings.enableEnemyWithRangedWeaponDistanceBreak;
				if (SkyAiCore.Settings.enemyWillReactToThreats)
				{
					AdvancedAI_Classes.ReactToThreats(__instance, lord, raidData);
				}
			}
		}
		if (__instance.IsHashIntervalTick(55) && SkyAiCore.Settings.enableAdvancedExplosionDetection)
		{
			AdvancedAI_Classes.AdvancedExplosionDetection(__instance);
		}
		if (__instance.IsHashIntervalTick(32) && SkyAiCore.Settings.enableAdvancedFriendlyFireUtility)
		{
			AdvancedAI_Classes.AdvancedFriendlyFireUtility(__instance);
		}
	}
}

