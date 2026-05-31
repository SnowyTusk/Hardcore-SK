using RimWorld;
using Verse;

namespace SK;

[DefOf]
public static class WorkTypeDefOfLocal
{
	public static WorkTypeDef Research;

	public static WorkTypeDef Cleaning;

	public static WorkTypeDef Hauling;

	public static WorkTypeDef PlantCutting;

	static WorkTypeDefOfLocal()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(WorkTypeDefOfLocal));
	}
}


