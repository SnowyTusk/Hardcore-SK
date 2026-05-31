using RimWorld;
using Verse;
using Verse.AI.Group;

namespace SkyMind;

public class LordJob_ExitMapPanicFlee : LordJob
{
	public LordJob_ExitMapPanicFlee()
	{
		RemoveBlueprints();
	}

	public void RemoveBlueprints()
	{
		if (lord == null || lord.ownedBuildings == null || lord.faction == null || lord.ownedBuildings.Find((Building b) => b.def.IsBlueprint && b.Faction == lord.faction && !b.Destroyed) == null)
		{
			return;
		}
		foreach (Building ownedBuilding in lord.ownedBuildings)
		{
			ownedBuilding.Destroy();
		}
	}

	public override StateGraph CreateGraph()
	{
		StateGraph stateGraph = new StateGraph();
		stateGraph.AddToil(new LordToil_PanicFlee
		{
			useAvoidGrid = false
		});
		return stateGraph;
	}
}

