using System.Collections.Generic;
using RimWorld;
using Verse;

namespace SK;

public class Alert_AquacultureBasinNotBreeding : Alert
{
	public override AlertReport GetReport()
	{
		List<Map> maps = Find.Maps;
		for (int i = 0; i < maps.Count; i++)
		{
			foreach (Building_AquacultureBasin item in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_AquacultureBasin>())
			{
				if (item.powerComp.PowerOn && !item.IsForbidden(Faction.OfPlayer) && item.speciesDef == null && item.microFungusRemainingDurationInTicks == 0)
				{
					return AlertReport.CulpritIs(item);
				}
			}
		}
		return AlertReport.Inactive;
	}

	public Alert_AquacultureBasinNotBreeding()
	{
		defaultLabel = "FishIndustry.IdleAquacultureBasinLabel".Translate();
		defaultExplanation = "FishIndustry.IdleAquacultureBasinExplanation".Translate();
	}
}


