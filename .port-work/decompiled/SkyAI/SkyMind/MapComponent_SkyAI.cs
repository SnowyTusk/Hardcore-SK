using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using SK;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

[StaticConstructorOnStartup]
public class MapComponent_SkyAI : MapComponent
{
	public string saveGameModVersion = "";

	public int mainBlowDelay;

	public bool shouldClearMapPawns;

	public List<Lord> lords = new List<Lord>();

	public List<RaidData> raidData = new List<RaidData>();

	public Dictionary<Pawn, IntVec3> focusCells = new Dictionary<Pawn, IntVec3>();

	public Dictionary<Pawn, IntVec3> coverJobs = new Dictionary<Pawn, IntVec3>();

	public List<Pawn> destroyersExclusions = new List<Pawn>();

	public List<IntVec3> mainBlowCells = new List<IntVec3>();

	public Dictionary<Pawn, LordToil> lordtoils = new Dictionary<Pawn, LordToil>();

	public Dictionary<Pawn, Thing> activeCover = new Dictionary<Pawn, Thing>();

	public List<IntVec3> dangerousCells = new List<IntVec3>();

	public int mapPawnCount;

	public int mapRangedPawnCount;

	public List<PawnThingsOwner> pawnThings = new List<PawnThingsOwner>();

	public Dictionary<ThingCountClass, Faction> lostThings = new Dictionary<ThingCountClass, Faction>();

	public Dictionary<Thing, Faction> boughtThings = new Dictionary<Thing, Faction>();

	public Dictionary<Pawn, int> exitCounter = new Dictionary<Pawn, int>();

	private List<Pawn> reservedFocusCellPawnList;

	private List<IntVec3> reservedFocusCellIntVecList;

	private List<Pawn> reservedCoverJobPawnList;

	private List<IntVec3> reservedCoverJobIntVecList;

	private List<Pawn> reservedLordtoilsPawnList;

	private List<LordToil> reservedLordtoilsLordToilList;

	private List<Pawn> reservedActiveCoverPawnList;

	private List<Thing> reservedActiveCoverEnemyList;

	private List<ThingCountClass> reservedLostThingsThingCountList;

	private List<Faction> reservedLostThingsFactionList;

	private List<Pawn> reservedExitCounterPawnList;

	private List<int> reservedExitCounterIntList;

	private List<Thing> reservedBoughtThingsThingList;

	private List<Faction> reservedBoughtThingsFactionList;

	private bool generated;

	public bool Generated
	{
		get
		{
			return generated;
		}
		set
		{
			generated = value;
		}
	}

	public int Delay
	{
		get
		{
			if (!Generated)
			{
				return 2000;
			}
			return 60;
		}
	}

	public MapComponent_SkyAI(Map map)
		: base(map)
	{
	}

	public override void FinalizeInit()
	{
		base.FinalizeInit();
		if (lords == null)
		{
			lords = new List<Lord>();
		}
		if (raidData == null)
		{
			raidData = new List<RaidData>();
		}
		if (focusCells == null)
		{
			focusCells = new Dictionary<Pawn, IntVec3>();
		}
		if (coverJobs == null)
		{
			coverJobs = new Dictionary<Pawn, IntVec3>();
		}
		if (lordtoils == null)
		{
			lordtoils = new Dictionary<Pawn, LordToil>();
		}
		if (destroyersExclusions == null)
		{
			destroyersExclusions = new List<Pawn>();
		}
		if (mainBlowCells == null)
		{
			mainBlowCells = new List<IntVec3>();
		}
		if (activeCover == null)
		{
			activeCover = new Dictionary<Pawn, Thing>();
		}
		if (dangerousCells == null)
		{
			dangerousCells = new List<IntVec3>();
		}
		if (pawnThings == null)
		{
			pawnThings = new List<PawnThingsOwner>();
		}
		if (lostThings == null)
		{
			lostThings = new Dictionary<ThingCountClass, Faction>();
		}
		if (exitCounter == null)
		{
			exitCounter = new Dictionary<Pawn, int>();
		}
		if (boughtThings == null)
		{
			boughtThings = new Dictionary<Thing, Faction>();
		}
		GetMapPawnsNumbers(map, out mapPawnCount, out mapRangedPawnCount);
		foreach (Pawn item in Find.WorldPawns.AllPawnsAlive)
		{
			if (item == null)
			{
				continue;
			}
			if (item.health != null)
			{
				item.health.hediffSet.hediffs.RemoveAll((Hediff h) => h.def.HasModExtension<RaidLeaderAuraExtension>() || h.def.HasModExtension<RaidLeaderExtension>());
			}
			CompDoctorRole compDoctorRole = item.TryGetComp<CompDoctorRole>();
			if (compDoctorRole != null)
			{
				item.AllComps.Remove(compDoctorRole);
			}
			CompLeaderRole compLeaderRole = item.TryGetComp<CompLeaderRole>();
			if (compLeaderRole != null)
			{
				item.AllComps.Remove(compLeaderRole);
			}
			CompSquadCommanderRole compSquadCommanderRole = item.TryGetComp<CompSquadCommanderRole>();
			if (compSquadCommanderRole != null)
			{
				item.AllComps.Remove(compSquadCommanderRole);
			}
			CompGuardRole compGuardRole = item.TryGetComp<CompGuardRole>();
			if (compGuardRole != null)
			{
				item.AllComps.Remove(compGuardRole);
			}
		}
		foreach (Map map in Find.Maps)
		{
			if (map == null)
			{
				continue;
			}
			foreach (Corpse item2 in map.listerThings.AllThings.OfType<Corpse>())
			{
				Pawn innerPawn = item2.InnerPawn;
				if (innerPawn == null)
				{
					continue;
				}
				if (innerPawn.health != null)
				{
					innerPawn.health.hediffSet.hediffs.RemoveAll((Hediff h) => h.def.HasModExtension<RaidLeaderAuraExtension>() || h.def.HasModExtension<RaidLeaderExtension>());
				}
				CompDoctorRole compDoctorRole2 = innerPawn.TryGetComp<CompDoctorRole>();
				if (compDoctorRole2 != null)
				{
					innerPawn.AllComps.Remove(compDoctorRole2);
				}
				CompLeaderRole compLeaderRole2 = innerPawn.TryGetComp<CompLeaderRole>();
				if (compLeaderRole2 != null)
				{
					innerPawn.AllComps.Remove(compLeaderRole2);
				}
				CompSquadCommanderRole compSquadCommanderRole2 = innerPawn.TryGetComp<CompSquadCommanderRole>();
				if (compSquadCommanderRole2 != null)
				{
					innerPawn.AllComps.Remove(compSquadCommanderRole2);
				}
				CompGuardRole compGuardRole2 = innerPawn.TryGetComp<CompGuardRole>();
				if (compGuardRole2 != null)
				{
					innerPawn.AllComps.Remove(compGuardRole2);
				}
			}
			foreach (Pawn allPawn in map.mapPawns.AllPawns)
			{
				if (allPawn == null)
				{
					continue;
				}
				if (allPawn.health != null)
				{
					allPawn.health.hediffSet.hediffs.RemoveAll((Hediff h) => h.def.HasModExtension<RaidLeaderAuraExtension>() || h.def.HasModExtension<RaidLeaderExtension>());
				}
				if (!raidData.NullOrEmpty())
				{
					foreach (RaidData raidDatum in raidData)
					{
						if (raidDatum.raidDoctors == null || (raidDatum.raidDoctors != null && !raidDatum.raidDoctors.Contains(allPawn)))
						{
							CompDoctorRole compDoctorRole3 = allPawn.TryGetComp<CompDoctorRole>();
							if (compDoctorRole3 != null)
							{
								allPawn.AllComps.Remove(compDoctorRole3);
							}
						}
						if (raidDatum.raidLeader == null || (raidDatum.raidLeader != null && raidDatum.raidLeader != allPawn))
						{
							CompLeaderRole compLeaderRole3 = allPawn.TryGetComp<CompLeaderRole>();
							if (compLeaderRole3 != null)
							{
								allPawn.AllComps.Remove(compLeaderRole3);
							}
						}
						if (raidDatum.squadCommanders == null || (raidDatum.squadCommanders != null && (!raidDatum.squadCommanders.Contains(allPawn) || allPawn == raidDatum.raidLeader)))
						{
							CompSquadCommanderRole compSquadCommanderRole3 = allPawn.TryGetComp<CompSquadCommanderRole>();
							if (compSquadCommanderRole3 != null)
							{
								allPawn.AllComps.Remove(compSquadCommanderRole3);
							}
						}
						if (raidDatum.leaderGuards == null || (raidDatum.leaderGuards != null && !raidDatum.leaderGuards.Contains(allPawn)))
						{
							CompGuardRole compGuardRole3 = allPawn.TryGetComp<CompGuardRole>();
							if (compGuardRole3 != null)
							{
								allPawn.AllComps.Remove(compGuardRole3);
							}
						}
					}
				}
				else
				{
					CompDoctorRole compDoctorRole4 = allPawn.TryGetComp<CompDoctorRole>();
					if (compDoctorRole4 != null)
					{
						allPawn.AllComps.Remove(compDoctorRole4);
					}
					CompLeaderRole compLeaderRole4 = allPawn.TryGetComp<CompLeaderRole>();
					if (compLeaderRole4 != null)
					{
						allPawn.AllComps.Remove(compLeaderRole4);
					}
					CompSquadCommanderRole compSquadCommanderRole4 = allPawn.TryGetComp<CompSquadCommanderRole>();
					if (compSquadCommanderRole4 != null)
					{
						allPawn.AllComps.Remove(compSquadCommanderRole4);
					}
					CompGuardRole compGuardRole4 = allPawn.TryGetComp<CompGuardRole>();
					if (compGuardRole4 != null)
					{
						allPawn.AllComps.Remove(compGuardRole4);
					}
				}
			}
		}
	}

