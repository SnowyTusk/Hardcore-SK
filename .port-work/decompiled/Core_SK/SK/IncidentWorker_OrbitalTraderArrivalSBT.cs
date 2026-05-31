using System;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class IncidentWorker_OrbitalTraderArrivalSBT : IncidentWorker
{
	private const int MaxShips = 5;

	protected override bool CanFireNowSub(IncidentParms parms)
	{
		if (!base.CanFireNowSub(parms))
		{
			return false;
		}
		return ((Map)parms.target).passingShipManager.passingShips.Count < 5;
	}

	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		if (map.passingShipManager.passingShips.Count >= 5)
		{
			return false;
		}
		if (DefDatabase<TraderKindDef>.AllDefs.Where((TraderKindDef x) => CanSpawn(map, x)).TryRandomElementByWeight((TraderKindDef traderDef) => traderDef.CalculatedCommonality, out parms.traderKind))
		{
			TradeShip tradeShip = new TradeShip(parms.traderKind, GetFaction(parms.traderKind));
			if (map.listerBuildings.allBuildingsColonist.Any((Building b) => b.def.IsCommsConsole && b.TryGetComp<CompPowerTrader>() != null && b.GetComp<CompPowerTrader>().PowerOn))
			{
				Find.LetterStack.ReceiveLetter(tradeShip.def.LabelCap, "TraderArrival".Translate(tradeShip.name, tradeShip.def.label, (tradeShip.Faction == null) ? "TraderArrivalNoFaction".Translate() : "TraderArrivalFromFaction".Translate(tradeShip.Faction.Named("FACTION"))), LetterDefOf.PositiveEvent);
			}
			map.passingShipManager.AddShip(tradeShip);
			tradeShip.GenerateThings();
			return true;
		}
		throw new InvalidOperationException();
	}

	private Faction GetFaction(TraderKindDef trader)
	{
		if (trader.faction == null)
		{
			return null;
		}
		if (Find.FactionManager.AllFactions.Where((Faction f) => f.def == trader.faction).TryRandomElement(out var result))
		{
			return result;
		}
		return null;
	}

	private bool CanSpawn(Map map, TraderKindDef trader)
	{
		if (!trader.orbital || trader.defName == "Orbital_Rimatomics")
		{
			return false;
		}
		if (trader.faction == null)
		{
			return true;
		}
		Faction faction = GetFaction(trader);
		if (faction == null)
		{
			return false;
		}
		foreach (Pawn freeColonist in map.mapPawns.FreeColonists)
		{
			if (freeColonist.CanTradeWith(faction, trader).Accepted)
			{
				return true;
			}
		}
		return false;
	}
}


