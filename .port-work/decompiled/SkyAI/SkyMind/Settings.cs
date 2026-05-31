using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SkyMind;

public class Settings : ModSettings
{
	public enum FriendlyFireType
	{
		Disabled,
		SiegeWeaponOnly,
		SiegeAndMachineGunsOnly,
		AllRangedWeapon
	}

	public bool DarknestNightEnabled;

	public static Vector2 scrollPosition = Vector2.zero;

	public string modVersion;

	public int tab;

	public bool keepLeaderInReserveIfPossible = true;

	public bool additionalCheckForFreeCells;

	public float leaderAuraRange = 20f;

	public bool enemyRaidLeadersCouldFlee;

	public const float cellPawnCountLimit = 4f;

	public bool enabledExternalTakeAndEquipJob;

	public bool enabledWaitSquad = true;

	public float raidFleeMultiplier;

	public float spiritLossMultiplierRaidLeaderLost = 0.11f;

	public float spiritLossMultiplierSquadCommanderLost = 0.04f;

	public bool canMineMineables;

	public bool canMineNonMineables;

	public bool enableMainBlowSiegeTactic;

	public bool scaleRaidWidthByEnemyRaidCount = true;

	public bool enableRaidLeaderGathersTroopsNearColony = true;

	public float gatherPositionRangeMultiplier = 1.15f;

	public int minPawnsSquadAmount = 15;

	public int maxSquadUnitsCount = 4;

	public int destroyersExclusionDelay = 6;

	public bool enableSupporterRole = true;

	public bool mechanoidUseSupporterRole;

	public bool enableDestroyerRole = true;

	public bool enableSniperRole = true;

	public bool enableDoctorRole = true;

	public bool enableLeaderRole = true;

	public bool enableFireExtinguishingMode = true;

	public bool enableRescueAlliesMode = true;

	public bool enableStealingMode = true;

	public bool enableRaidLeaderAura = true;

	public bool enableSquadCommandersAura = true;

	public bool enableSuppressionFireMode = true;

	public bool enableAdvancedSuppressionFireMode;

	public float advancedSuppresionSquadRatio = 0.25f;

	public float minDistanceToGoalPosition = 90f;

	public float minWeaponWeightForLightWeapon = 6f;

	public int minRangeForEffectiveRange = 22;

	public bool enableSaveExitSpot = true;

	public bool enableCommonExitSpot = true;

	public bool enemiesCouldFleeAfterLosingLeader = true;

	public bool enemiesEscapeChanceNoWeapon = true;

	public bool enemiesEscapeChanceWounded = true;

	public bool enemiesEscapeChanceExhausted;

	public bool enemiesEscapeDueToTemperatureInjuries = true;

	public float fleeChanceMultiplier = 0.8f;

	public bool enableRoleIcons = true;

	public bool enableTraderIcons = true;

	public bool enableAgroMentalStateIcons = true;

	public bool enableAnimalAgroMentalStateIcons;

	public bool enableCrazyTimeIcons;

	public bool enablePawnThingOwnerData = true;

	public bool enableLostThingsData = true;

	public bool enemyWillReactToThreats = true;

	public float areaToReactAllies = 80f;

	public float combatKeepRange = 80f;

	public float nonCombatActiveThreatRange = 55f;

	public bool enableEnchancedThreatReaction = true;

	public bool enableEnemyWithRangedWeaponDistanceBreak = true;

	public bool boostEnemyDashSpeed;

	public bool enableSnipersKiteMechanic = true;

	public bool enableAdvancedExplosionDetection = true;

	public bool enableDangerousCellsDetection;

	public bool colonyPawnsWillUseAdvancedExplosionDetection;

	public float explosionRadiusDetection = 4f;

	public bool considerFriendlyFireWhileSelectTarget = true;

	public bool enableAdvancedFriendlyFireUtility = true;

	public FriendlyFireType avoidFriendlyFireType = FriendlyFireType.SiegeAndMachineGunsOnly;

	public bool autoSwitchToAllRangedWeapons = true;

	public bool dumbIgnore = true;

	public float chanceDumbIgnore = 0.1f;

	public float extraFriendlyFireMinDistance = 2f;

	public bool checkInventoryForBetterWeapon = true;

	public bool useIncendiaryWeaponCheck = true;

	public bool checkInventoryForSiegeWeapon;

	public bool enableNonLOSdangerTargetsCheck = true;

	public bool enableAdvancedNonLOSdangerTargetCheck = true;

	public bool enemiesWillNotAttackNonAggressiveColonyAnimals = true;

	public bool enemiesWillBeCheckingCrossfire = true;

	public bool enemiesWillApplyFirstAid = true;

	public bool enemyDoctorWillApplyFirstAidToDownedAllies = true;

	public bool downedEnemyAfterHealInheritAlliesDuty = true;

	public bool allyDoctorCanHealPlayerPawns;

	public bool allyDoctorCanHealPlayerEnemyFactions;

	public bool layingOnGroundOnSelfTend = true;

	public bool enemyDoctorWillAddСonsciousnessBuff = true;

	public float downedAlliesScanRange = 50f;

	public int minRaidCountForLeader = 6;

	public int minRaidCountForDoctor = 7;

	public int pawnBecomeDoctorEvery = 9;

	public int medicineSpawnCount = 5;

	public bool debugLog;

	public bool debugTargets;

	public bool debugPath;

	public bool debugRaidData;

	public bool debugPathCoverCells;

	public bool debugDetailTargetLog;

	public bool debugPotencialTargets;

	public bool debugActiveThreat;

	public bool debugCoverCells;

	public bool debugConnectedCells;

	public bool debugStealCells;

	public bool debugFleeExplosion;

	public bool debugSetDutyAttackColony;

	public bool debugLeaveCells;

	public bool debugPawnThingsOwner;

	public bool debugTakeAndEquip;

	public bool debugDisableSkyAI;

	public bool debugSquadAttackData;

	public bool debugAttackGridBuildingTargets;

	public int flashCellDelay = 500;

