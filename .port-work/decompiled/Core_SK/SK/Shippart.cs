using System.Collections.Generic;
using Verse;

namespace SK;

public class Shippart : Building
{
	public List<IntVec3> damagedCells = new List<IntVec3>();

	public float SmokeIntervalEveryXTicks = 30f;

	private float ticksSmokeInterval;

	private int burnticks = Rand.Range(200000, 450000);

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			if (Rand.Value < 0.5f)
			{
				damagedCells.Add(item);
			}
			item.ToVector3ShiftedWithAltitude(AltitudeLayer.Terrain);
		}
	}

	protected override void Tick()
	{
		if (burnticks <= 0)
		{
			return;
		}
		ticksSmokeInterval += 1f;
		if (!(ticksSmokeInterval >= SmokeIntervalEveryXTicks))
		{
			return;
		}
		float size = Rand.Range(0.1f, 0.4f);
		foreach (IntVec3 damagedCell in damagedCells)
		{
			SK_Motes.ThrowSmokeBlack(damagedCell.ToVector3(), size, base.Map, 100);
		}
		ticksSmokeInterval = 0f;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref damagedCells, "damagedCells", LookMode.Value);
	}
}


