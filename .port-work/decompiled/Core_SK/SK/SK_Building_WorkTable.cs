using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK;

public class SK_Building_WorkTable : Building_WorkTableGraphicOn
{
	public CompWorktableExtended compWorktableExtended;

	public CompFueled compFueled;

	public CompFlickable compFlickable;

	public List<IntVec3> allowedCells = new List<IntVec3>();

	public new IEnumerable<IntVec3> IngredientStackCells
	{
		get
		{
			CompWorktableExtended obj = this.TryGetComp<CompWorktableExtended>();
			if (obj == null || !obj.Properties.ingridientCells.NullOrEmpty())
			{
				return GenAdj.CellsOccupiedBy(this);
			}
			return allowedCells;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		compWorktableExtended = this.TryGetComp<CompWorktableExtended>();
		compFueled = this.TryGetComp<CompFueled>();
		compFlickable = this.TryGetComp<CompFlickable>();
		CompWorktableExtended obj = compWorktableExtended;
		if (obj == null || obj.Properties.ingridientCells.NullOrEmpty())
		{
			return;
		}
		foreach (IntVec3 ingridientCell in compWorktableExtended.Properties.ingridientCells)
		{
			if (IngredientStackCells.Contains(base.Position + ingridientCell))
			{
				allowedCells.Add(base.Position + ingridientCell);
			}
		}
	}
}


