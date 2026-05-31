using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

internal class IncidentWorker_CaravanAnimal : IncidentWorker
{
	protected override bool CanFireNowSub(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		bool flag = !map.gameConditionManager.ConditionIsActive(GameConditionDefOf.ToxicFallout);
		if (!flag && Controller.Settings.makeIncidentDesperate)
		{
			flag = true;
		}
		if (flag && TryFindEntryCell(map, out var _))
		{
			return PickPawnKindDef(map).Count > 0;
		}
		return false;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (!TryFindEntryCell(map, out var cell))
		{
			return false;
		}
		IntVec3 loc = CellFinder.RandomClosewalkCellNear(cell, map, 10);
		List<Pawn> list = GenerateGroup(map);
		Pawn pawn = new Pawn();
		foreach (Pawn item in list)
		{
			GenSpawn.Spawn(item, loc, map, Rot4.Random);
			item.mindState.exitMapAfterTick = Find.TickManager.TicksGame + 100000;
			pawn = item;
		}
		Find.LetterStack.ReceiveLetter("CAWILabel".Translate(pawn.Named("PAWN")).AdjustedFor(pawn), "CAWI".Translate(pawn.Named("PAWN")).AdjustedFor(pawn), LetterDefOf.PositiveEvent, pawn);
		return true;
	}

	private bool TryFindEntryCell(Map map, out IntVec3 cell)
	{
		return RCellFinder.TryFindRandomPawnEntryCell(out cell, map, CellFinder.EdgeRoadChance_Animal + 0.2f);
	}

	private List<Pawn> GenerateGroup(Map map)
	{
		Random random = new Random();
		Pawn pawn = null;
		List<Pawn> list = new List<Pawn>();
		PawnKindDef pawnKindDef = PickPawnKindDef(map).RandomElement();
		int num = random.Next(1, 4);
		int num2 = (int)pawnKindDef.race.BaseMarketValue * (num / 5);
		int num3 = (int)(map.wealthWatcher.WealthTotal * 0.01f) - num2;
		for (int i = 0; i <= num; i++)
		{
			pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
			foreach (Thing item in GenerateInventory(pawnKindDef, num3 / num))
			{
				pawn.inventory.innerContainer.TryAdd(item);
			}
			list.Add(pawn);
		}
		return list;
	}

	private List<PawnKindDef> PickPawnKindDef(Map map)
	{
		List<PawnKindDef> list = new List<PawnKindDef>();
		List<PawnKindDef> allDefsListForReading = DefDatabase<PawnKindDef>.AllDefsListForReading;
		for (int i = 0; i < allDefsListForReading.Count; i++)
		{
			PawnKindDef pawnKindDef = allDefsListForReading[i];
			if (pawnKindDef.race.race.Animal && pawnKindDef.race.race.packAnimal)
			{
				float outdoorTemp = map.mapTemperature.OutdoorTemp;
				bool flag = outdoorTemp > pawnKindDef.race.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin) && outdoorTemp < pawnKindDef.race.GetStatValueAbstract(StatDefOf.ComfyTemperatureMax);
				if (!flag && Controller.Settings.makeIncidentDesperate)
				{
					flag = true;
				}
				if (flag)
				{
					list.Add(pawnKindDef);
				}
			}
		}
		return list;
	}

	private List<Thing> GenerateInventory(PawnKindDef kindDef, int maxValue)
	{
		int num = (int)(40f * kindDef.race.race.baseBodySize * 0.45f);
		ThingSetMakerParams parms = new ThingSetMakerParams
		{
			traderDef = DefDatabase<TraderKindDef>.AllDefs.RandomElementByWeight((TraderKindDef t) => t.commonality)
		};
		List<Thing> list = ThingSetMakerDefOf.TraderStock.root.Generate(parms);
		list.RemoveAll((Thing thing) => thing is Pawn || thing is MinifiedThing || thing.def.defName == "Silver");
		list.Shuffle();
		int num2 = CalculateWealth(list);
		int num3 = CalculateWeight(list);
		while (num2 > maxValue)
		{
			if (list.Count < 2)
			{
				return list;
			}
			if (list.Last().stackCount > 10)
			{
				list.Last().stackCount -= 10;
			}
			else
			{
				list.Pop();
			}
			num2 = CalculateWealth(list);
			num3 = CalculateWeight(list);
		}
		while (num3 > num)
		{
			if (list.Last().stackCount > 10)
			{
				list.Last().stackCount -= 10;
			}
			else if (list.Count > 1)
			{
				list.Pop();
			}
			else
			{
				list.Last().stackCount = 1;
			}
			num3 = CalculateWeight(list);
		}
		return list;
	}

	private int CalculateWealth(List<Thing> things)
	{
		float num = 0f;
		foreach (Thing thing in things)
		{
			num += thing.MarketValue * (float)thing.stackCount;
		}
		return (int)num;
	}

	private int CalculateWeight(List<Thing> things)
	{
		float num = 0f;
		foreach (Thing thing in things)
		{
			num += thing.def.BaseMass * (float)thing.stackCount;
		}
		return (int)num;
	}
}


