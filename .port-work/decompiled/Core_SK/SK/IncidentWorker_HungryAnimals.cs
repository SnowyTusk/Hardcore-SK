using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class IncidentWorker_HungryAnimals : IncidentWorker
{
	public static IntRange maxPawnCount = new IntRange(8, 12);

	public static int minTemperature = -3;

	public static float minRoomCleanless = -1f;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Dictionary<Room, float> dictionary = DirtyRooms(map, minRoomCleanless);
		if (!dictionary.EnumerableNullOrEmpty() && dictionary.Count > 0 && !CellsWithFood(map, dictionary).EnumerableNullOrEmpty())
		{
			return CellsWithFood(map, dictionary).Count > 0;
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		Dictionary<Room, float> dictionary = DirtyRooms(map, minRoomCleanless);
		if (dictionary.EnumerableNullOrEmpty())
		{
			Log.Message("Dirty rooms not found.");
			return false;
		}
		Dictionary<IntVec3, string> dictionary2 = CellsWithFood(map, dictionary);
		if (!dictionary2.EnumerableNullOrEmpty() && dictionary2.Count() > 0)
		{
			KeyValuePair<IntVec3, string> keyValuePair = dictionary2.RandomElement();
			string value = keyValuePair.Value;
			IntVec3 key = keyValuePair.Key;
			Log.Message($"Selected: location: {key} with foodtype: {value}");
			PawnKindDef animalKind = ((!value.Equals("food")) ? PawnKindDefOfLocal.Crashbug : PawnKindDefOfLocal.Cockroach);
			float f = 1f;
			Room room = key.GetRoom(map);
			if (room != null)
			{
				f = room.GetStat(RoomStatDefOf.Cleanliness);
			}
			float amount = Mathf.Abs(f) * 2f;
			List<Pawn> list = GenerateAnimals(animalKind, amount);
			for (int i = 0; i < list.Count; i++)
			{
				Pawn pawn = list[i];
				IntVec3 loc = CellFinder.RandomClosewalkCellNear(key, map, 4);
				GenSpawn.Spawn(pawn, loc, map, Rot4.Random);
				if (pawn.needs.food != null)
				{
					pawn.needs.food.CurLevel = 0.3f;
				}
			}
			Find.LetterStack.ReceiveLetter("HungryFlockTitle".Translate(), "HungryFlockText".Translate(), LetterDefOf.NegativeEvent, list[0]);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			return true;
		}
		Log.Message("No ingestible found in rooms.");
		return false;
	}

	public Dictionary<IntVec3, string> CellsWithFood(Map map, Dictionary<Room, float> dirtyRooms)
	{
		Dictionary<IntVec3, string> dictionary = new Dictionary<IntVec3, string>();
		foreach (KeyValuePair<Room, float> dirtyRoom in dirtyRooms)
		{
			Room key = dirtyRoom.Key;
			if (key == null || !(key.Temperature > (float)minTemperature))
			{
				continue;
			}
			foreach (IntVec3 cell in key.Cells)
			{
				IEnumerable<IntVec3> enumerable = from i in cell.GetThingList(map)
					where SK_Utility.isFood(i.def)
					select i.Position;
				if (!enumerable.EnumerableNullOrEmpty())
				{
					foreach (IntVec3 item in enumerable)
					{
						if (!dictionary.ContainsKey(item))
						{
							dictionary.Add(item, "food");
						}
					}
				}
				IEnumerable<IntVec3> enumerable2 = from i in cell.GetThingList(map)
					where SK_Utility.isRottable(i.def)
					select i.Position;
				if (enumerable2.EnumerableNullOrEmpty())
				{
					continue;
				}
				foreach (IntVec3 item2 in enumerable2)
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, "rottable");
					}
				}
			}
		}
		return dictionary;
	}

	public Dictionary<Room, float> DirtyRooms(Map map, float minCleanless)
	{
		Dictionary<Room, float> dictionary = new Dictionary<Room, float>();
		if (map == null)
		{
			return dictionary;
		}
		IEnumerable<IntVec3> enumerable = map.AllCells.Where((IntVec3 m) => m.InBounds(map) && map.areaManager.Home[m]);
		if (!enumerable.EnumerableNullOrEmpty())
		{
			foreach (IntVec3 item in enumerable)
			{
				Room room = item.GetRoom(map);
				if (room != null && !dictionary.ContainsKey(room))
				{
					float stat = room.GetStat(RoomStatDefOf.Cleanliness);
					if (!(stat > minCleanless))
					{
						dictionary.Add(room, stat);
					}
				}
			}
		}
		return dictionary;
	}

	public static List<Pawn> GenerateAnimals(PawnKindDef animalKind, float amount)
	{
		int num = Mathf.Clamp(Mathf.RoundToInt(amount), 1, maxPawnCount.RandomInRange);
		List<Pawn> list = new List<Pawn>();
		for (int i = 0; i < num; i++)
		{
			PawnGenerationRequest request = new PawnGenerationRequest(animalKind, (Faction)null, PawnGenerationContext.NonPlayer, -1, false, false, false, true, false, 0f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, DevelopmentalStage.Adult, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false);
			list.Add(PawnGenerator.GeneratePawn(request));
		}
		return list;
	}
}


