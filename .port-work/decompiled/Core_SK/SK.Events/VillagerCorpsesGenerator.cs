using RimWorld;
using Verse;

namespace SK.Events;

public class VillagerCorpsesGenerator : Building
{
	protected override void Tick()
	{
		base.Tick();
		if (Find.TickManager.TicksGame == 1)
		{
			GenerateVillagerCorpses(6, PawnKindDefOfLocal.Tribal_Warrior, FactionDefOfLocal.TribeRough);
			Destroy();
		}
	}

	public void GenerateVillagerCorpses(int corpseCount, PawnKindDef corpseKindDef, FactionDef corpseFactionDef)
	{
		IntVec3 root = CellFinder.RandomClosewalkCellNear(MapGenerator.PlayerStartSpot, base.Map, 7);
		Faction faction = Find.FactionManager.FirstFactionOfDef(corpseFactionDef);
		IntVec3 spawnCell = CellFinder.RandomClosewalkCellNear(root, base.Map, 10, (IntVec3 sq) => sq.Standable(base.Map) && !base.Map.fogGrid.IsFogged(sq));
		for (int num = 0; num < corpseCount; num++)
		{
			SpawnPawnCorpse(spawnCell, base.Map, corpseKindDef, faction, 1200000f, removeEquipment: true);
		}
	}

	public static void SpawnPawnCorpse(IntVec3 spawnCell, Map map, PawnKindDef pawnKindDef, Faction faction, float rotProgressInTicks, bool removeEquipment = false)
	{
		Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, faction);
		HealthUtility.DamageUntilDead(pawn);
		Corpse obj = pawn.ParentHolder as Corpse;
		CompRottable compRottable = obj.TryGetComp<CompRottable>();
		if (compRottable != null)
		{
			compRottable.RotProgress = rotProgressInTicks;
		}
		GenSpawn.Spawn(obj, spawnCell, map);
		if (removeEquipment)
		{
			pawn.equipment.DestroyAllEquipment();
			pawn.inventory.DestroyAll();
		}
	}
}