	public void DoWindowContents(Rect canvas)
	{
		canvas.yMin += 10f;
		canvas.yMax -= 10f;
		_ = canvas.width;
		Texture2D iconTex = TexturesLoader.IconTex;
		float num = 0f;
		if (iconTex != null)
		{
			float width = canvas.width;
			float num2 = width / (float)iconTex.width;
			num = (float)iconTex.height * num2;
			float x = 0f;
			if ((float)iconTex.width < width)
			{
				x = (width - (float)iconTex.width) / 2f;
			}
			GUI.DrawTexture(new Rect(x, canvas.y, width, num), iconTex, ScaleMode.StretchToFill, alphaBlend: true);
		}
		Rect rect = canvas;
		rect.y += num;
		rect.height -= num;
		Widgets.DrawMenuSection(rect);
		List<TabRecord> tabs = new List<TabRecord>
		{
			new TabRecord("Main features", delegate
			{
				tab = 0;
				Write();
			}, tab == 0),
			new TabRecord("Debug Settings", delegate
			{
				tab = 1;
				Write();
			}, tab == 1)
		};
		TabDrawer.DrawTabs(rect, tabs, 250f);
		if (tab == 0)
		{
			DoMainTab(canvas.ContractedBy(10f));
		}
		if (tab == 1)
		{
			DoDebugTab(canvas.ContractedBy(10f));
		}
	}

