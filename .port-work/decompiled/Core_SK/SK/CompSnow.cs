using Verse;

namespace SK;

public class CompSnow : ThingComp
{
	public new CompPropertiesSnow props;

	public override void CompTick()
	{
		base.CompTick();
		if (parent.Map != null && parent.IsHashIntervalTick(60))
		{
			if (parent.Position.GetTemperature(parent.Map) > props.heatSuckMinTemperature)
			{
				GenTemperature.PushHeat(parent.Position, parent.Map, 0f - props.ColdPerSecond);
			}
			AddSnowRadial(parent, parent.Position, parent.Map, props.snowRadius, props.snowDepth);
		}
	}

	public static void AddSnowRadial(ThingWithComps parent, IntVec3 center, Map map, float radius, float depth)
	{
		Room room = parent.GetRoom(RegionType.Set_Passable);
		int num = GenRadial.NumCellsInRadius(radius);
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec = center + GenRadial.RadialPattern[i];
			if (intVec.InBounds(map))
			{
				Room room2 = intVec.GetRoom(map);
				if (room2 != null && room != null && room != room2)
				{
					break;
				}
				float lengthHorizontal = (center - intVec).LengthHorizontal;
				float num2 = 1f - lengthHorizontal / radius;
				map.snowGrid.AddDepth(intVec, num2 * depth);
			}
		}
	}

	public override void Initialize(CompProperties vprops)
	{
		base.Initialize(vprops);
		props = vprops as CompPropertiesSnow;
		if (props == null)
		{
			Log.Warning("Props went horribly wrong.");
			props.snowDepth = 1f;
			props.snowRadius = 5f;
			props.heatSuckMinTemperature = -10f;
			props.ColdPerSecond = 200f;
		}
	}
}


