using UnityEngine;
using Verse;

namespace SK;

public class Designator_CollectClay : Designator_Collect
{
	public Designator_CollectClay()
	{
		defaultDesc = "DesignatorCollectSoftClayDesc".Translate();
		defaultLabel = "DesignatorCollectSoftClayLabel".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Designations/SoftClay");
		});
		designationDef = DesignationDefOfLocal.CollectClay;
		allowedTerrain = designationDef.GetModExtension<DesignatorExtension>().allowedTerrains;
	}
}