	public void ClearData()
	{
		lords = new List<Lord>();
		raidData = new List<RaidData>();
		focusCells = new Dictionary<Pawn, IntVec3>();
		coverJobs = new Dictionary<Pawn, IntVec3>();
		lordtoils = new Dictionary<Pawn, LordToil>();
		destroyersExclusions = new List<Pawn>();
		mainBlowCells = new List<IntVec3>();
		activeCover = new Dictionary<Pawn, Thing>();
		dangerousCells = new List<IntVec3>();
		pawnThings = new List<PawnThingsOwner>();
		lostThings = new Dictionary<ThingCountClass, Faction>();
		exitCounter = new Dictionary<Pawn, int>();
		boughtThings = new Dictionary<Thing, Faction>();
	}

	public static void ClearEnemyMapPawns()
	{
		Map map = Find.CurrentMap;
		if (map == null)
		{
			return;
		}
		List<Pawn> list = map.mapPawns.AllPawns.Where((Pawn p) => (int)p.RaceProps.intelligence >= 2 && !p.RaceProps.Animal && !map.fogGrid.IsFogged(p.Position) && p.Faction != null && !p.IsPrisoner && !p.IsSlave && p.Faction != Faction.OfPlayer).ToList();
		if (!list.EnumerableNullOrEmpty())
		{
			int num = list.Count() - 1;
			while (num >= 0 && !list.NullOrEmpty())
			{
				list[num].Destroy();
				num--;
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		if (Scribe.mode == LoadSaveMode.Saving && saveGameModVersion == "")
		{
			saveGameModVersion = SkyAiCore.modVersion;
		}
		if (Scribe.mode == LoadSaveMode.PostLoadInit && SkyAiCore.shouldClearData)
		{
			ClearData();
			shouldClearMapPawns = true;
			SkyAiCore.shouldClearData = false;
			Log.Message("HSK SkyAI: settings modVersion was outdated. Cleared data. Updated version.");
		}
		if (Scribe.mode == LoadSaveMode.PostLoadInit && SkyAiCore.ShouldUpdateModVersion(saveGameModVersion))
		{
			ClearData();
			shouldClearMapPawns = true;
			saveGameModVersion = SkyAiCore.modVersion;
			Log.Message("HSK SkyAI: savegame modVersion was outdated. Cleared savegame data. Updated version.");
		}
		Scribe_Values.Look(ref saveGameModVersion, "saveGameModVersion", "", forceSave: true);
		if (Scribe.mode == LoadSaveMode.Saving && raidData.Count() > 0)
		{
			raidData.RemoveAll((RaidData x) => x?.raidPawns.NullOrEmpty() ?? true);
		}
		Scribe_Collections.Look(ref raidData, "raidData", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.PostLoadInit && SkyAiCore.Settings.debugRaidData)
		{
			if (raidData.NullOrEmpty())
			{
				Log.Message("MapComponent: ExposeData. List raidData NullOrEmpty.");
			}
			if (raidData != null && !raidData.NullOrEmpty())
			{
				foreach (RaidData raidDatum in raidData)
				{
					if (raidDatum != null)
					{
						Log.Message($"MapComponent: ExposeData. Saved raidData. leader: {raidDatum.raidLeader} pawns: {raidDatum.raidPawns.Count()} doctors: {raidDatum.raidDoctors.Count()} faction: {raidDatum.faction} of def: {raidDatum.faction.def} leaderTarget: {raidDatum.leaderTarget} raidStage: {raidDatum.raidStage}");
					}
					else
					{
						Log.Message("MapComponent: ExposeData. raidData null.");
					}
				}
			}
		}
		if (Scribe.mode == LoadSaveMode.Saving && focusCells.Count() > 0)
		{
			focusCells.RemoveAll((KeyValuePair<Pawn, IntVec3> x) => x.Key == null);
		}
		Scribe_Collections.Look(ref focusCells, "focusCells", LookMode.Reference, LookMode.Undefined, ref reservedFocusCellPawnList, ref reservedFocusCellIntVecList);
		if (Scribe.mode == LoadSaveMode.Saving && coverJobs.Count() > 0)
		{
			coverJobs.RemoveAll((KeyValuePair<Pawn, IntVec3> x) => x.Key == null);
		}
		Scribe_Collections.Look(ref coverJobs, "coverJobs", LookMode.Reference, LookMode.Undefined, ref reservedCoverJobPawnList, ref reservedCoverJobIntVecList);
		if (Scribe.mode == LoadSaveMode.Saving && destroyersExclusions.Count() > 0)
		{
			destroyersExclusions.RemoveAll((Pawn x) => x == null);
		}
		Scribe_Collections.Look(ref destroyersExclusions, "destroyersExclusions", LookMode.Deep);
		Scribe_Values.Look(ref mainBlowDelay, "mainBlowDelay", 0);
		Scribe_Collections.Look(ref mainBlowCells, "mainBlow", LookMode.Undefined);
		if (Scribe.mode == LoadSaveMode.Saving && lordtoils.Count() > 0)
		{
			lordtoils.RemoveAll((KeyValuePair<Pawn, LordToil> x) => x.Key == null);
		}
		Scribe_Collections.Look(ref lordtoils, "lordtoils", LookMode.Reference, LookMode.Value, ref reservedLordtoilsPawnList, ref reservedLordtoilsLordToilList);
		if (Scribe.mode == LoadSaveMode.Saving && activeCover.Count() > 0)
		{
			activeCover.RemoveAll((KeyValuePair<Pawn, Thing> x) => x.Key == null || x.Value == null);
		}
		Scribe_Collections.Look(ref activeCover, "activeCover", LookMode.Reference, LookMode.Reference, ref reservedActiveCoverPawnList, ref reservedActiveCoverEnemyList);
		Scribe_Collections.Look(ref dangerousCells, "dangerousCells", LookMode.Undefined);
		if (Scribe.mode == LoadSaveMode.Saving && pawnThings.Count() > 0)
		{
			pawnThings.RemoveAll((PawnThingsOwner x) => x == null || x.owner == null || x.thingCount == null);
		}
		Scribe_Collections.Look(ref pawnThings, "pawnThings", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.Saving && lostThings.Count() > 0)
		{
			lostThings.RemoveAll((KeyValuePair<ThingCountClass, Faction> x) => x.Key == null || x.Value == null);
		}
		Scribe_Collections.Look(ref lostThings, "lostThings", LookMode.Deep, LookMode.Reference, ref reservedLostThingsThingCountList, ref reservedLostThingsFactionList);
		if (Scribe.mode == LoadSaveMode.Saving && exitCounter.Count() > 0)
		{
			exitCounter.RemoveAll((KeyValuePair<Pawn, int> x) => x.Key == null);
		}
		Scribe_Collections.Look(ref exitCounter, "exitCounter", LookMode.Reference, LookMode.Value, ref reservedExitCounterPawnList, ref reservedExitCounterIntList);
		if (Scribe.mode == LoadSaveMode.Saving && boughtThings.Count() > 0)
		{
			boughtThings.RemoveAll((KeyValuePair<Thing, Faction> x) => x.Key == null || x.Value == null);
		}
		Scribe_Collections.Look(ref boughtThings, "boughtThings", LookMode.Reference, LookMode.Reference, ref reservedBoughtThingsThingList, ref reservedBoughtThingsFactionList);
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (SkyAiCore.Settings.debugDisableSkyAI)
		{
			return;
		}
		if (Find.TickManager.TicksGame % 60 == 0 && shouldClearMapPawns)
		{
			ClearEnemyMapPawns();
			shouldClearMapPawns = false;
		}
		if (Find.TickManager.TicksGame % Delay == 0)
		{
			mainBlowDelay--;
			try
			{
				if (!lords.NullOrEmpty())
				{
					int num = lords.Count - 1;
					while (num >= 0 && !lords.NullOrEmpty())
					{
						Lord lord = lords[num];
						if (lord == null)
						{
							lords.Remove(lord);
						}
						Pawn trader;
						if (lord != null && lord.faction != null)
						{
							if (this.raidData == null)
							{
								this.raidData = new List<RaidData>();
							}
							if (lord.ownedPawns.NullOrEmpty() && !this.raidData.NullOrEmpty())
							{
								if (SkyAiCore.Settings.debugRaidData)
								{
									Log.Message($"MapComponent: Remove lord with empty pawn list: {lord.LordJob} with id: {lord.loadID}");
								}
								if (lord.CurLordToil != null)
								{
									lord.CurLordToil.AddFailCondition(() => true);
								}
								try
								{
									lord.Cleanup();
								}
								catch (Exception ex)
								{
									Log.Error("Error in Lord.Cleanup(): " + ex);
								}
								lords.Remove(lord);
							}
							if (!lord.ownedPawns.NullOrEmpty() && (this.raidData.NullOrEmpty() || !RaidDatasPawnsHasLord(lord, this.raidData)))
							{
								List<Pawn> list = new List<Pawn>();
								if (!lord.ownedPawns.NullOrEmpty())
								{
									foreach (Pawn ownedPawn in lord.ownedPawns)
									{
										if (AdvancedAI.PawnRaidData(ownedPawn) != null)
										{
											if (SkyAiCore.Settings.debugRaidData)
											{
												Log.Message($"MapComponent: Add pawn: {ownedPawn} tried to add pawn to generate new RaidData when already part of another raidData. Passing...");
											}
											continue;
										}
										if (SkyAiCore.Settings.debugRaidData)
										{
											Log.Message($"MapComponent: Add pawn: {ownedPawn} to raidList to generate new RaidData with lord: {lord.LordJob} with id: {lord.loadID}");
										}
										list.Add(ownedPawn);
										if (SkyAiCore.Settings.enablePawnThingOwnerData)
										{
											pawnThings.Add(AdvancedAI_CaravanUtility.PawnOwnerThingsList(ownedPawn));
										}
									}
								}
								else if (SkyAiCore.Settings.debugRaidData)
								{
									Log.Message($"MapComponent: Can't generated raid pawns, bcs of empty lord pawn list: {lord.LordJob} with id: {lord.loadID}");
								}
								if (SkyAiCore.Settings.debugRaidData)
								{
									if (this.raidData.NullOrEmpty())
									{
										Log.Message("MapComponent: Generated new RaidData bcs of raidData null or empty.");
									}
									if (!this.raidData.NullOrEmpty() && !RaidDatasPawnsHasLord(lord, this.raidData))
									{
										Log.Message($"MapComponent: Generated new RaidData bcs of raidData missing lord {lord.LordJob} with id: {lord.loadID}");
									}
								}
								if (SkyAiCore.Settings.debugLog)
								{
									Log.Message($"MapComponent: Generated raid with lord (id: {lord.loadID}) info:. Lord count: {lord.ownedPawns.Count()} LordJob: {lord.LordJob} Toil: {lord.CurLordToil} Faction: {lord.faction} of def: {lord.faction.def}");
								}
								int count = lord.ownedPawns.Count;
								trader = TraderCaravanUtility.FindTrader(lord);
								List<Pawn> list2 = new List<Pawn>();
								Pawn pawn = lord.ownedPawns.Where((Pawn pawn7) => pawn7.RaceProps.Humanlike && AdvancedAI.IsHumanlikeOnly(pawn7)).FirstOrDefault();
								bool flag = !pawn.Faction.HostileTo(Faction.OfPlayer) && !AdvancedAI.DutyHasAttackSubNodes(pawn, checkEnemyTarget: false) && trader == null;
								Pawn pawn2 = null;
								if (lord.ownedPawns.Count >= SkyAiCore.Settings.minRaidCountForLeader && pawn != null && trader == null && !flag)
								{
									pawn2 = (from pawn7 in lord.ownedPawns
										where AdvancedAI.IsGoodLeader(pawn7)
										orderby AdvancedAI.ShooterSkill(pawn7) descending, AdvancedAI.MostExperienced(pawn7) descending
										select pawn7).FirstOrDefault();
									if (pawn2 != null)
									{
										SkillRecord skill = pawn2.skills.GetSkill(SkillDefOf.Social);
										if (skill != null)
										{
											int level = skill.Level;
											foreach (SkillRecord skill2 in pawn2.skills.skills)
											{
												if (skill2.def == SkillDefOf.Social)
												{
													float f = ((float)(int)pawn2.Faction.def.techLevel * 0.1f + Rand.Value + 1f) * (float)Mathf.Max(1, level);
													skill2.Level = Mathf.Clamp(Mathf.RoundToInt(f), 5, 18);
													if (skill2.Level >= 14)
													{
														skill2.passion = Passion.Major;
													}
													else if ((int)skill2.passion < 1)
													{
														skill2.passion = Passion.Minor;
													}
													if (SkyAiCore.Settings.debugLog)
													{
														Log.Message($"{pawn2} {pawn2.Position}: Increased raid leader social skill from {level} to {skill2.Level}");
													}
													break;
												}
											}
										}
										CompLeaderRole compLeaderRole = pawn2.TryGetComp<CompLeaderRole>();
										if (compLeaderRole == null)
										{
											compLeaderRole = (CompLeaderRole)Activator.CreateInstance(typeof(CompLeaderRole));
											compLeaderRole.parent = pawn2;
											pawn2.AllComps.Add(compLeaderRole);
											compLeaderRole.Initialize(compLeaderRole.Props);
										}
										if (SkyAiCore.Settings.debugLog)
										{
											Log.Message($"{pawn2} {pawn2.Position}: is Raid Leader");
										}
									}
								}
								if (trader != null)
								{
									SkyAiCore.Settings.minRaidCountForDoctor = 3;
								}
								if (lord.ownedPawns.Count >= SkyAiCore.Settings.minRaidCountForDoctor && pawn != null)
								{
									IOrderedEnumerable<Pawn> orderedEnumerable = from pawn7 in lord.ownedPawns
										where AdvancedAI.IsHumanlikeOnly(pawn7) && !pawn7.IsPrisoner && !pawn7.IsSlave && !pawn7.WorkTypeIsDisabled(WorkTypeDefOf.Doctor) && !AdvancedAI.PrimaryIsSiegeWeapon(pawn7) && AdvancedAI.LightWeapon(pawn7) && isNotTrader(pawn7) && !SK_Utility.isMechanical(pawn7)
										orderby MedicineSkill(pawn7) descending
										select pawn7;
									int num2 = Mathf.Max(1, lord.ownedPawns.Count() / SkyAiCore.Settings.pawnBecomeDoctorEvery);
									if (!orderedEnumerable.EnumerableNullOrEmpty())
									{
										ThingDef thingDef = AdvancedAI_TendUtility.MedicineDef(lord.faction);
										int num3 = 0;
										foreach (Pawn item2 in orderedEnumerable)
										{
											if (num2 > 0 && !list2.Contains(item2) && thingDef != null && !AdvancedAI.PawnIsLeader(item2) && !AdvancedAI.PawnIsDoctor(item2) && !AdvancedAI.PawnIsGuard(item2))
											{
												list2.Add(item2);
												AdvancedAI_TendUtility.AddMedicineToInventory(item2, thingDef, new IntRange(Mathf.Max(1, SkyAiCore.Settings.medicineSpawnCount - 1), SkyAiCore.Settings.medicineSpawnCount + 1));
												CompDoctorRole compDoctorRole = item2.TryGetComp<CompDoctorRole>();
												if (compDoctorRole == null)
												{
													compDoctorRole = (CompDoctorRole)Activator.CreateInstance(typeof(CompDoctorRole));
													compDoctorRole.parent = item2;
													item2.AllComps.Add(compDoctorRole);
													compDoctorRole.Initialize(compDoctorRole.Props);
												}
												num3++;
											}
											if (num3 >= num2)
											{
												break;
											}
										}
									}
								}
								if (SkyAiCore.Settings.debugLog)
								{
									foreach (Pawn item3 in list2)
									{
										Log.Message($"{item3} {item3.Position}: is Doctor");
									}
								}
								if (!lord.ownedPawns.Where((Pawn pawn7) => pawn7 != null && pawn7.mindState != null && pawn7.mindState.duty != null && pawn7.mindState.duty.def == DutyDefOf.Breaching).EnumerableNullOrEmpty())
								{
									if (SkyAiCore.Settings.debugLog)
									{
										Log.Message("BreachingAI. Try to distribute additional siege equipment.");
									}
									AdvancedAI_BreachingUtility.TryDistributeAdditionalSiegeWeaponForRaidPawns(lord.ownedPawns);
								}
								List<Pawn> leaderGuards = new List<Pawn>();
								RaidData item = new RaidData(lord.faction, list, count, list2, leaderGuards, pawn2, RaidData.RaidStage.start, IntVec3.Invalid);
								this.raidData.Add(item);
								if (SkyAiCore.Settings.debugRaidData)
								{
									Log.Message($"MapComponent: Added new raidData by Leader: {pawn2} count: {list.Count} Doctors count: {list2.Count()} with faction: {lord.faction}");
								}
								AdvancedAI_SquadUtility.MakeSimpleSquad(pawn2, item, enableSquadFormed: false);
							}
						}
						num--;
						bool isNotTrader(Pawn pawn7)
						{
							if (trader != null)
							{
								if (trader != null)
								{
									return pawn7 != trader;
								}
								return false;
							}
							return true;
						}
					}
				}
			}
			catch (Exception arg)
			{
				Log.Error($"MapComponent_SkyAI: RaidData Add part exception: {arg}");
			}
			try
			{
				if (!this.raidData.NullOrEmpty())
				{
					if (SkyAiCore.Settings.debugRaidData)
					{
						for (int num4 = 0; num4 < this.raidData.Count; num4++)
						{
							Log.Message($"MapComponent: Active raidData {num4}: With leader: {this.raidData[num4].raidLeader} count: {this.raidData[num4].raidPawns.Count()} doctors: {this.raidData[num4].raidDoctors.Count()} faction: {this.raidData[num4].faction} of def: {this.raidData[num4].faction.def}");
						}
					}
					for (int num5 = this.raidData.Count - 1; num5 >= 0; num5--)
					{
						RaidData raidData = this.raidData[num5];
						if (raidData != null)
						{
							List<SquadData> squads = raidData.squads;
							if (squads.NullOrEmpty())
							{
								if (raidData.raidLeader != null)
								{
									AdvancedAI_SquadUtility.MakeSimpleSquad(raidData.raidLeader, raidData, enableSquadFormed: false);
									if (SkyAiCore.Settings.debugRaidData)
									{
										Log.Message($"MapComponent: MakeSimpleSquad. with leader: {raidData.raidLeader}");
									}
								}
								else
								{
									raidData.raidStage = RaidData.RaidStage.fleeing;
								}
							}
							else
							{
								for (int num6 = squads.Count - 1; num6 >= 0; num6--)
								{
									SquadData squad = squads[num6];
									if (squad != null)
									{
										List<Map> maps = Find.Maps;
										for (int num7 = 0; num7 < maps.Count; num7++)
										{
											Lord lord2 = maps[num7].lordManager.lords.Where((Lord x) => x.loadID.Equals(squad.id)).FirstOrDefault();
											if (lord2 != null)
											{
												if (!lord2.ownedPawns.NullOrEmpty() && !lord2.ownedPawns.SequenceEqual(squad.squadPawns))
												{
													squad.squadPawns = new List<Pawn>(lord2.ownedPawns);
													if (SkyAiCore.Settings.debugRaidData)
													{
														Log.Message($"MapComponent: Update squad. Sync1: {squad.squadName} id: {squad.id} Commander: {squad.squadCommander} Pawns: {squad.squadPawns.Count} lord id: {lord2.loadID} lord pawns: {lord2.ownedPawns.Count}");
													}
												}
											}
											else if (!squad.squadPawns.NullOrEmpty())
											{
												if (squad.squadCommander == null)
												{
													continue;
												}
												Lord lord3 = squad.squadCommander.GetLord();
												if (lord3 != null)
												{
													squad.id = lord3.loadID;
													if (SkyAiCore.Settings.debugRaidData)
													{
														Log.Message($"MapComponent: Update squad. Sync2: {squad.squadName} id: {squad.id} Commander: {squad.squadCommander} Pawns: {squad.squadPawns.Count}");
													}
													continue;
												}
												Pawn pawn3 = squad.squadPawns.Where((Pawn pawn7) => AdvancedAI.IsActivePawn(pawn7)).FirstOrDefault();
												if (pawn3 == null)
												{
													continue;
												}
												Lord lord4 = pawn3.GetLord();
												if (lord4 != null)
												{
													squad.id = lord4.loadID;
													if (SkyAiCore.Settings.debugRaidData)
													{
														Log.Message($"MapComponent: Update squad. Sync3: {squad.squadName} id: {squad.id} FirstPawn: {pawn3} Pawns: {squad.squadPawns.Count}");
													}
												}
											}
											else
											{
												if (SkyAiCore.Settings.debugRaidData)
												{
													Log.Message($"MapComponent: Squad removed: {squad.squadName} id: {squad.id} Pawns: {squad.squadPawns.Count}");
												}
												squads.Remove(squad);
											}
										}
									}
								}
							}
							if (!raidData.raidPawns.NullOrEmpty())
							{
								Pawn p = AdvancedAI.FirstRaidPawnAtFast(raidData);
								EnsureHasWeapon(ref p);
								if (p != null && !AdvancedAI.HasDefendBaseDuty(p) && !AdvancedAI_SquadUtility.RaidIsCapableOfFighting(raidData, 0.4f))
								{
									raidData.raidStage = RaidData.RaidStage.fleeing;
								}
								bool flag2 = !SkyAiCore.Settings.enableRaidLeaderGathersTroopsNearColony && raidData.raidStage == RaidData.RaidStage.start;
								if (!AdvancedAI.RaidLeaderIsActive(raidData) && (AdvancedAI_SquadUtility.IsStartingRaidStage(raidData) || flag2))
								{
									if (raidData.startAttackingDelay > 0 && raidData.squadDefence.Any((KeyValuePair<Lord, bool> keyValuePair4) => keyValuePair4.Value))
									{
										raidData.startAttackingDelay--;
										if (SkyAiCore.Settings.debugRaidData)
										{
											Log.Message($"MapComponent: Raid stage delay: {raidData.startAttackingDelay}");
										}
									}
									if (raidData.startAttackingDelay <= 0)
									{
										if (SkyAiCore.Settings.debugRaidData)
										{
											Log.Message($"MapComponent: Raid stage changed to {RaidData.RaidStage.attack}");
										}
										AdvancedAI_SquadUtility.UpdateStageForSiegeAI(raidData);
										raidData.raidStage = RaidData.RaidStage.attack;
									}
								}
								try
								{
									int num8 = raidData.raidPawns.Count - 1;
									while (num8 >= 0 && !raidData.raidPawns.NullOrEmpty())
									{
										Pawn p2 = raidData.raidPawns[num8];
										EnsureHasWeapon(ref p2);
										if (p2 == null || ShouldBeRemovedFromRaidDataPawns(p2))
										{
											raidData.raidPawns.Remove(p2);
										}
										num8--;
									}
								}
								catch (Exception arg2)
								{
									Log.Error($"MapComponent_SkyAI: RaidData check. RaidPawns duty. part exception: {arg2}");
								}
							}
							if (!raidData.raidDoctors.NullOrEmpty())
							{
								int num9 = raidData.raidDoctors.Count - 1;
								while (num9 >= 0 && !raidData.raidDoctors.NullOrEmpty())
								{
									Pawn pawn4 = raidData.raidDoctors[num9];
									if (pawn4 != null)
									{
										if (!raidData.raidPawns.NullOrEmpty() && !raidData.raidPawns.Contains(pawn4))
										{
											if (SkyAiCore.Settings.debugRaidData)
											{
												Log.Message($"MapComponent: Removed doctor pawn: {pawn4}, bcs of pawn missing in raidPawn list");
											}
											AdvancedAI.ClearRoleComps(pawn4);
											raidData.raidDoctors.Remove(pawn4);
										}
										if (ShouldBeRemovedFromRaidDataPawns(pawn4))
										{
											if (SkyAiCore.Settings.debugRaidData)
											{
												Log.Message($"MapComponent: Removed doctor pawn {pawn4} from doctor list. Reason: ShouldBeRemovedFromRaidDataPawns.");
											}
											AdvancedAI.ClearRoleComps(pawn4);
											raidData.raidDoctors.Remove(pawn4);
										}
										if (pawn4.Faction == null || pawn4.IsPrisoner || pawn4.IsSlave)
										{
											if (SkyAiCore.Settings.debugRaidData)
											{
												Log.Message($"MapComponent: Removed doctor pawn {pawn4} from doctor list. Reason: Pawn faction null or is prisoner.");
											}
											AdvancedAI.ClearRoleComps(pawn4);
											raidData.raidDoctors.Remove(pawn4);
										}
										if (pawn4.Faction != null && pawn4.Faction == Faction.OfPlayer)
										{
											if (SkyAiCore.Settings.debugRaidData)
											{
												Log.Message($"MapComponent: Removed doctor pawn {pawn4} from doctor list. Reason: Pawn has player faction.");
											}
											AdvancedAI.ClearRoleComps(pawn4);
											raidData.raidDoctors.Remove(pawn4);
										}
									}
									num9--;
								}
							}
							Pawn raidLeader = raidData.raidLeader;
							if (raidLeader != null)
							{
								if (!raidData.raidPawns.NullOrEmpty() && !raidData.raidPawns.Contains(raidLeader))
								{
									AdvancedAI.ClearRoleComps(raidLeader);
									raidData.raidLeader = null;
								}
								if (ShouldBeRemovedFromRaidDataPawns(raidLeader))
								{
									if (SkyAiCore.Settings.debugRaidData)
									{
										Log.Message($"MapComponent: Removed leader pawn {raidLeader} from raid leader duty. Reason: ShouldBeRemovedFromRaidDataPawns.");
									}
									AdvancedAI.ClearRoleComps(raidLeader);
									raidData.raidLeader = null;
								}
								if (raidLeader.Faction == null || raidLeader.IsPrisoner || raidLeader.IsSlave)
								{
									if (SkyAiCore.Settings.debugRaidData)
									{
										Log.Message($"MapComponent: Removed leader pawn {raidLeader} from raid leader duty. Reason: Pawn faction null or is prisoner.");
									}
									AdvancedAI.ClearRoleComps(raidLeader);
									raidData.raidLeader = null;
								}
								if (raidLeader.Faction != null && (raidLeader.Faction == null || raidLeader.Faction == Faction.OfPlayer))
								{
									if (SkyAiCore.Settings.debugRaidData)
									{
										Log.Message($"MapComponent: Removed leader pawn {raidLeader} from raid leader duty. Reason: Pawn has player faction.");
									}
									AdvancedAI.ClearRoleComps(raidLeader);
									raidData.raidLeader = null;
								}
							}
							if (raidData.raidPawns.NullOrEmpty())
							{
								if (SkyAiCore.Settings.debugRaidData)
								{
									Log.Message($"MapComponent: Remove raid data. Reason: RaidData missing leader, doctors. Raid pawn count: {raidData.raidPawns.Count()}");
								}
								this.raidData.Remove(raidData);
							}
							try
							{
								if (!raidData.squadCommanders.NullOrEmpty())
								{
									int num10 = raidData.squadCommanders.Count - 1;
									while (num10 >= 0 && !raidData.squadCommanders.NullOrEmpty())
									{
										Pawn pawn5 = raidData.squadCommanders[num10];
										if (pawn5 != null && ShouldBeRemovedFromRaidDataPawns(pawn5))
										{
											AdvancedAI.ClearRoleComps(pawn5);
											raidData.squadCommanders.Remove(pawn5);
										}
										num10--;
									}
								}
								if (!raidData.raidOrders.EnumerableNullOrEmpty())
								{
									List<Pawn> list3 = AdvancedAI_SquadUtility.RaidSquadCommanders(raidData, checkReserved: true);
									if (!list3.NullOrEmpty())
									{
										List<Pawn> list4 = new List<Pawn>();
										if (raidData.raidOrders.Count > 0)
										{
											int num11 = raidData.raidOrders.Count - 1;
											while (num11 >= 0 && !raidData.raidOrders.EnumerableNullOrEmpty())
											{
												KeyValuePair<Pawn, bool> keyValuePair = raidData.raidOrders.ElementAt(num11);
												Pawn key = keyValuePair.Key;
												if (key == null || !AdvancedAI.IsActivePawn(key))
												{
													raidData.raidOrders.Remove(keyValuePair.Key);
												}
												else if (keyValuePair.Value && !list4.Contains(keyValuePair.Key))
												{
													list4.Add(keyValuePair.Key);
												}
												num11--;
											}
										}
										if (list4.Count >= list3.Count)
										{
											raidData.raidIsReady = true;
										}
										if (SkyAiCore.Settings.debugLog)
										{
											Log.Message(string.Format("MapComponent: Readiness: {0}/{1}. Check squad Commanders: {2}", list4.Count, list3.Count, GeneralExtensions.Join<Pawn>((IEnumerable<Pawn>)list3, (Func<Pawn, string>)null, ", ").ToString()));
										}
										list4.Clear();
									}
								}
							}
							catch (Exception arg3)
							{
								Log.Error($"MapComponent_SkyAI: RaidData check squadCommanders: {arg3}");
							}
							if (!raidData.squadDefence.EnumerableNullOrEmpty())
							{
								int num12 = raidData.squadDefence.Count - 1;
								while (num12 >= 0 && !raidData.squadDefence.EnumerableNullOrEmpty())
								{
									KeyValuePair<Lord, bool> keyValuePair2 = raidData.squadDefence.ElementAt(num12);
									if (keyValuePair2.Key == null)
									{
										raidData.squadDefence.Remove(keyValuePair2.Key);
									}
									num12--;
								}
							}
							if (!raidData.squadDefencePoint.EnumerableNullOrEmpty())
							{
								int num13 = raidData.squadDefencePoint.Count - 1;
								while (num13 >= 0 && !raidData.squadDefencePoint.EnumerableNullOrEmpty())
								{
									KeyValuePair<Lord, IntVec3> keyValuePair3 = raidData.squadDefencePoint.ElementAt(num13);
									if (keyValuePair3.Key == null)
									{
										raidData.squadDefencePoint.Remove(keyValuePair3.Key);
									}
									num13--;
								}
							}
							List<ExitData> exitCells = raidData.exitCells;
							if (!exitCells.EnumerableNullOrEmpty())
							{
								int num14 = exitCells.Count - 1;
								while (num14 >= 0 && !exitCells.EnumerableNullOrEmpty())
								{
									ExitData exitData = exitCells.ElementAt(num14);
									if (exitData != null && Find.TickManager.TicksGame - exitData.dirtyTime >= 4000)
									{
										exitCells.Remove(exitData);
									}
									num14--;
								}
							}
						}
					}
				}
			}
			catch (Exception arg4)
			{
				Log.Error($"MapComponent_SkyAI: RaidData check part exception: {arg4}");
			}
			if (!focusCells.EnumerableNullOrEmpty())
			{
				int num15 = focusCells.Count - 1;
				while (num15 >= 0 && !focusCells.EnumerableNullOrEmpty())
				{
					Pawn key2 = focusCells.ElementAt(num15).Key;
					if (key2 != null && ShouldBeRemoved(key2))
					{
						focusCells.Remove(key2);
					}
					num15--;
				}
			}
			if (!coverJobs.EnumerableNullOrEmpty())
			{
				int num16 = coverJobs.Count - 1;
				while (num16 >= 0 && !coverJobs.EnumerableNullOrEmpty())
				{
					Pawn key3 = coverJobs.ElementAt(num16).Key;
					if (key3 != null && ShouldBeRemoved(key3))
					{
						coverJobs.Remove(key3);
					}
					num16--;
				}
			}
			if (!destroyersExclusions.NullOrEmpty())
			{
				int num17 = destroyersExclusions.Count - 1;
				while (num17 >= 0 && !destroyersExclusions.NullOrEmpty())
				{
					Pawn pawn6 = destroyersExclusions[num17];
					if (ShouldBeRemoved(pawn6))
					{
						destroyersExclusions.Remove(pawn6);
					}
					num17--;
				}
			}
			try
			{
				if (SkyAiCore.Settings.enableMainBlowSiegeTactic && mainBlowCells.NullOrEmpty() && !this.raidData.NullOrEmpty())
				{
					RaidData raidData2 = this.raidData.Where((RaidData r) => r.raidLeader != null && r.raidLeader.Spawned && AdvancedAI.IsActivePawn(r.raidLeader) && r.raidLeader.TryGetComp<CompLeaderRole>() != null && AdvancedAI.IsValidLoc(r.raidLeader.TryGetComp<CompLeaderRole>().BlockerCell)).FirstOrDefault();
					if (raidData2 != null)
					{
						Pawn raidLeader2 = raidData2.raidLeader;
						IntVec3 intVec = IntVec3.Invalid;
						IntVec3 intVec2 = IntVec3.Invalid;
						CompLeaderRole compLeaderRole2 = raidLeader2.TryGetComp<CompLeaderRole>();
						if (compLeaderRole2 != null)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
							{
								Log.Message($"{raidLeader2} {raidLeader2.Position}: Received from comp focus cell: {compLeaderRole2.BlockerCell} enemyTarget: {compLeaderRole2.LeaderEnemyTarget}");
							}
							intVec2 = compLeaderRole2.LeaderEnemyTarget;
							intVec = compLeaderRole2.BlockerCell;
						}
						else if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
						{
							Log.Message($"{raidLeader2} {raidLeader2.Position}: Comp focus cell data empty.");
						}
						if (intVec.IsValid && raidLeader2.Position.DistanceTo(intVec) < 120f)
						{
							if (SkyAiCore.Settings.debugLog && SkyAiCore.Settings.enableMainBlowSiegeTactic)
							{
								Log.Message($"{raidLeader2} {raidLeader2.Position}: Exec MainBlow tactic with focus cell: {intVec} enemyTarget: {intVec2}");
							}
							AdvancedAI.AddCellsToMainBlow(raidLeader2, intVec, intVec2, 6f, useCellsBetween: true);
						}
					}
				}
			}
			catch (Exception arg5)
			{
				Log.Error($"MapComponent_SkyAI: Mainblow part exception: {arg5}");
			}
			Generated = false;
		}
		if (Find.TickManager.TicksGame % 600 == 0 && !exitCounter.NullOrEmpty())
		{
			int num18 = exitCounter.Count - 1;
			while (num18 >= 0 && !exitCounter.NullOrEmpty())
			{
				Pawn key4 = exitCounter.ElementAt(num18).Key;
				if (key4 != null)
				{
					if (ShouldBeRemovedFromRaidDataPawns(key4))
					{
						exitCounter.Remove(key4);
					}
					else
					{
						int value = exitCounter.ElementAt(num18).Value;
						exitCounter.Remove(key4);
						exitCounter.Add(key4, value + 600);
					}
				}
				num18--;
			}
		}
		if (Find.TickManager.TicksGame % 900 == 0)
		{
			dangerousCells.Clear();
		}
		if (Find.TickManager.TicksGame % 1800 == 0)
		{
			GetMapPawnsNumbers(base.map, out mapPawnCount, out mapRangedPawnCount);
			if (!pawnThings.NullOrEmpty())
			{
				for (int num19 = pawnThings.Count - 1; num19 >= 0; num19--)
				{
					PawnThingsOwner pawnThingsOwner = pawnThings.ElementAt(num19);
					if (pawnThingsOwner != null)
					{
						Pawn owner = pawnThingsOwner.owner;
						if (owner == null || ShouldBeRemovedFromRaidDataPawns(owner))
						{
							if (SkyAiCore.Settings.debugPawnThingsOwner)
							{
								Log.Message($"MapComponent. Removed pawnThingOwner: {pawnThingsOwner} bcs of pawn null or should be removed.");
							}
							pawnThings.Remove(pawnThingsOwner);
						}
					}
				}
			}
			if (!lostThings.EnumerableNullOrEmpty())
			{
				for (int num20 = lostThings.Count - 1; num20 >= 0; num20--)
				{
					ThingCountClass key5 = lostThings.ElementAt(num20).Key;
					if (key5 != null && (key5.thing == null || AdvancedAI_CaravanUtility.CurrentOwnerOf(key5.thing) != null))
					{
						if (SkyAiCore.Settings.debugPawnThingsOwner)
						{
							Log.Message($"MapComponent. Removed lostThings item: {key5} bcs of item owner changed or item null.");
						}
						lostThings.Remove(key5);
					}
				}
			}
		}
		if (Find.TickManager.TicksGame % 5000 == 0 && !boughtThings.EnumerableNullOrEmpty())
		{
			for (int num21 = boughtThings.Count - 1; num21 >= 0; num21--)
			{
				Thing key6 = boughtThings.ElementAt(num21).Key;
				Map map = base.map;
				if (key6 == null || !key6.Position.InBounds(map) || map.areaManager.Home[key6.Position])
				{
					boughtThings.Remove(key6);
				}
			}
		}
		if (Find.TickManager.TicksGame % 12000 == 0 && !mainBlowCells.NullOrEmpty())
		{
			int num22 = mainBlowCells.Count - 1;
			while (num22 >= 0 && !mainBlowCells.NullOrEmpty())
			{
				mainBlowCells.Remove(mainBlowCells[num22]);
				num22--;
			}
		}
		if (Find.TickManager.TicksGame % 60000 != 0 || lordtoils.EnumerableNullOrEmpty())
		{
			return;
		}
		int num23 = lordtoils.Count - 1;
		while (num23 >= 0 && !lordtoils.EnumerableNullOrEmpty())
		{
			Pawn key7 = lordtoils.ElementAt(num23).Key;
			if (key7 != null && ShouldBeRemovedFromRaidDataPawns(key7))
			{
				lordtoils.Remove(key7);
			}
			num23--;
		}
	}

	public void EnsureHasWeapon(ref Pawn p)
	{
		if (p == null)
		{
			return;
		}
		if (p.EquippedWornOrInventoryThings != null && p.EquippedWornOrInventoryThings.Where((Thing i) => i.def.IsWeapon) == null)
		{
			foreach (string item in p.kindDef.weaponTags)
			{
				ThingDef thingDef = DefDatabase<ThingDef>.AllDefsListForReading.Where((ThingDef w) => w.weaponTags.Contains(item)).RandomElementWithFallback();
				if (thingDef != null)
				{
					ThingWithComps newEq = (ThingWithComps)ThingMaker.MakeThing(thingDef);
					p.equipment.AddEquipment(newEq);
					break;
				}
			}
			return;
		}
		if (p.equipment == null || p.equipment.PrimaryEq != null)
		{
			return;
		}
		Thing thing = null;
		foreach (Thing item2 in p.inventory.innerContainer)
		{
			if (item2.def.equipmentType == EquipmentType.Primary)
			{
				thing = item2;
				break;
			}
		}
		if (thing != null)
		{
			p.inventory.innerContainer.Remove(thing);
			p.equipment.AddEquipment(thing as ThingWithComps);
		}
	}

	public static bool RaidDatasPawnsHasLord(Lord lord, List<RaidData> raidDatas)
	{
		if (!raidDatas.NullOrEmpty())
		{
			for (int i = 0; i < raidDatas.Count; i++)
			{
				RaidData raidData = raidDatas[i];
				if (RaidDataPawnsHasLord(lord, raidData))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool RaidDataPawnsHasLord(Lord lord, RaidData raidData)
	{
		for (int i = 0; i < raidData.raidPawns.Count; i++)
		{
			Pawn pawn = raidData.raidPawns[i];
			if (pawn != null && pawn.Spawned && pawn.GetLord() == lord)
			{
				return true;
			}
		}
		return false;
	}

	public static int MedicineSkill(Pawn pawn)
	{
		if (pawn.skills != null && !pawn.skills.skills.NullOrEmpty())
		{
			foreach (SkillRecord skill in pawn.skills.skills)
			{
				if (skill.def == SkillDefOf.Medicine)
				{
					return skill.Level;
				}
			}
		}
		return 0;
	}

	public static bool ShouldBeRemovedFromRaidDataPawns(Pawn pawn)
	{
		if (pawn == null)
		{
			return true;
		}
		if (!pawn.Spawned || pawn.Dead || pawn.IsPrisoner || pawn.IsSlave || pawn.IsColonist)
		{
			return true;
		}
		if (pawn.Faction != null && pawn.Faction == Faction.OfPlayer)
		{
			return true;
		}
		return false;
	}

	public static bool ShouldBeRemoved(Pawn pawn)
	{
		if (ShouldBeRemovedFromRaidDataPawns(pawn))
		{
			return true;
		}
		if (pawn.Downed)
		{
			return true;
		}
		return false;
	}

	public static void GetMapPawnsNumbers(Map map, out int pawnsCount, out int rangedPawnsCount)
	{
		int num = 0;
		int num2 = 0;
		IEnumerable<Pawn> source = map.mapPawns.AllPawnsSpawned.Where((Pawn p) => AdvancedAI.IsHumanlikeOnly(p));
		for (int num3 = 0; num3 < source.Count(); num3++)
		{
			Pawn pawn = source.ElementAt(num3);
			if (!pawn.Downed && !pawn.Dead)
			{
				if (!pawn.IsColonist && !pawn.IsPrisoner && !pawn.IsSlave)
				{
					num++;
				}
				if (!AdvancedAI.IsMeleeVerb(pawn))
				{
					num2++;
				}
			}
		}
		pawnsCount = num;
		rangedPawnsCount = num2;
	}
}

