using System;
using Verse;

namespace SK.Events;

public class AnimalCorpsesGenerator : Building
{
	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame == 1)
		{
			GenerateAnimalCorpses();
			Destroy();
		}
	}

	public void GenerateAnimalCorpses()
	{
		int num = Rand.Range(3, 7);
		for (int i = 0; i < num; i++)
		{
			Predicate<IntVec3> validator = delegate(IntVec3 cell)
			{
				if (!cell.Standable(base.Map))
				{
					return false;
				}
				foreach (Thing item in base.Map.thingGrid.ThingsListAt(cell))
				{
					if (item is Corpse)
					{
						return false;
					}
				}
				return true;
			};
			IntVec3 result = IntVec3.Invalid;
			if (CellFinder.TryFindRandomCellNear(base.Position, base.Map, 5, validator, out result))
			{
				float value = Rand.Value;
				VillagerCorpsesGenerator.SpawnPawnCorpse(pawnKindDef: (value < 0.33f) ? PawnKindDefOfLocal.Muffalo : ((!(value < 0.66f)) ? PawnKindDefOfLocal.Deer : PawnKindDefOfLocal.Caribou), spawnCell: result, map: base.Map, faction: null, rotProgressInTicks: Rand.Range(5f, 20f) * 60000f);
			}
		}
	}
}


