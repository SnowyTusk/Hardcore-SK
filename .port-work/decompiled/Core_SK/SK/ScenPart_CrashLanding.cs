using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class ScenPart_CrashLanding : ScenPart
{
	public override void GenerateIntoMap(Map map)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		if (Find.GameInitData == null || Find.TickManager.TicksGame > 2000)
		{
			return;
		}
		List<List<Thing>> list = new List<List<Thing>>();
		foreach (Pawn startingAndOptionalPawn in Find.GameInitData.startingAndOptionalPawns)
		{
			list.Add(new List<Thing> { startingAndOptionalPawn });
		}
		List<Thing> list2 = new List<Thing>();
		foreach (ScenPart allPart in Find.Scenario.AllParts)
		{
			list2.AddRange(allPart.PlayerStartingThings());
		}
		int num = 0;
		foreach (Thing item in list2)
		{
			if (item.def.CanHaveFaction)
			{
				item.SetFactionDirect(Faction.OfPlayer);
			}
			list[num].Add(item);
			num++;
			if (num >= list.Count)
			{
				num = 0;
			}
		}
		SkyfallerUtil.MakeShipWreckCrashingAt(MapGenerator.PlayerStartSpot, map, list);
		for (int i = 0; i < 2; i++)
		{
			Pawn singleContainedThing = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.SpaceSlaverDead, FactionUtility.DefaultFactionFrom(PawnKindDefOfLocal.SpaceSlaverDead.defaultFactionDef));
			SkyfallerUtil.MakeDropPodCrashingAt(CellFinder.RandomClosewalkCellNear(MapGenerator.PlayerStartSpot, map, 10), new ActiveTransporterInfo
			{
				SingleContainedThing = singleContainedThing
			}, map);
		}
		for (int j = 0; j < Rand.RangeInclusive(30, 40); j++)
		{
			SkyfallerUtil.MakeDebrisCrashingAt(CellFinder.RandomClosewalkCellNear(MapGenerator.PlayerStartSpot, map, 40), map);
		}
		for (int k = 0; k < 10; k++)
		{
			SkyfallerUtil.MakeMeteoriteCrashingAt(CellFinder.RandomClosewalkCellNear(MapGenerator.PlayerStartSpot, map, 20), map);
		}
	}

	public override void PostMapGenerate(Map map)
	{
		if (Find.GameInitData != null)
		{
			PawnUtility.GiveAllStartingPlayerPawnsThought(ThoughtDefOf.CrashedTogether);
		}
	}
}


