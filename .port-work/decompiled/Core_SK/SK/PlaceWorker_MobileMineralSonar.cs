using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace SK;

public class PlaceWorker_MobileMineralSonar : PlaceWorker
{
	public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
	{
		IEnumerable<Building> enumerable = map.listerBuildings.AllBuildingsColonistOfDef(ThingDefOfLocal.MobileMineralSonar);
		if (enumerable != null)
		{
			foreach (Building item in enumerable)
			{
				(item as Building_MobileMineralSonar).DrawMaxScanRange();
			}
		}
		ResearchProjectDef researchMobileMineralSonarEnhancedScan = ResearchProjectDefOfLocal.ResearchMobileMineralSonarEnhancedScan;
		if (Find.ResearchManager.GetProgress(researchMobileMineralSonarEnhancedScan) >= researchMobileMineralSonarEnhancedScan.CostApparent)
		{
			Material material = MaterialPool.MatFrom("Effects/ScanRange30");
			Vector3 s = new Vector3(60f, 1f, 60f);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(loc.ToVector3Shifted() + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), s);
			Graphics.DrawMesh(MeshPool.plane10, matrix, material, 0);
		}
		else
		{
			Material material2 = MaterialPool.MatFrom("Effects/ScanRange50");
			Vector3 s2 = new Vector3(100f, 1f, 100f);
			Matrix4x4 matrix2 = default(Matrix4x4);
			matrix2.SetTRS(loc.ToVector3Shifted() + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), s2);
			Graphics.DrawMesh(MeshPool.plane10, matrix2, material2, 0);
		}
		return true;
	}
}


