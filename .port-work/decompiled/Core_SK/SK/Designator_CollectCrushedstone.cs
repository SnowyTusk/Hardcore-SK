using UnityEngine;
using Verse;

namespace SK;

public class Designator_CollectCrushedstone : Designator_Collect
{
	public Designator_CollectCrushedstone()
	{
		defaultLabel = "DesignatorCollectCrushedstoneLabel".Translate();
		defaultDesc = "DesignatorCollectCrushedstoneDesc".Translate();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			icon = ContentFinder<Texture2D>.Get("UI/Designations/CrushedStone");
		});
		designationDef = DesignationDefOfLocal.CollectCrushedstone;
		allowedTerrain = designationDef.GetModExtension<DesignatorExtension>().allowedTerrains;
	}
}


