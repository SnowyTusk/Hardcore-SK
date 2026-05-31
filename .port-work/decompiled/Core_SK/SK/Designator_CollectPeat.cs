using UnityEngine;
using Verse;

namespace SK;

public class Designator_CollectPeat : Designator_Collect
{
	public Designator_CollectPeat()
	{
		defaultDesc = "DesignatorCollectPeatDesc".Translate();
		defaultLabel = "DesignatorCollectPeatLabel".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Designations/Peat");
		});
		designationDef = DesignationDefOfLocal.CollectPeat;
		allowedTerrain = designationDef.GetModExtension<DesignatorExtension>().allowedTerrains;
	}
}


