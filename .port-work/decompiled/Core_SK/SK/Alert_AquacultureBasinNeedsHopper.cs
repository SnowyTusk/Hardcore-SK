using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Alert_AquacultureBasinNeedsHopper : Alert
{
	public override AlertReport GetReport()
	{
		List<Map> maps = Find.Maps;
		for (int i = 0; i < maps.Count; i++)
		{
			foreach (Building item in maps[i].listerBuildings.AllBuildingsColonistOfDef(Util_FishIndustry.AquacultureBasinDef))
			{
				bool flag = false;
				foreach (IntVec3 item2 in GenAdj.CellsAdjacentCardinal(item))
				{
					Thing edifice = item2.GetEdifice(maps[i]);
					if (edifice != null && edifice.def == ThingDefOf.Hopper)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return AlertReport.CulpritIs(item);
				}
			}
		}
		return AlertReport.Inactive;
	}

	public Alert_AquacultureBasinNeedsHopper()
	{
		defaultLabel = "FishIndustry.NeedHopperLabel".Translate();
		defaultExplanation = "FishIndustry.NeedHopperExplanation".Translate();
	}
}


