using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class Designator_VeinMiner : Designator_Mine
{

	public Designator_VeinMiner()
	{
		defaultLabel = "VeinMinerLabel".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Minepick");
		});
		defaultDesc = "VeinMinerDesc".Translate();
		useMouseIcon = true;
		soundDragSustain = SoundDefOf.Designate_DragStandard;
		soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
		soundSucceeded = SoundDefOf.Designate_Mine;
	}

	public override AcceptanceReport CanDesignateCell(IntVec3 c)
	{
		if (!c.InBounds(base.Map))
		{
			return false;
		}
		if (base.Map.designationManager.DesignationAt(c, DesignationDefOf.Mine) == null)
		{
			foreach (Thing item in base.Map.thingGrid.ThingsAt(c))
			{
				if (!isOre(item.def) || c.Fogged(base.Map))
				{
					return "VeinMinerReport".Translate();
				}
			}
			return AcceptanceReport.WasAccepted;
		}
		return AcceptanceReport.WasRejected;
	}

	public override void DesignateSingleCell(IntVec3 loc)
	{
		foreach (Thing item in base.Map.thingGrid.ThingsAt(loc))
		{
			if (isOre(item.def))
			{
				Designator_Mine designator_Mine = new Designator_Mine();
				List<IntVec3> veinCells = getVeinCells(loc, item.def);
				designator_Mine.DesignateMultiCell(veinCells);
			}
		}
	}

	private List<IntVec3> getVeinCells(IntVec3 at, ThingDef oreType)
	{
		List<IntVec3> list = new List<IntVec3>();
		list.Add(at);
		List<IntVec3> list2 = new List<IntVec3>();
		list2.Add(at);
		List<IntVec3> list3 = new List<IntVec3>();
		IntVec3 item = default(IntVec3);
		int num = 50;
		while (!list2.NullOrEmpty())
		{
			foreach (IntVec3 item2 in list2)
			{
				foreach (IntVec3 item3 in GenAdjFast.AdjacentCells8Way(item2))
				{
					if (num == 0)
					{
						break;
					}
					if (base.Map.thingGrid.ThingsListAt(item3).NullOrEmpty())
					{
						continue;
					}
					foreach (Thing item4 in base.Map.thingGrid.ThingsListAt(item3))
					{
						if (item4.def.Equals((object)oreType) && !list.Contains(item3))
						{
							list.Add(item3);
							list3.Add(item3);
							num--;
						}
					}
				}
				item = item2;
				if (num == 0)
				{
					break;
				}
			}
			list2.Remove(item);
			list2 = list2.Concat(list3).ToList();
			list3.Clear();
		}
		return list;
	}

	public bool isOre(ThingDef def)
	{
		if (def != null && def.building != null)
		{
			return def.building.isResourceRock;
		}
		return false;
	}
}


