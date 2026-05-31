using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace SK;

public class ComponentFixerChecker : MapComponent
{
	public ComponentFixerChecker(Map map)
		: base(map)
	{
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame < 1500 && Find.TickManager.TicksGame % 1250 == 0)
		{
			List<Pawn> list = (from Pawn p in map.mapPawns.AllPawnsSpawned
				where p?.Faction?.def == FactionDefOf.Mechanoid && p.Spawned && p.Position.Standable(map) && !p.Position.Fogged(map)
				select p).ToList();
			if (list != null && list.Count > 0)
			{
				for (int num = 0; num < list.Count; num++)
				{
					Pawn pawn = list[num];
					Log.Message("HSK Map generation checker. Removed excess mechanoid pawn: " + pawn.ToString());
					list[num].Destroy();
				}
			}
		}
		if (Find.TickManager.TicksGame % 600 == 0)
		{
			List<Settlement> list2 = Find.WorldObjects?.Settlements;
			if (!list2.NullOrEmpty())
			{
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					if (list2[num2].Faction == null)
					{
						list2[num2].Destroy();
						Log.Message($"Destroyed: {list2[num2]} bcs of null faction");
					}
				}
			}
		}
		if (Find.TickManager.TicksGame % 3000 != 0)
		{
			return;
		}
		List<Thing> list3 = (from Thing g in map.listerThings.AllThings
			where (g.def == ThingDefOfLocal.MiningHelmetGlower || g.def == ThingDefOfLocal.VGlower) && !map.thingGrid.CellContains(g.Position, ThingCategory.Pawn)
			select g).ToList();
		if (list3 != null && list3.Count > 0)
		{
			for (int num3 = 0; num3 < list3.Count(); num3++)
			{
				list3[num3].Destroy();
			}
		}
	}
}


