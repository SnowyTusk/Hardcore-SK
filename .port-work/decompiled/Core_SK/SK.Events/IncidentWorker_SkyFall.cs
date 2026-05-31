using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK.Events;

public class IncidentWorker_SkyFall : IncidentWorker
{
	private static readonly Pair<int, float>[] CountChance;

	private int RandomCountToDrop
	{
		get
		{
			float x = (float)Find.TickManager.TicksGame / 3600000f;
			float single = Mathf.Clamp(GenMath.LerpDouble(0f, 1.2f, 1f, 0.1f, x), 0.1f, 1f);
			return CountChance.RandomElementByWeight((Pair<int, float> pair) => (pair.First == 1) ? pair.Second : (pair.Second * single)).First;
		}
	}

	static IncidentWorker_SkyFall()
	{
		CountChance = new Pair<int, float>[4]
		{
			new Pair<int, float>(1, 1f),
			new Pair<int, float>(2, 0.95f),
			new Pair<int, float>(3, 0.7f),
			new Pair<int, float>(4, 0.4f)
		};
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected O, but got Unknown
		float value = Rand.Value;
		if (value < 0.1f)
		{
			Messages.Message("MoonFallMessageMeteorSwarm".Translate(), MessageTypeDefOf.NeutralEvent);
			return true;
		}
		if (value < 0.5f)
		{
			Map map = (Map)parms.target;
			if (!TryFindShipChunkDropCell(map.Center, map, 999999, out var pos))
			{
				return false;
			}
			SpawnShipChunks(pos, map, RandomCountToDrop);
			Messages.Message("MessageShipChunkDrop".Translate(), new TargetInfo(pos, map), MessageTypeDefOf.NeutralEvent);
			return true;
		}
		if (value < 0.6f)
		{
			Map map2 = (Map)parms.target;
			List<Thing> things = ThingSetMakerDefOf.ResourcePod.root.Generate();
			IntVec3 intVec = DropCellFinder.RandomDropSpot(map2);
			DropPodUtility.DropThingsNear(intVec, map2, things, 110, canInstaDropDuringInit: false, leaveSlag: true);
			Find.LetterStack.ReceiveLetter("LetterLabelCargoPodCrash".Translate(), "CargoPodCrash".Translate(), LetterDefOf.PositiveEvent, new TargetInfo(intVec, map2));
			return true;
		}
		if (value < 0.65f)
		{
			Map map3 = (Map)parms.target;
			if (map3.gameConditionManager.ConditionIsActive(GameConditionDefOf.Flashstorm))
			{
				return false;
			}
			int duration = Mathf.RoundToInt(new FloatRange(0.075f, 0.1f).RandomInRange * 60000f);
			GameCondition_Flashstorm gameCondition_Flashstorm = (GameCondition_Flashstorm)GameConditionMaker.MakeCondition(GameConditionDefOf.Flashstorm, duration);
			map3.gameConditionManager.RegisterCondition(gameCondition_Flashstorm);
			Find.LetterStack.ReceiveLetter("MoonFallLetterLabelFlashstorm".Translate(), "MoonFallFlashstorm".Translate(), LetterDefOf.ThreatSmall, new TargetInfo(gameCondition_Flashstorm.centerLocation.ToIntVec3, map3));
			map3.weatherManager.TransitionTo(SK_Utility.weatherchanger(map3));
			return true;
		}
		if (value < 0.95f)
		{
			Map map4 = (Map)parms.target;
			if (!SkyfallerUtil.TryFindCell(out var cell, map4))
			{
				return false;
			}
			List<Thing> list = new List<Thing>();
			float value2 = Rand.Value;
			Thing thing;
			int stackCount;
			if (value2 < 0.75f)
			{
				thing = ThingMaker.MakeThing(ThingDefOf.MineableSteel);
				stackCount = Mathf.RoundToInt(new IntRange(10, 20).RandomInRange);
			}
			else if (value2 < 0.875f)
			{
				thing = ThingMaker.MakeThing(ThingDefOfLocal.MineableComponentsIndustrial);
				stackCount = Mathf.RoundToInt(new IntRange(5, 12).RandomInRange);
			}
			else if (value2 < 0.9375f)
			{
				thing = ThingMaker.MakeThing(ThingDefOfLocal.MineableAluminium);
				stackCount = Mathf.RoundToInt(new IntRange(3, 6).RandomInRange);
			}
			else
			{
				thing = ThingMaker.MakeThing(ThingDefOfLocal.MineableTitanium);
				stackCount = Mathf.RoundToInt(new IntRange(2, 4).RandomInRange);
			}
			thing.stackCount = stackCount;
			list.Add(thing);
			if (Rand.Value < 0.35f)
			{
				SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncomingFlame, list, cell, map4);
			}
			else
			{
				SkyfallerUtil.SpawnSkyfaller(ThingDefOfLocal.FixedMeteoriteIncoming, list, cell, map4);
			}
			LetterDef textLetterDef = ((!list[0].def.building.isResourceRock) ? LetterDefOf.NeutralEvent : LetterDefOf.PositiveEvent);
			string text = string.Format(def.letterText, list[0].def.label).CapitalizeFirst();
			Find.LetterStack.ReceiveLetter(def.letterLabel, text, textLetterDef, new TargetInfo(cell, map4));
			return true;
		}
		Map map5 = (Map)parms.target;
		List<Thing> things2 = ThingSetMakerDefOf.RefugeePod.root.Generate();
		IntVec3 intVec2 = DropCellFinder.RandomDropSpot(map5);
		Pawn pawn = FindPawn(things2);
		TaggedString title = "LetterLabelRefugeePodCrash".Translate();
		TaggedString text2 = "RefugeePodCrash".Translate();
		if (pawn.ageTracker.AgeBiologicalYears > 19 && pawn.ageTracker.AgeBiologicalYears < 36 && (double)Rand.Value < 0.33)
		{
			pawn.SetFaction(Faction.OfPlayer);
			text2 = "SkyFallRefugeePodCrash".Translate();
		}
		PawnRelationUtility.TryAppendRelationsWithColonistsInfo(ref text2, ref title, pawn);
		Find.LetterStack.ReceiveLetter(title, text2, LetterDefOf.NeutralEvent, new TargetInfo(intVec2, map5));
		ActiveTransporterInfo val = new ActiveTransporterInfo();
		val.innerContainer.TryAddRangeOrTransfer(things2);
		val.openDelay = 180;
		val.leaveSlag = true;
		DropPodUtility.MakeDropPodAt(intVec2, map5, val, (Faction)null);
		return true;
	}

	private Pawn FindPawn(List<Thing> things)
	{
		for (int i = 0; i < things.Count; i++)
		{
			if (things[i] is Pawn result)
			{
				return result;
			}
			if (things[i] is Corpse corpse)
			{
				return corpse.InnerPawn;
			}
		}
		return null;
	}

	private void SpawnChunk(IntVec3 pos, Map map)
	{
		if (Rand.Value < 0.35f)
		{
			SkyfallerMaker.SpawnSkyfaller(ThingDefOfLocal.ShipChunkIncomingFlame, ThingDefOf.ShipChunk, pos, map);
		}
		else
		{
			SkyfallerMaker.SpawnSkyfaller(ThingDefOf.ShipChunkIncoming, ThingDefOf.ShipChunk, pos, map);
		}
	}

	private void SpawnShipChunks(IntVec3 firstChunkPos, Map map, int count)
	{
		SpawnChunk(firstChunkPos, map);
		for (int i = 0; i < count - 1; i++)
		{
			if (TryFindShipChunkDropCell(firstChunkPos, map, 5, out var pos))
			{
				SpawnChunk(pos, map);
			}
		}
	}

	private bool TryFindShipChunkDropCell(IntVec3 nearLoc, Map map, int maxDist, out IntVec3 pos)
	{
		return CellFinderLoose.TryFindSkyfallerCell(ThingDefOf.ShipChunkIncoming, map, TerrainAffordanceDefOf.Walkable, out pos, 10, nearLoc, maxDist, true, false, false, false, true, false, (Predicate<IntVec3>)null);
	}
}


