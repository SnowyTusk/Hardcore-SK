using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.Noise;

namespace SK;

public class Building_ColdstoneBattery : Building
{
	private CompColdPusher coldpushComp;

	private CompBreakdownable breakdownableComp;

	private CompRefuelable refuelableComp;

	private ModuleBase snowNoise;

	private static List<Room> touchingRooms = new List<Room>();

	private float snowRadius;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		coldpushComp = GetComp<CompColdPusher>();
		breakdownableComp = GetComp<CompBreakdownable>();
		refuelableComp = GetComp<CompRefuelable>();
	}

	protected override void Tick()
	{
		if (breakdownableComp != null && !this.IsBrokenDown() && base.Position.GetTemperature(base.Map) > coldpushComp.Props.ColdPushMinTemperature && refuelableComp.HasFuel)
		{
			coldpushComp.SimplePush();
			refuelableComp.CompTick();
		}
		else if (refuelableComp.HasFuel && (Find.TickManager.TicksGame + this.HashOffset()) % 500 == 0)
		{
			ExpandSnow();
		}
	}

	private void ExpandSnow()
	{
		if (snowNoise == null)
		{
			snowNoise = new Perlin(0.055, 2.0, 0.5, 3, Rand.Range(0, 651431), QualityMode.Low);
		}
		if (snowRadius < 1f)
		{
			snowRadius += 1.1f;
		}
		else
		{
			snowRadius += 0.2f;
		}
		if (snowRadius > 5f)
		{
			snowRadius = 5f;
		}
		touchingRooms.Clear();
		foreach (IntVec3 item in this.OccupiedRect().ExpandedBy(1).ClipInsideMap(base.Map))
		{
			Room room = item.GetRoom(base.Map);
			if (room != null && !touchingRooms.Contains(room))
			{
				touchingRooms.Add(room);
			}
		}
		int num = GenRadial.NumCellsInRadius(snowRadius);
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec = base.Position + GenRadial.RadialPattern[i];
			if (!intVec.InBounds(base.Map))
			{
				continue;
			}
			Room room2 = intVec.GetRoom(base.Map);
			if (room2 == null)
			{
				continue;
			}
			for (int j = 0; j < touchingRooms.Count; j++)
			{
				if (touchingRooms[j] == room2)
				{
					float value = snowNoise.GetValue(intVec);
					value += 1f;
					value *= 0.5f;
					if (value < 0.1f)
					{
						value = 0.1f;
					}
					if (!(base.Map.snowGrid.GetDepth(intVec) > 0.6f))
					{
						float lengthHorizontal = (intVec - base.Position).LengthHorizontal;
						float num2 = 1f - lengthHorizontal / snowRadius;
						base.Map.snowGrid.AddDepth(intVec, num2 * 0.12f * value);
					}
					break;
				}
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref snowRadius, "snowRadius", 0f);
	}
}