	public void DoMainTab(Rect canvas)
	{
		canvas.yMin += 2f;
		canvas.yMax -= 2f;
		float columnWidth = canvas.width - 50f;
		Listing_Standard obj = new Listing_Standard
		{
			ColumnWidth = columnWidth
		};
		Rect outRect = new Rect(canvas.x, canvas.y + 150f, canvas.width, canvas.height - 150f);
		Rect rect = new Rect(0f, 150f, canvas.width - 16f, canvas.height * 2.2f + 50f);
		Widgets.BeginScrollView(outRect, ref scrollPosition, rect);
		obj.ColumnWidth = (canvas.width - 40f) / 2f;
		obj.Begin(rect);
		Text.Font = GameFont.Medium;
		obj.Label("SkyAI.SiegeAILabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("SkyAI.CanMineMineablesLabel".Translate(), ref canMineMineables, "SkyAI.CanMineMineablesDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CanMineWallsLabel".Translate(), ref canMineNonMineables, "SkyAI.CanMineWallsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.ScaleRaidWidthLabel".Translate(), ref scaleRaidWidthByEnemyRaidCount, "SkyAI.ScaleRaidWidthDesc".Translate());
		obj.CheckboxLabeled("SkyAI.GatherTroopsLabel".Translate(), ref enableRaidLeaderGathersTroopsNearColony, "SkyAI.GatherTroopsDesc".Translate());
		obj.Label((TaggedString)string.Concat("SkyAI.GatherRangeLabel".Translate() + ": ", gatherPositionRangeMultiplier.ToString(), "x"), -1f, (string)"SkyAI.GatherRangeDesc".Translate());
		obj.Slider(ref gatherPositionRangeMultiplier, 0.5f, 1.5f, null, 0.05f);
		obj.Label((TaggedString)string.Concat("SkyAI.MinSquadLabel".Translate() + ": ", minPawnsSquadAmount.ToString()), -1f, (string)"SkyAI.MinSquadDesc".Translate());
		obj.Slider(ref minPawnsSquadAmount, 10, 30, null, 1);
		obj.Label((TaggedString)string.Concat("SkyAI.MaxSquadLabel".Translate() + ": ", maxSquadUnitsCount.ToString()), -1f, (string)"SkyAI.MaxSquadDesc".Translate());
		obj.Slider(ref maxSquadUnitsCount, 1, 5, null, 1);
		obj.Label((TaggedString)string.Concat("SkyAI.DestroyersExDelayLabel".Translate() + ": ", destroyersExclusionDelay.ToString()), -1f, (string)"SkyAI.DestroyersExDelayDesc".Translate());
		obj.Slider(ref destroyersExclusionDelay, 1, 20, null, 1);
		Text.Font = GameFont.Medium;
		obj.Label("SkyAI.RolesAndModesLabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("SkyAI.SupporterRoleLabel".Translate(), ref enableSupporterRole, "SkyAI.SupporterRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.MechSupporterRoleLabel".Translate(), ref mechanoidUseSupporterRole, "SkyAI.MechSupporterRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.DestroyerRoleLabel".Translate(), ref enableDestroyerRole, "SkyAI.DestroyerRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.SniperRoleLabel".Translate(), ref enableSniperRole, "SkyAI.SniperRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.DoctorRoleLabel".Translate(), ref enableDoctorRole, "SkyAI.DoctorRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.LeaderRoleLabel".Translate(), ref enableLeaderRole, "SkyAI.LeaderRoleDesc".Translate());
		obj.CheckboxLabeled("SkyAI.ExtinguishFireLabel".Translate(), ref enableFireExtinguishingMode, "SkyAI.ExtinguishFireDesc".Translate());
		obj.CheckboxLabeled("SkyAI.ResqueAlliesLabel".Translate(), ref enableRescueAlliesMode, "SkyAI.ResqueAlliesDesc".Translate());
		obj.CheckboxLabeled("SkyAI.StealingLabel".Translate(), ref enableStealingMode, "SkyAI.StealingDesc".Translate());
		obj.CheckboxLabeled("SkyAI.LeaderCombatAuraLabel".Translate(), ref enableRaidLeaderAura, "SkyAI.LeaderCombatAuraDesc".Translate());
		obj.CheckboxLabeled("SkyAI.SquadLeaderCombatAuraLabel".Translate(), ref enableSquadCommandersAura, "SkyAI.SquadLeaderCombatAuraDesc".Translate());
		obj.CheckboxLabeled("SkyAI.SuppressionFireLabel".Translate(), ref enableSuppressionFireMode, "SkyAI.SuppressionFireDesc".Translate());
		obj.Label((TaggedString)string.Concat("SkyAI.SquadSuppressionRatioLabel".Translate() + ": ", Math.Round(advancedSuppresionSquadRatio * 100f, 1).ToString(), "%"), -1f, (string)"SkyAI.SquadSuppressionRatioDesc".Translate());
		obj.Slider(ref advancedSuppresionSquadRatio, 0f, 0.5f, null, 0.05f);
		obj.Label(string.Concat("SkyAI.MinDistanceGoalPositionLabel".Translate() + ": ", minDistanceToGoalPosition.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.MinDistanceGoalPositionDesc".Translate());
		obj.Slider(ref minDistanceToGoalPosition, 50f, 150f, null, 5f);
		obj.Label(string.Concat("SkyAI.MinWeaponWeightLabel".Translate() + ": ", minWeaponWeightForLightWeapon.ToString(), " ") + "SkyAI.Kg".Translate(), -1f, "SkyAI.MinWeaponWeightDesc".Translate());
		obj.Slider(ref minWeaponWeightForLightWeapon, 1f, 10f, null, 1f);
		obj.Label(string.Concat("SkyAI.MinEffectiveRangeLabel".Translate() + ": ", minRangeForEffectiveRange.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.MinEffectiveRangeDesc".Translate());
		obj.Slider(ref minRangeForEffectiveRange, 5, 40, null, 1);
		Text.Font = GameFont.Medium;
		obj.Label("SkyAI.LeavingAndRetreatingLabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("SkyAI.SaveExitSpotsLabel".Translate(), ref enableSaveExitSpot, "SkyAI.SaveExitSpotsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CommonExitSpotsLabel".Translate(), ref enableCommonExitSpot, "SkyAI.CommonExitSpotsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.EscapeChanceNoWeaponLabel".Translate(), ref enemiesEscapeChanceNoWeapon, "SkyAI.EscapeChanceNoWeaponDesc".Translate());
		obj.CheckboxLabeled("SkyAI.EscapeChanceExhaustedLabel".Translate(), ref enemiesEscapeChanceExhausted, "SkyAI.EscapeChanceExhaustedDesc".Translate());
		obj.CheckboxLabeled("SkyAI.EscapeChanceWoundedLabel".Translate(), ref enemiesEscapeChanceWounded, "SkyAI.EscapeChanceWoundedDesc".Translate());
		obj.CheckboxLabeled("SkyAI.EscapeChanceTempInjLabel".Translate(), ref enemiesEscapeDueToTemperatureInjuries, "SkyAI.EscapeChanceTempInjDesc".Translate());
		obj.Label((TaggedString)string.Concat("SkyAI.EscapeChanceMultiplierLabel".Translate() + ": ", Math.Round(fleeChanceMultiplier * 100f, 1).ToString(), "%"), -1f, (string)"SkyAI.EscapeChanceMultiplierDesc".Translate());
		obj.Slider(ref fleeChanceMultiplier, 0f, 1f, null, 0.05f);
		Text.Font = GameFont.Medium;
		obj.Label("SkyAI.IconsLabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("SkyAI.MainRoleIconLabel".Translate(), ref enableRoleIcons, "SkyAI.MainRoleIconDesc".Translate());
		obj.CheckboxLabeled("SkyAI.TraderIconLabel".Translate(), ref enableTraderIcons, "SkyAI.TraderIconDesc".Translate());
		obj.CheckboxLabeled("SkyAI.AggroIconLabel".Translate(), ref enableAgroMentalStateIcons, "SkyAI.AggroIconDesc".Translate());
		obj.CheckboxLabeled("SkyAI.AnimalAggroIconLabel".Translate(), ref enableAnimalAgroMentalStateIcons, "SkyAI.AnimalAggroIconDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CatCrazyIconLabel".Translate(), ref enableCrazyTimeIcons, "SkyAI.CatCrazyIconDesc".Translate());
		obj.NewColumn();
		Text.Font = GameFont.Medium;
		obj.Label("SkyAI.VariousLabel".Translate());
		Text.Font = GameFont.Small;
		obj.GapLine(10f);
		obj.CheckboxLabeled("SkyAI.RememberOwnedThingsLabel".Translate(), ref enablePawnThingOwnerData, "SkyAI.RememberOwnedThingsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CaravansPickUpCargoLabel".Translate(), ref enableLostThingsData, "SkyAI.CaravansPickUpCargoDesc".Translate());
		obj.CheckboxLabeled("SkyAI.ReactToThreatsLabel".Translate(), ref enemyWillReactToThreats, "SkyAI.ReactToThreatsDesc".Translate());
		obj.Label(string.Concat("SkyAI.ReactToThreatsAreaLabel".Translate() + ": ", areaToReactAllies.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.ReactToThreatsAreaDesc".Translate());
		obj.Slider(ref areaToReactAllies, 20f, 100f, null, 1f);
		obj.Label(string.Concat("SkyAI.CombatEnemyKeepRangeLabel".Translate() + ": ", combatKeepRange.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.CombatEnemyKeepRangeDesc".Translate());
		obj.Slider(ref combatKeepRange, 50f, 100f, null, 1f);
		obj.Label(string.Concat("SkyAI.ActiveThreatRangeLabel".Translate() + ": ", nonCombatActiveThreatRange.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.ActiveThreatRangeDesc".Translate());
		obj.Slider(ref nonCombatActiveThreatRange, 50f, 100f, null, 1f);
		obj.CheckboxLabeled("SkyAI.EnchancedReactionToThreatLabel".Translate(), ref enableEnchancedThreatReaction, "SkyAI.EnchancedReactionToThreatDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CanBreakDistanceLabel".Translate(), ref enableSnipersKiteMechanic, "SkyAI.CanBreakDistanceDesc".Translate());
		obj.CheckboxLabeled("SkyAI.BoostEnemyDashSpeedLabel".Translate(), ref boostEnemyDashSpeed, "SkyAI.BoostEnemyDashSpeedDesc".Translate());
		obj.CheckboxLabeled("SkyAI.KiteMechanicLabel".Translate(), ref enableSnipersKiteMechanic, "SkyAI.KiteMechanicDesc".Translate());
		obj.CheckboxLabeled("SkyAI.AdvancedExplosionDetectionLabel".Translate(), ref enableAdvancedExplosionDetection, "SkyAI.AdvancedExplosionDetectionDesc".Translate());
		obj.CheckboxLabeled("SkyAI.DangerousCellsDetectionLabel".Translate(), ref enableDangerousCellsDetection, "SkyAI.DangerousCellsDetectionDesc".Translate());
		obj.CheckboxLabeled("SkyAI.ColonyPawnsWillUseAdvancedExplosionDetectionLabel".Translate(), ref colonyPawnsWillUseAdvancedExplosionDetection, "SkyAI.ColonyPawnsWillUseAdvancedExplosionDetectionDesc".Translate());
		obj.Label(string.Concat("SkyAI.ExplosionRadiusDetectionLabel".Translate() + ": ", explosionRadiusDetection.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.ExplosionRadiusDetectionDesc".Translate());
		obj.Slider(ref explosionRadiusDetection, 1f, 10f, null, 5f);
		obj.CheckboxLabeled("SkyAI.ConsiderAlliesChoosingTargetLabel".Translate(), ref considerFriendlyFireWhileSelectTarget, "SkyAI.ConsiderAlliesChoosingTargetDesc".Translate());
		obj.CheckboxLabeled("SkyAI.StopFiringFriendlyFireLabel".Translate(), ref enableAdvancedFriendlyFireUtility, "SkyAI.StopFiringFriendlyFireDesc".Translate());
		if (obj.ButtonTextLabeled("SkyAI.ShootlineFriendlyFireLabel".Translate(), avoidFriendlyFireType.ToString()))
		{
			FloatMenu window = new FloatMenu(new List<FloatMenuOption>
			{
				new FloatMenuOption("SkyAI.ShootlineDisabledMode".Translate(), delegate
				{
					avoidFriendlyFireType = FriendlyFireType.Disabled;
				}),
				new FloatMenuOption("SkyAI.ShootlineSiegeWeaponMode".Translate(), delegate
				{
					avoidFriendlyFireType = FriendlyFireType.SiegeWeaponOnly;
				}),
				new FloatMenuOption("SkyAI.ShootlineSiegeMGWeaponMode".Translate(), delegate
				{
					avoidFriendlyFireType = FriendlyFireType.SiegeAndMachineGunsOnly;
				}),
				new FloatMenuOption("SkyAI.ShootlineAllRangedWeaponMode".Translate(), delegate
				{
					avoidFriendlyFireType = FriendlyFireType.AllRangedWeapon;
				})
			})
			{
				vanishIfMouseDistant = true
			};
			Find.WindowStack.Add(window);
		}
		obj.CheckboxLabeled("SkyAI.AutoSwitchRangedWeaponsLabel".Translate(), ref autoSwitchToAllRangedWeapons, "SkyAI.AutoSwitchRangedWeaponsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.CanMissFriendlyFireLabel".Translate(), ref dumbIgnore, "SkyAI.CanMissFriendlyFireDesc".Translate());
		obj.Label((TaggedString)string.Concat("SkyAI.ChanceMissFriendlyFireLabel".Translate() + ": ", Math.Round(chanceDumbIgnore * 100f, 1).ToString(), "%"), -1f, (string)"SkyAI.ChanceMissFriendlyFireDesc".Translate());
		obj.Slider(ref chanceDumbIgnore, 0f, 1f, null, 0.05f);
		obj.Label(string.Concat("SkyAI.ExtraFriendlyFireMinDistanceLabel".Translate() + ": ", extraFriendlyFireMinDistance.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.ExtraFriendlyFireMinDistanceDesc".Translate());
		obj.Slider(ref extraFriendlyFireMinDistance, 0f, 5f, null, 1f);
		obj.CheckboxLabeled("SkyAI.WillSwitchWeaponCombatLabel".Translate(), ref checkInventoryForBetterWeapon, "SkyAI.WillSwitchWeaponCombatDesc".Translate());
		obj.CheckboxLabeled("SkyAI.IncendiaryWeaponUseLabel".Translate(), ref useIncendiaryWeaponCheck, "SkyAI.IncendiaryWeaponUseDesc".Translate());
		obj.CheckboxLabeled("SkyAI.InventoryUseSiegeWeaponLabel".Translate(), ref checkInventoryForSiegeWeapon, "SkyAI.InventoryUseSiegeWeaponDesc".Translate());
		obj.CheckboxLabeled("SkyAI.NonLOSDangerTargetCheckLabel".Translate(), ref enableNonLOSdangerTargetsCheck, "SkyAI.NonLOSDangerTargetCheckDesc".Translate());
		obj.CheckboxLabeled("SkyAI.AdvancedNonLOSDangerTargetCheckLabel".Translate(), ref enableAdvancedNonLOSdangerTargetCheck, "SkyAI.AdvancedNonLOSDangerTargetCheckDesc".Translate());
		obj.CheckboxLabeled("SkyAI.NotAttackAnimalsLabel".Translate(), ref enemiesWillNotAttackNonAggressiveColonyAnimals, "SkyAI.NotAttackAnimalsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.UnderCrossfireLabel".Translate(), ref enemiesWillBeCheckingCrossfire, "SkyAI.UnderCrossfireDesc".Translate());
		obj.CheckboxLabeled("SkyAI.PerformTreatmentLabel".Translate(), ref enemiesWillApplyFirstAid, "SkyAI.PerformTreatmentDesc".Translate());
		obj.CheckboxLabeled("SkyAI.PerformTreatmentAlliesLabel".Translate(), ref enemyDoctorWillApplyFirstAidToDownedAllies, "SkyAI.PerformTreatmentAlliesDesc".Translate());
		obj.CheckboxLabeled("SkyAI.InheritAlliesDutyLabel".Translate(), ref downedEnemyAfterHealInheritAlliesDuty, "SkyAI.InheritAlliesDutyDesc".Translate());
		obj.CheckboxLabeled("SkyAI.PerformTreatmentColonyPawnsLabel".Translate(), ref allyDoctorCanHealPlayerPawns, "SkyAI.PerformTreatmentColonyPawnsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.PerformTreatmentEnemyPawnsLabel".Translate(), ref allyDoctorCanHealPlayerEnemyFactions, "SkyAI.PerformTreatmentEnemyPawnsDesc".Translate());
		obj.CheckboxLabeled("SkyAI.LayingOnGroundSelfTendLabel".Translate(), ref layingOnGroundOnSelfTend, "SkyAI.LayingOnGroundSelfTendDesc".Translate());
		obj.CheckboxLabeled("SkyAI.PerformConsciousnessBuffLabel".Translate(), ref enemyDoctorWillAddСonsciousnessBuff, "SkyAI.PerformConsciousnessBuffDesc".Translate());
		obj.Label(string.Concat("SkyAI.DownedAlliesScanRangeLabel".Translate() + ": ", downedAlliesScanRange.ToString(), " ") + "SkyAI.Cells".Translate(), -1f, "SkyAI.DownedAlliesScanRangeDesc".Translate());
		obj.Slider(ref downedAlliesScanRange, 20f, 60f, null, 5f);
		obj.Label((TaggedString)string.Concat("SkyAI.MinRaidSizeForLeaderLabel".Translate() + ": ", minRaidCountForLeader.ToString()), -1f, (string)"SkyAI.MinRaidSizeForLeaderDesc".Translate());
		obj.Slider(ref minRaidCountForLeader, 3, 10, null, 1);
		obj.Label((TaggedString)string.Concat("SkyAI.MinRaidSizeForDoctorLabel".Translate() + ": ", minRaidCountForDoctor.ToString()), -1f, (string)"SkyAI.MinRaidSizeForDoctorDesc".Translate());
		obj.Slider(ref minRaidCountForDoctor, 5, 15, null, 1);
		obj.Label((TaggedString)string.Concat("SkyAI.DoctorFrequencySpawnLabel".Translate() + ": ", pawnBecomeDoctorEvery.ToString()), -1f, (string)"SkyAI.DoctorFrequencySpawnDesc".Translate());
		obj.Slider(ref pawnBecomeDoctorEvery, 5, 15, null, 1);
		obj.Label((TaggedString)string.Concat("SkyAI.MedicineCountSpawnLabel".Translate() + ": ", medicineSpawnCount.ToString()), -1f, (string)"SkyAI.MedicineCountSpawnDesc".Translate());
		obj.Slider(ref medicineSpawnCount, 1, 10, null, 1);
		obj.End();
		Widgets.EndScrollView();
	}

	public void DoDebugTab(Rect canvas)
	{
		canvas.yMin += 2f;
		canvas.yMax -= 2f;
		float columnWidth = canvas.width - 50f;
		Listing_Standard listing_Standard = new Listing_Standard
		{
			ColumnWidth = columnWidth
		};
		Rect outRect = new Rect(canvas.x, canvas.y + 150f, canvas.width, canvas.height - 150f);
		Rect rect = new Rect(0f, 150f, canvas.width - 16f, canvas.height * 2.2f + 50f);
		Widgets.BeginScrollView(outRect, ref scrollPosition, rect);
		listing_Standard.ColumnWidth = (canvas.width - 40f) / 2f;
		listing_Standard.Begin(rect);
		Text.Font = GameFont.Medium;
		listing_Standard.Label("SkyAI.DebugSettingsLabel".Translate());
		Text.Font = GameFont.Small;
		listing_Standard.GapLine(10f);
		listing_Standard.CheckboxLabeled("Debug logs", ref debugLog, "");
		listing_Standard.CheckboxLabeled("Debug path", ref debugPath, "");
		listing_Standard.CheckboxLabeled("Debug path cover cells", ref debugPathCoverCells, "");
		listing_Standard.CheckboxLabeled("Debug targets", ref debugTargets, "");
		listing_Standard.CheckboxLabeled("Debug active threat", ref debugActiveThreat, "");
		listing_Standard.CheckboxLabeled("Debug raidData", ref debugRaidData, "");
		listing_Standard.CheckboxLabeled("Debug cover cells", ref debugCoverCells, "");
		listing_Standard.CheckboxLabeled("Debug detail targetLog", ref debugDetailTargetLog, "");
		listing_Standard.CheckboxLabeled("Debug potencial building targets (SiegeAI)", ref debugPotencialTargets, "");
		listing_Standard.CheckboxLabeled("Debug building connectedCells (SiegeAI)", ref debugConnectedCells, "");
		listing_Standard.CheckboxLabeled("Debug possible steal cells", ref debugStealCells, "");
		listing_Standard.CheckboxLabeled("Debug fleeExplosion dangerous cells", ref debugFleeExplosion, "");
		listing_Standard.CheckboxLabeled("Debug leave cells", ref debugLeaveCells, "");
		listing_Standard.CheckboxLabeled("Debug thingOwner", ref debugPawnThingsOwner, "");
		listing_Standard.CheckboxLabeled("Debug takeAndEquip", ref debugTakeAndEquip, "");
		listing_Standard.CheckboxLabeled("Debug disable SkyAI", ref debugDisableSkyAI, "");
		listing_Standard.CheckboxLabeled("Debug set pawn duty to assault colony", ref debugSetDutyAttackColony, "It must be disabled in a regular game, because can break siege strategy mechanics, some events, quests etc.");
		listing_Standard.Label((TaggedString)("Flash cell delay: " + flashCellDelay + " ticks"), -1f, (string)null);
		listing_Standard.Slider(ref flashCellDelay, 200, 2000, null, 100);
		listing_Standard.NewColumn();
		Text.Font = GameFont.Medium;
		listing_Standard.Label("SkyAI.UsefulFunctionsLabel".Translate());
		Text.Font = GameFont.Small;
		listing_Standard.GapLine(10f);
		listing_Standard.Label("SkyAI.RestoreToDefaultLabel".Translate());
		if (listing_Standard.ButtonText("SkyAI.RestoreToDefaultDesc".Translate()))
		{
			canMineMineables = false;
			canMineNonMineables = false;
			additionalCheckForFreeCells = false;
			destroyersExclusionDelay = 6;
			scaleRaidWidthByEnemyRaidCount = true;
			enableRaidLeaderGathersTroopsNearColony = true;
			enableMainBlowSiegeTactic = false;
			gatherPositionRangeMultiplier = 1.15f;
			minPawnsSquadAmount = 15;
			maxSquadUnitsCount = 4;
			enableSupporterRole = true;
			mechanoidUseSupporterRole = false;
			enableDestroyerRole = true;
			enableSniperRole = true;
			enableDoctorRole = true;
			enableLeaderRole = true;
			enableFireExtinguishingMode = true;
			enableRescueAlliesMode = true;
			enableStealingMode = true;
			enableSaveExitSpot = true;
			enableCommonExitSpot = true;
			enableSuppressionFireMode = true;
			enableAdvancedSuppressionFireMode = false;
			advancedSuppresionSquadRatio = 0.25f;
			enableRaidLeaderAura = true;
			enableSquadCommandersAura = true;
			enableRoleIcons = true;
			enableTraderIcons = true;
			enableAgroMentalStateIcons = true;
			enableAnimalAgroMentalStateIcons = false;
			enableCrazyTimeIcons = false;
			checkInventoryForSiegeWeapon = false;
			enableNonLOSdangerTargetsCheck = true;
			enableAdvancedNonLOSdangerTargetCheck = true;
			enemiesWillNotAttackNonAggressiveColonyAnimals = true;
			enemiesWillBeCheckingCrossfire = true;
			enemiesWillApplyFirstAid = true;
			enemyDoctorWillAddСonsciousnessBuff = true;
			enemyDoctorWillApplyFirstAidToDownedAllies = true;
			downedAlliesScanRange = 50f;
			downedEnemyAfterHealInheritAlliesDuty = true;
			allyDoctorCanHealPlayerPawns = false;
			allyDoctorCanHealPlayerEnemyFactions = false;
			layingOnGroundOnSelfTend = true;
			enablePawnThingOwnerData = true;
			enableLostThingsData = true;
			enemiesCouldFleeAfterLosingLeader = true;
			enemiesEscapeChanceNoWeapon = true;
			enemiesEscapeChanceExhausted = false;
			enemiesEscapeChanceWounded = true;
			enemiesEscapeDueToTemperatureInjuries = true;
			fleeChanceMultiplier = 0.8f;
			medicineSpawnCount = 3;
			minRaidCountForLeader = 6;
			minRaidCountForDoctor = 7;
			pawnBecomeDoctorEvery = 9;
			useIncendiaryWeaponCheck = true;
			enabledExternalTakeAndEquipJob = true;
			extraFriendlyFireMinDistance = 2f;
			minDistanceToGoalPosition = 90f;
			minWeaponWeightForLightWeapon = 6f;
			minRangeForEffectiveRange = 22;
			boostEnemyDashSpeed = false;
			enemyWillReactToThreats = true;
			areaToReactAllies = 80f;
			combatKeepRange = 80f;
			nonCombatActiveThreatRange = 55f;
			enableEnchancedThreatReaction = true;
			enableEnemyWithRangedWeaponDistanceBreak = true;
			enableSnipersKiteMechanic = true;
			enableAdvancedExplosionDetection = true;
			enableDangerousCellsDetection = false;
			colonyPawnsWillUseAdvancedExplosionDetection = false;
			explosionRadiusDetection = 4f;
			enableAdvancedFriendlyFireUtility = true;
			considerFriendlyFireWhileSelectTarget = true;
			avoidFriendlyFireType = FriendlyFireType.SiegeAndMachineGunsOnly;
			autoSwitchToAllRangedWeapons = true;
			dumbIgnore = true;
			chanceDumbIgnore = 0.1f;
			checkInventoryForBetterWeapon = true;
			debugLog = false;
			debugTargets = false;
			debugPath = false;
			debugPathCoverCells = false;
			debugDetailTargetLog = false;
			debugPotencialTargets = false;
			debugActiveThreat = false;
			debugCoverCells = false;
			debugConnectedCells = false;
			debugStealCells = false;
			debugFleeExplosion = false;
			debugSetDutyAttackColony = false;
			debugLeaveCells = false;
			debugPawnThingsOwner = false;
			debugTakeAndEquip = false;
			debugRaidData = false;
			debugDisableSkyAI = false;
			flashCellDelay = 500;
		}
		listing_Standard.Gap(5f);
		listing_Standard.Label("SkyAI.ClearDataLabel".Translate());
		if (listing_Standard.ButtonText("SkyAI.ClearDataDesc".Translate()))
		{
			foreach (Map map in Find.Maps)
			{
				if (map == null)
				{
					continue;
				}
				MapComponent_SkyAI component = map.GetComponent<MapComponent_SkyAI>();
				if (component == null)
				{
					continue;
				}
				component.ClearData();
				IEnumerable<Pawn> enumerable = map.mapPawns.AllPawns.Where((Pawn p) => (int)p.RaceProps.intelligence >= 2 && !p.RaceProps.Animal && !map.fogGrid.IsFogged(p.Position) && p.Faction != null && !p.IsPrisoner && !p.IsSlave && p.Faction != Faction.OfPlayer);
				if (!enumerable.EnumerableNullOrEmpty())
				{
					for (int num = enumerable.Count() - 1; num >= 0; num--)
					{
						enumerable.ElementAt(num).Destroy();
					}
				}
			}
		}
		listing_Standard.End();
		Widgets.EndScrollView();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref modVersion, "modVersion", "", forceSave: true);
		Scribe_Values.Look(ref debugLog, "debugLog", defaultValue: false);
		Scribe_Values.Look(ref debugTargets, "debugTargets", defaultValue: false);
		Scribe_Values.Look(ref debugPath, "debugPath", defaultValue: false);
		Scribe_Values.Look(ref debugPathCoverCells, "debugPathCoverCells", defaultValue: false);
		Scribe_Values.Look(ref debugRaidData, "debugRaidData", defaultValue: false);
		Scribe_Values.Look(ref debugDisableSkyAI, "debugDisableSkyAI", defaultValue: false);
		Scribe_Values.Look(ref debugDetailTargetLog, "debugDetailTargetLog", defaultValue: false);
		Scribe_Values.Look(ref debugPotencialTargets, "debugPotencialTargets", defaultValue: false);
		Scribe_Values.Look(ref debugActiveThreat, "debugActiveThreat", defaultValue: false);
		Scribe_Values.Look(ref debugCoverCells, "debugBehindCoverCells", defaultValue: false);
		Scribe_Values.Look(ref debugConnectedCells, "debugConnectedCells", defaultValue: false);
		Scribe_Values.Look(ref debugStealCells, "debugStealCells", defaultValue: false);
		Scribe_Values.Look(ref debugFleeExplosion, "debugFleeExplosion", defaultValue: false);
		Scribe_Values.Look(ref debugLeaveCells, "debugLeaveCells", defaultValue: false);
		Scribe_Values.Look(ref debugPawnThingsOwner, "debugPawnThingsOwner", defaultValue: false);
		Scribe_Values.Look(ref debugTakeAndEquip, "debugTakeAndEquip", defaultValue: false);
		Scribe_Values.Look(ref debugSetDutyAttackColony, "debugSetDutyAttackColony", defaultValue: false);
		Scribe_Values.Look(ref flashCellDelay, "flashCellDelay", 500);
		Scribe_Values.Look(ref canMineMineables, "canMineMineables", defaultValue: false);
		Scribe_Values.Look(ref canMineNonMineables, "canMineNonMineables", defaultValue: false);
		Scribe_Values.Look(ref destroyersExclusionDelay, "destroyersExclusionDelay", 6);
		Scribe_Values.Look(ref scaleRaidWidthByEnemyRaidCount, "scaleRaidWidthByEnemyRaidCount", defaultValue: true);
		Scribe_Values.Look(ref enableRaidLeaderGathersTroopsNearColony, "enableRaidLeaderGathersTroopsNearColony", defaultValue: true);
		Scribe_Values.Look(ref gatherPositionRangeMultiplier, "gatherPositionRangeMultiplier", 1.15f);
		Scribe_Values.Look(ref minPawnsSquadAmount, "minPawnsSquadAmount", 15);
		Scribe_Values.Look(ref maxSquadUnitsCount, "maxSquadUnitsCount", 4);
		Scribe_Values.Look(ref enableSupporterRole, "enableSupporterRole", defaultValue: true);
		Scribe_Values.Look(ref mechanoidUseSupporterRole, "mechanoidUseSupporterRole", defaultValue: false);
		Scribe_Values.Look(ref enableDestroyerRole, "enableDestroyerRole", defaultValue: true);
		Scribe_Values.Look(ref enableSniperRole, "enableSniperRole", defaultValue: true);
		Scribe_Values.Look(ref enableDoctorRole, "enableDoctorRole", defaultValue: true);
		Scribe_Values.Look(ref enableLeaderRole, "enableLeaderRole", defaultValue: true);
		Scribe_Values.Look(ref enableFireExtinguishingMode, "enableFireExtinguishingMode", defaultValue: true);
		Scribe_Values.Look(ref enableRescueAlliesMode, "enableRescueAlliesMode", defaultValue: true);
		Scribe_Values.Look(ref enableStealingMode, "enableStealingMode", defaultValue: true);
		Scribe_Values.Look(ref enableSaveExitSpot, "enableSaveExitSpot", defaultValue: true);
		Scribe_Values.Look(ref enableCommonExitSpot, "enableCommonExitSpot", defaultValue: true);
		Scribe_Values.Look(ref enableRaidLeaderAura, "enableRaidLeaderAura", defaultValue: true);
		Scribe_Values.Look(ref enableSquadCommandersAura, "enableSquadCommandersAura", defaultValue: true);
		Scribe_Values.Look(ref enableSuppressionFireMode, "enableSuppressionFireMode", defaultValue: true);
		Scribe_Values.Look(ref advancedSuppresionSquadRatio, "advancedSuppresionSquadRatio", 0.25f);
		Scribe_Values.Look(ref enableRoleIcons, "enableRoleIcons", defaultValue: true);
		Scribe_Values.Look(ref enableTraderIcons, "enableTraderIcons", defaultValue: true);
		Scribe_Values.Look(ref enableAgroMentalStateIcons, "enableAgroMentalStateIcons", defaultValue: true);
		Scribe_Values.Look(ref enableAnimalAgroMentalStateIcons, "enableAnimalAgroMentalStateIcons", defaultValue: false);
		Scribe_Values.Look(ref enableCrazyTimeIcons, "enableCrazyTimeIcons", defaultValue: false);
		Scribe_Values.Look(ref boostEnemyDashSpeed, "boostEnemyDashSpeed", defaultValue: false);
		Scribe_Values.Look(ref enablePawnThingOwnerData, "enablePawnThingOwnerData", defaultValue: true);
		Scribe_Values.Look(ref enableLostThingsData, "enableLostThingsData", defaultValue: true);
		Scribe_Values.Look(ref enemyWillReactToThreats, "enemyWillReactToThreats", defaultValue: true);
		Scribe_Values.Look(ref areaToReactAllies, "areaToReactAllies", 80f);
		Scribe_Values.Look(ref combatKeepRange, "combatKeepRange", 80f);
		Scribe_Values.Look(ref nonCombatActiveThreatRange, "nonCombatActiveThreatRange", 55f);
		Scribe_Values.Look(ref enableEnchancedThreatReaction, "enableEnchancedThreatReaction", defaultValue: true);
		Scribe_Values.Look(ref enableEnemyWithRangedWeaponDistanceBreak, "enableEnemyWithRangedWeaponDistanceBreak", defaultValue: true);
		Scribe_Values.Look(ref enableSnipersKiteMechanic, "enableSnipersKiteMechanic", defaultValue: true);
		Scribe_Values.Look(ref enableAdvancedExplosionDetection, "enableAdvancedExplosionDetection", defaultValue: true);
		Scribe_Values.Look(ref enableDangerousCellsDetection, "enableDangerousCellsDetection", defaultValue: false);
		Scribe_Values.Look(ref colonyPawnsWillUseAdvancedExplosionDetection, "colonyPawnsWillUseAdvancedExplosionDetection", defaultValue: false);
		Scribe_Values.Look(ref explosionRadiusDetection, "explosionRadiusDetection", 5f);
		Scribe_Values.Look(ref considerFriendlyFireWhileSelectTarget, "considerFriendlyFireWhileSelectTarget", defaultValue: true);
		Scribe_Values.Look(ref enableAdvancedFriendlyFireUtility, "enableAdvancedFriendlyFireUtility", defaultValue: true);
		Scribe_Values.Look(ref avoidFriendlyFireType, "avoidFriendlyFireType", FriendlyFireType.SiegeAndMachineGunsOnly);
		Scribe_Values.Look(ref autoSwitchToAllRangedWeapons, "autoSwitchToAllRangedWeapons", defaultValue: true);
		Scribe_Values.Look(ref dumbIgnore, "dumbIgnore", defaultValue: true);
		Scribe_Values.Look(ref chanceDumbIgnore, "chanceDumbIgnore", 0.2f);
		Scribe_Values.Look(ref checkInventoryForBetterWeapon, "checkInventoryForBetterWeapon", defaultValue: true);
		Scribe_Values.Look(ref checkInventoryForSiegeWeapon, "checkInventoryForSiegeWeapon", defaultValue: false);
		Scribe_Values.Look(ref enableNonLOSdangerTargetsCheck, "enableNonLOSdangerTargetsCheck", defaultValue: true);
		Scribe_Values.Look(ref enableAdvancedNonLOSdangerTargetCheck, "enableAdvancedNonLOSdangerTargetCheck", defaultValue: true);
		Scribe_Values.Look(ref enemiesWillNotAttackNonAggressiveColonyAnimals, "enemiesWillNotAttackNonAggressiveColonyAnimals", defaultValue: true);
		Scribe_Values.Look(ref enemiesWillBeCheckingCrossfire, "enemiesWillBeCheckingCrossfire", defaultValue: true);
		Scribe_Values.Look(ref enemiesWillApplyFirstAid, "enemiesWillApplyFirstAid", defaultValue: true);
		Scribe_Values.Look(ref enemyDoctorWillAddСonsciousnessBuff, "enemyDoctorWillAddСonsciousnessBuff", defaultValue: true);
		Scribe_Values.Look(ref enemyDoctorWillApplyFirstAidToDownedAllies, "enemyDoctorWillApplyFirstAidToDownedAllies", defaultValue: true);
		Scribe_Values.Look(ref downedAlliesScanRange, "downedAlliesScanRange", 50f);
		Scribe_Values.Look(ref downedEnemyAfterHealInheritAlliesDuty, "downedEnemyAfterHealInheritAlliesDuty", defaultValue: true);
		Scribe_Values.Look(ref allyDoctorCanHealPlayerPawns, "allyDoctorCanHealPlayerPawns", defaultValue: false);
		Scribe_Values.Look(ref allyDoctorCanHealPlayerEnemyFactions, "allyDoctorCanHealPlayerEnemyFactions", defaultValue: false);
		Scribe_Values.Look(ref layingOnGroundOnSelfTend, "layingOnGroundOnSelfTend", defaultValue: true);
		Scribe_Values.Look(ref enemiesCouldFleeAfterLosingLeader, "enemiesCouldFleeAfterLosingLeader", defaultValue: true);
		Scribe_Values.Look(ref enemiesEscapeChanceNoWeapon, "enemiesEscapeChanceNoWeapon", defaultValue: true);
		Scribe_Values.Look(ref enemiesEscapeChanceWounded, "enemiesEscapeChanceWounded", defaultValue: true);
		Scribe_Values.Look(ref enemiesEscapeChanceExhausted, "enemiesEscapeChanceExhausted", defaultValue: false);
		Scribe_Values.Look(ref enemiesEscapeDueToTemperatureInjuries, "enemiesEscapeDueToTemperatureInjuries", defaultValue: true);
		Scribe_Values.Look(ref fleeChanceMultiplier, "fleeChanceMultiplier", 0.8f);
		Scribe_Values.Look(ref medicineSpawnCount, "medicineSpawnCount", 3);
		Scribe_Values.Look(ref minRaidCountForLeader, "minRaidCountForLeader", 3);
		Scribe_Values.Look(ref minRaidCountForDoctor, "minRaidCountForDoctor", 7);
		Scribe_Values.Look(ref pawnBecomeDoctorEvery, "pawnBecomeDoctorEvery", 9);
		Scribe_Values.Look(ref useIncendiaryWeaponCheck, "useIncendiaryWeaponCheck", defaultValue: true);
		Scribe_Values.Look(ref enabledExternalTakeAndEquipJob, "enabledExternalTakeAndEquipJob", defaultValue: false);
		Scribe_Values.Look(ref extraFriendlyFireMinDistance, "extraFriendlyFireMinDistance", 2f);
		Scribe_Values.Look(ref minDistanceToGoalPosition, "minDistanceToGoalPosition", 90f);
		Scribe_Values.Look(ref minWeaponWeightForLightWeapon, "minWeaponWeightForLightWeapon", 6f);
		Scribe_Values.Look(ref minRangeForEffectiveRange, "minRangeForEffectiveRange", 22);
	}
}

