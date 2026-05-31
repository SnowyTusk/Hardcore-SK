using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace SK;

public static class DebugActions
{
	[DebugAction("Mods", "LogRawMarketValue", false, false, false, false, false, 0, false, actionType = DebugActionType.Action)]
	public static void LogRawMarketValue()
	{
		List<TableDataGetter<ThingDef>> list = new List<TableDataGetter<ThingDef>>
		{
			new TableDataGetter<ThingDef>("defName", (ThingDef d) => d.defName),
			new TableDataGetter<ThingDef>("LabelCap", (ThingDef d) => d.LabelCap),
			new TableDataGetter<ThingDef>("BaseMarketValue", (ThingDef d) => d.BaseMarketValue)
		};
		DebugTables.MakeTablesDialog(DefDatabase<ThingDef>.AllDefsListForReading.Where((ThingDef x) => x.category == ThingCategory.Item), list.ToArray());
	}

	[DebugAction("Map", null, false, false, false, false, false, 0, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	public static void ClearNegativeDirt()
	{
		Map currentMap = Find.CurrentMap;
		List<Filth> list = new List<Filth>();
		foreach (IntVec3 allCell in currentMap.AllCells)
		{
			foreach (Thing thing in allCell.GetThingList(currentMap))
			{
				if (thing is Filth { thickness: <0 } filth)
				{
					list.Add(filth);
				}
			}
		}
		foreach (Filth item in list)
		{
			item.Destroy();
		}
	}
}


