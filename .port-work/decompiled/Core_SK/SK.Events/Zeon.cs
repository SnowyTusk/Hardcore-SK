using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SK.Events;

public class Zeon : Pawn
{
	public bool Assault;

	public int LastRecordTick;

	public int shockmutationfactor = 1;

	private PawnKindDef pawnKindDef;

	private Pawn squadMember;

	public float ioncannonticker;

	public bool ioncannonready;

	public bool ioncannonenabled;

	public bool fixdoubled;

	public const int iondelay = 2500;

	public int repositestrike;

	public const int attackrange = 85;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref Assault, "Assault", defaultValue: false);
	}

	public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
	{
		if (dinfo.Def == DamageDefOf.Stun)
		{
			dinfo.SetAmount(0f);
		}
		base.PreApplyDamage(ref dinfo, out absorbed);
		repositestrike++;
		if (dinfo.Amount < 60f && (double)Rand.Range(0f, 1f) <= 0.8)
		{
			absorbed = true;
			FleckMaker.Static(DrawPos, base.Map, FleckDefOfLocal.ShieldEffect, 3.75f);
			if (!((double)Rand.Value > 0.85) || repositestrike < 250)
			{
				return;
			}
			repositestrike = 0;
			if (dinfo.Instigator != null)
			{
				IntVec3 intVec = dinfo.Instigator.Position + new IntVec3(Rand.Range(-3, 3), 0, Rand.Range(-3, 3));
				if (intVec.InBounds(base.Map) && !intVec.Roofed(base.Map))
				{
					LightningStrike(intVec, base.Map);
				}
			}
			return;
		}
		Agression();
		if (absorbed)
		{
			return;
		}
		if (!Assault)
		{
			Assault = true;
			StateGraph stateGraph = new StateGraph();
			new List<Pawn>().Add(this);
			jobs.StopAll();
			LordToil startingToil = stateGraph.AttachSubgraph(new LordJob_AssaultColony(base.Faction, canKidnap: false, canTimeoutOrFlee: true, sappers: false, useAvoidGridSmart: false, canSteal: false).CreateGraph()).StartingToil;
			if (this.GetLord() != null)
			{
				this.GetLord().Cleanup();
			}
			if (this.GetLord().CurLordToil != null)
			{
				this.GetLord().CurLordToil.Cleanup();
			}
			if (this.GetLord().LordJob != null)
			{
				this.GetLord().LordJob.Cleanup();
			}
			if (startingToil != null)
			{
				this.GetLord().Graph.StartingToil = startingToil;
				this.GetLord().Graph.AddToil(startingToil);
				this.GetLord().GotoToil(this.GetLord().Graph.StartingToil);
			}
			if (!base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.Flashstorm))
			{
				IncidentDef flashstorm = IncidentDefOfLocal.Flashstorm;
				IncidentParms parms = new IncidentParms
				{
					forced = true,
					target = Find.CurrentMap
				};
				flashstorm.Worker.TryExecute(parms);
			}
			IncidentDef shortCircuit = IncidentDefOfLocal.ShortCircuit;
			IncidentParms parms2 = new IncidentParms
			{
				forced = true,
				target = Find.CurrentMap
			};
			shortCircuit.Worker.TryExecute(parms2);
			if (!Find.FactionManager.AllFactions.Where((Faction f) => f.def == base.Faction.def).TryRandomElement(out var result))
			{
				return;
			}
			float wealthTotal = base.Map.wealthWatcher.WealthTotal;
			int num = (from Pawn pwn in base.Map.mapPawns.AllPawns
				where pwn.RaceProps.Humanlike && pwn.Faction == Faction.OfPlayer
				select pwn).ToList().Count();
			float num2 = (wealthTotal / 15000f + (float)num) * 70f;
			IntVec3 result2 = base.Position;
			int value = Rand.Int;
			IncidentParms incidentParms = new IncidentParms();
			IncidentDef raidEnemyDesperate = IncidentDefOfLocal.RaidEnemyDesperate;
			incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, base.Map);
			incidentParms.forced = true;
			incidentParms.faction = result;
			incidentParms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
			incidentParms.raidArrivalMode = PawnsArrivalModeDefOf.CenterDrop;
			incidentParms.points = Mathf.Max(incidentParms.points, result.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat));
			if (incidentParms.points < num2)
			{
				incidentParms.points = num2;
			}
			incidentParms.pawnGroupMakerSeed = value;
			PawnGroupMakerParms defaultPawnGroupMakerParms = IncidentParmsUtility.GetDefaultPawnGroupMakerParms(PawnGroupKindDefOf.Combat, incidentParms);
			defaultPawnGroupMakerParms.points = IncidentWorker_Raid.AdjustedRaidPoints(defaultPawnGroupMakerParms.points, incidentParms.raidArrivalMode, incidentParms.raidStrategy, defaultPawnGroupMakerParms.faction, PawnGroupKindDefOf.Combat, incidentParms.target, (RaidAgeRestrictionDef)null);
			PawnGroupMakerUtility.GeneratePawnKindsExample(defaultPawnGroupMakerParms);
			if (base.Position.Roofed(base.Map))
			{
				CellFinder.TryFindRandomSpawnCellForPawnNear(base.Position, base.Map, out result2);
			}
			incidentParms.spawnCenter = result2;
			raidEnemyDesperate.Worker.TryExecute(incidentParms);
		}
		health.PreApplyDamage(dinfo, out absorbed);
	}

	public void LightningStrike(IntVec3 pos, Map map)
	{
		WeatherEvent_LightningStrike newEvent = new WeatherEvent_LightningStrike(map, pos);
		map.weatherManager.eventHandler.AddEvent(newEvent);
	}

	public void Agression()
	{
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected O, but got Unknown
		float num = Rand.Range(0f, 1f);
		if (num < 0.45f)
		{
			if (num <= 0.25f)
			{
				int num2 = 0;
				foreach (Building item in base.Map.listerBuildings.allBuildingsColonist.InRandomOrder())
				{
					if (!((item.Position - base.Position).LengthHorizontal < 85f) || !((double)Rand.Value > 0.25))
					{
						continue;
					}
					IntVec3 intVec = item.Position + new IntVec3(Rand.Range(-3, 3), 0, Rand.Range(-3, 3));
					if ((float)Rand.Range(1, 100) >= 70f && fixdoubled && (base.Position - intVec).LengthHorizontal > 12f)
					{
						if (ioncannonready && intVec.InBounds(Find.CurrentMap) && !intVec.CloseToEdge(base.Map, 4))
						{
							SK_Utility.PowerBeamStrike(this, base.Map, intVec, 600);
							fixdoubled = false;
							ioncannonticker = 0f;
						}
					}
					else if (intVec.InBounds(Find.CurrentMap) && !intVec.Roofed(Find.CurrentMap))
					{
						if (num2 >= Rand.RangeInclusive(1, 2))
						{
							break;
						}
						LightningStrike(intVec, base.Map);
						num2++;
					}
				}
			}
			else if (Radar.FindFactionEnemyPawns(base.Faction, base.Position, base.Map, 85f).Count() <= 0)
			{
				IEnumerable<Pawn> source = Radar.FindFactionEnemyPawns(base.Faction, base.Position, base.Map, 85f).InRandomOrder();
				if (source.Count() > 1)
				{
					int num3 = 0;
					for (int i = 0; i < source.Count() / 10 + GenDate.YearsPassed; i++)
					{
						IntVec3 intVec2 = source.RandomElement().Position + new IntVec3(Rand.Range(-3, 3), 0, Rand.Range(-3, 3));
						if (intVec2.InBounds(Find.CurrentMap) && !intVec2.Roofed(Find.CurrentMap))
						{
							if (num3 >= Rand.RangeInclusive(1, 3))
							{
								break;
							}
							LightningStrike(intVec2, base.Map);
							num3++;
						}
					}
				}
			}
			if ((double)Rand.Value > 0.4 && !base.Position.Roofed(base.Map))
			{
				pawnKindDef = PawnKindDefOfLocal.Mech_Crawler;
				squadMember = PawnGenerator.GeneratePawn(pawnKindDef, base.Faction);
				List<Pawn> list = new List<Pawn>();
				list.Add(squadMember);
				DropPodUtility.MakeDropPodAt(CellFinder.RandomClosewalkCellNear(base.Position, base.Map, 4), base.Map, new ActiveTransporterInfo
				{
					SingleContainedThing = squadMember,
					openDelay = 80,
					leaveSlag = false
				}, (Faction)null);
				LordJob_AssaultColony lordJob = new LordJob_AssaultColony(base.Faction, canKidnap: false, canTimeoutOrFlee: true, sappers: false, useAvoidGridSmart: false, canSteal: false);
				LordMaker.MakeNewLord(base.Faction, lordJob, base.Map, list);
			}
			return;
		}
		IEnumerable<Pawn> source2 = Radar.FindFactionEnemyPawns(base.Faction, base.Position, base.Map, 85f);
		if (source2.Count() > 0)
		{
			IntVec3 intVec3 = source2.RandomElement().Position + new IntVec3(Rand.Range(-3, 3), 0, Rand.Range(-3, 3));
			if (intVec3.InBounds(Find.CurrentMap) && !intVec3.Roofed(Find.CurrentMap))
			{
				LightningStrike(intVec3, base.Map);
			}
		}
	}

	public static Corpse FindClosestMechanoidCorpse(Pawn pawn, float distance, TraverseParms traverseParams)
	{
		ThingRequest thingRequest = ThingRequest.ForGroup(ThingRequestGroup.Corpse);
		Predicate<Thing> predicate = (Thing corpse) => corpse.def == ThingDefOfLocal.Corpse_Mech_Crawler && corpse.Position.InHorDistOf(pawn.Position, distance) && pawn.Map.reservationManager.CanReserve(pawn, corpse);
		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, thingRequest, PathEndMode.Touch, traverseParams, distance, predicate, (IEnumerable<Thing>)null, 0, -1, false, RegionType.Set_Passable, false) as Corpse;
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		ioncannonready = false;
		fixdoubled = true;
		ioncannonticker = 0f;
		if (!OrbitalStrikeHelper.OrbitalDefenceDisabled(map))
		{
			ioncannonenabled = false;
		}
		if ((from Building g in map.listerBuildings.allBuildingsColonist
			where g.def == ThingDefOfLocal.ZeonArt
			select g).ToList().Count() > 0)
		{
			ioncannonenabled = false;
		}
		else
		{
			ioncannonenabled = true;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (base.Spawned && base.Position.InBounds(Find.CurrentMap))
		{
			if (!ioncannonready && ioncannonenabled)
			{
				ioncannonticker += 1f;
			}
			if (ioncannonticker >= 2500f)
			{
				fixdoubled = true;
				ioncannonready = true;
			}
			if (health.hediffSet.HasTendableHediff())
			{
				TickHeal(allowMiracles: true);
			}
			if (Find.TickManager.TicksGame % 100 == 0 && !base.Downed)
			{
				Agression();
			}
		}
	}

	private void TickHeal(bool allowMiracles)
	{
		if (Find.TickManager.TicksGame % 100 != 0 || base.Downed)
		{
			return;
		}
		Hediff[] hediffs = GetHediffs(allowMiracles);
		if (hediffs.Length == 0)
		{
			return;
		}
		Hediff hediff = hediffs.RandomElement();
		if (!hediff.TendableNow())
		{
			return;
		}
		SK_Utility.HealHediff(this, hediff, 1);
		if (allowMiracles && Rand.Value < 0.15f)
		{
			health.RemoveHediff(hediff);
		}
		else
		{
			SK_Utility.HealHediff(this, hediff, 1);
		}
		if (allowMiracles && def.repairEffect != null)
		{
			def.repairEffect.Spawn();
		}
		if (FindClosestMechanoidCorpse(this, 30f, TraverseMode.PassDoors) != null)
		{
			Thing thing = FindClosestMechanoidCorpse(this, 30f, TraverseMode.PassDoors);
			IntVec3 position = thing.Position;
			if (position.InBounds(Find.CurrentMap) && !position.Roofed(Find.CurrentMap))
			{
				LightningStrike(position, base.Map);
			}
			thing?.DeSpawn();
		}
		else
		{
			List<Pawn> list = base.Map.mapPawns.AllPawnsSpawned.Where((Pawn cr) => cr.def == ThingDefOfLocal.Mech_Crawler && cr.Downed && cr.Position.InHorDistOf(base.Position, 30f)).ToList();
			if (list.Count > 0)
			{
				HealthUtility.DamageUntilDead(list.RandomElement());
			}
		}
	}

	private Hediff[] GetHediffs(bool allowMiracles)
	{
		if (!allowMiracles)
		{
			return health.hediffSet.hediffs.Where((Hediff h) => h is Hediff_Injury).ToArray();
		}
		return health.hediffSet.hediffs.Where((Hediff h) => !(h is Hediff_AddedPart)).ToArray();
	}
}


