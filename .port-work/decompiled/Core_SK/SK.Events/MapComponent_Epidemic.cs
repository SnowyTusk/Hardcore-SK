using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class MapComponent_Epidemic : MapComponent
{
	private List<Building> cachebeds = new List<Building>();

	private bool swarmready;

	private float mticker = 3500f;

	private PawnKindDef[] plaguekindarray = new PawnKindDef[7]
	{
		PawnKindDefOfLocal.Crashbug,
		PawnKindDefOfLocal.CropEaterInsect,
		PawnKindDefOfLocal.Chinchilla,
		PawnKindDefOfLocal.Raccoon,
		PawnKindDefOfLocal.Rat,
		PawnKindDefOfLocal.Chipmunk,
		PawnKindDefOfLocal.Cockroach
	};

	private PawnKindDef[] malariakindarray = new PawnKindDef[2]
	{
		PawnKindDefOfLocal.Mosquito,
		PawnKindDefOfLocal.Fly
	};

	public MapComponent_Epidemic(Map map)
		: base(map)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref swarmready, "swarmready", defaultValue: true);
		Scribe_Values.Look(ref mticker, "mticker", 0f, forceSave: true);
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame % 250 != 0)
		{
			return;
		}
		GameCondition activeCondition = map.gameConditionManager.GetActiveCondition(GameConditionDefOfLocal.Epidemic);
		if (activeCondition == null)
		{
			return;
		}
		GameCondition_Epidemic gameCondition_Epidemic = activeCondition as GameCondition_Epidemic;
		if (gameCondition_Epidemic.epidemic != null && gameCondition_Epidemic.epidemic == HediffDefOf.Plague)
		{
			int num = new System.Random().Next(plaguekindarray.Length);
			PawnKindDef pawnKindDef = plaguekindarray[num];
			IEnumerable<Pawn> source = map.mapPawns.AllPawns.Where((Pawn f) => plaguekindarray.Contains(f.kindDef) && f.Spawned && !isAlreadyinAggroMentalState(f) && !isPlayerFaction(f));
			if (source.Count() <= (int)Math.Round(15f + Mathf.Clamp(map.mapTemperature.OutdoorTemp, 1f, 40f) * 0.5f) && pawnKindDef.race.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin) > map.mapTemperature.OutdoorTemp)
			{
				Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
				SpawnOnMap(pawn, map, IntVec3.Invalid, nearwater: false);
				AddHediff(pawn, HediffDefOf.Plague);
			}
			IntVec3 tryspawnonloc = IntVec3.Invalid;
			if (source.Count() >= 1)
			{
				tryspawnonloc = CellFinder.RandomClosewalkCellNear(source.RandomElement().Position, map, 2);
			}
			if ((double)Rand.Value > 0.9 && source.Count() >= 15)
			{
				int num2 = Rand.RangeInclusive(2, 14);
				for (int num3 = 0; num3 < num2; num3++)
				{
					Pawn pawn2 = source.RandomElement();
					if (pawn2 == null)
					{
						break;
					}
					pawn2.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter);
					pawn2.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(23000, 43000);
				}
			}
			PawnKindDef fleaKind = PawnKindDefOfLocal.Flea;
			int num4 = map.mapPawns.AllPawns.Where((Pawn f) => f.kindDef == fleaKind && f.Spawned && !isPlayerFaction(f)).Count();
			float num5 = (float)map.mapPawns.ColonistCount + 5f + (float)(int)Math.Round(Mathf.Clamp(map.mapTemperature.OutdoorTemp, 1f, 45f) * 0.2f);
			if ((float)num4 >= num5)
			{
				return;
			}
			Pawn pawn3 = PawnGenerator.GeneratePawn(fleaKind, (Faction)null);
			pawn3.def.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin);
			if (tryspawnonloc.IsValid && (double)Rand.Value >= 0.4)
			{
				SpawnOnMap(pawn3, map, tryspawnonloc, nearwater: false);
				AddHediff(pawn3, HediffDefOf.Plague);
			}
			else if ((double)Rand.Value < 0.4)
			{
				SpawnOnMap(pawn3, map, IntVec3.Invalid, nearwater: false);
				AddHediff(pawn3, HediffDefOf.Plague);
			}
		}
		if (gameCondition_Epidemic.epidemic == null || gameCondition_Epidemic.epidemic != HediffDefOfLocal.Malaria)
		{
			return;
		}
		int num6 = new System.Random().Next(malariakindarray.Length);
		PawnKindDef pawnKindDef2 = malariakindarray[num6];
		int num7 = map.mapPawns.AllPawns.Where((Pawn f) => malariakindarray.Contains(f.kindDef) && f.Spawned && !isPlayerFaction(f)).Count();
		int num8 = (int)Math.Round(10f + Mathf.Clamp(map.mapTemperature.OutdoorTemp, 1f, 45f));
		if (num7 >= num8)
		{
			return;
		}
		Pawn pawn4 = PawnGenerator.GeneratePawn(pawnKindDef2, (Faction)null);
		if ((double)Rand.Value > 0.65)
		{
			SpawnOnMap(pawn4, map, IntVec3.Invalid, nearwater: true);
			AddHediff(pawn4, HediffDefOfLocal.Malaria);
		}
		if ((float)Rand.RangeInclusive(1, 80) >= 80f)
		{
			int num9 = Rand.RangeInclusive(12, 25);
			if (num9 > num7)
			{
				num9 = num7;
			}
			for (int num10 = 0; num10 < num9; num10++)
			{
				Pawn pawn5 = map.mapPawns.AllPawns.Where((Pawn f) => malariakindarray.Contains(f.kindDef) && f.Spawned && !isAlreadyinAggroMentalState(f) && !isPlayerFaction(f)).RandomElement();
				if (pawn5 == null)
				{
					break;
				}
				pawn5.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter);
				pawn5.mindState.exitMapAfterTick = Find.TickManager.TicksGame + Rand.Range(23000, 43000);
			}
		}
		mticker += 1f;
		if (mticker >= 4000f)
		{
			swarmready = true;
			mticker = 0f;
		}
		if (swarmready && (double)Rand.Value > 0.97)
		{
			IncidentParms incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.Misc, map);
			incidentParms.forced = true;
			incidentParms.target = map;
			QueuedIncident qi = new QueuedIncident(new FiringIncident(IncidentDefOfLocal.Swarm, null, incidentParms), Find.TickManager.TicksGame + Rand.RangeInclusive(5000, 20000));
			Find.Storyteller.incidentQueue.Add(qi);
			swarmready = false;
		}
	}

	private static void SpawnPawn(Pawn pawn, IntVec3 pos, Map map)
	{
		if (pawn != null && pos.IsValid && map != null)
		{
			GenSpawn.Spawn(pawn, pos, map);
		}
	}

	private static void SpawnOnMap(Pawn pawn, Map map, IntVec3 tryspawnonloc, bool nearwater)
	{
		IntVec3 pos;
		if (tryspawnonloc.IsValid && AllowedBiome(map) && AllowedTempForPawn(pawn, tryspawnonloc, map) && !map.fogGrid.IsFogged(tryspawnonloc))
		{
			pos = tryspawnonloc;
		}
		else
		{
			pos = CellFinderLoose.RandomCellWith((IntVec3 c) => c.Standable(map) && c.InBounds(map) && ((nearwater && TerrainCheck.NearWater(c, map, 3f) && !c.Roofed(map) && !map.areaManager.Home[c]) || !nearwater) && AllowedTempForPawn(pawn, c, map) && AllowedBiome(map) && !map.fogGrid.IsFogged(c), map, 600);
			if (!pos.IsValid || (double)Rand.Value < 0.25)
			{
				RCellFinder.TryFindRandomPawnEntryCell(out var result, map, 0.5f);
				if (result.IsValid && AllowedBiome(map) && AllowedTempForPawn(pawn, result, map))
				{
					pos = result;
				}
			}
		}
		SpawnPawn(pawn, pos, map);
	}

	private static void AddHediff(Pawn pawn, HediffDef hd)
	{
		RaceProperties race = pawn.def.race;
		if (race != null && race.baseBodySize >= 1f)
		{
			Hediff hediff = HediffMaker.MakeHediff(hd, pawn);
			hediff.Severity = 0.01f;
			pawn.health.AddHediff(hediff);
		}
	}

	private static bool AllowedBiome(Map map)
	{
		if (map.TileInfo.PrimaryBiome.defName.ToString() == "IceSheet")
		{
			return false;
		}
		return true;
	}

	private static bool AllowedTempForPawn(Pawn pawn, IntVec3 c, Map map)
	{
		float statValueAbstract = pawn.def.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin);
		if (map.mapTemperature.OutdoorTemp >= 5f && WarmWinter(map))
		{
			Region regionAt_NoRebuild_InvalidAllowed = map.regionGrid.GetRegionAt_NoRebuild_InvalidAllowed(c);
			if (regionAt_NoRebuild_InvalidAllowed == null || !(regionAt_NoRebuild_InvalidAllowed.Room?.Temperature >= statValueAbstract))
			{
				return map.mapTemperature.OutdoorTemp > statValueAbstract;
			}
			return true;
		}
		return false;
	}

	private static bool WarmWinter(Map map)
	{
		if (GenLocalDate.Season(map) == Season.Winter)
		{
			return map.mapTemperature.OutdoorTemp >= 10f;
		}
		return true;
	}

	private static bool isPlayerFaction(Pawn pawn)
	{
		if (pawn.Faction != null && pawn.Faction == Faction.OfPlayer)
		{
			return true;
		}
		return false;
	}

	private static bool isAlreadyinAggroMentalState(Pawn pawn)
	{
		if (pawn.InAggroMentalState)
		{
			return pawn.MentalStateDef != MentalStateDefOfLocal.HungerState;
		}
		return false;
	}
}


