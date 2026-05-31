using UnityEngine;
using Verse;

namespace SK;

public class Designator_CollectSand : Designator_Collect
{
	public Designator_CollectSand()
	{
		defaultLabel = "DesignatorCollectSandLabel".Translate();
		defaultDesc = "DesignatorCollectSandDesc".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Designations/Sand");
		});
		designationDef = DesignationDefOfLocal.CollectSand;
		allowedTerrain = designationDef.GetModExtension<DesignatorExtension>().allowedTerrains;
	}
}


