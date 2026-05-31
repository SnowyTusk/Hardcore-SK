using RimWorld;
using Verse;

namespace SK;

public class Alert_MFNeedsHopper : Alert
{
	public override AlertReport GetReport()
	{
		foreach (Building_HadronCollider item in Find.CurrentMap.listerBuildings.AllBuildingsColonistOfClass<Building_HadronCollider>())
		{
			bool flag = false;
			ThingDef hadronColliderFeeder = ThingDefOfLocal.HadronColliderFeeder;
			foreach (IntVec3 item2 in GenAdj.CellsAdjacentCardinal(item))
			{
				Thing edifice = item2.GetEdifice(Find.CurrentMap);
				if (edifice != null && edifice.def == hadronColliderFeeder)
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
		return AlertReport.Inactive;
	}

	public Alert_MFNeedsHopper()
	{
		defaultLabel = "NeedHadronColliderFeeder".Translate();
		defaultExplanation = "NeedHadronColliderFeederDesc".Translate();
	}
}


