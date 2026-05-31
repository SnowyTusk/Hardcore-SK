using Verse;

namespace SK;

internal class MapComponent_FishingZone : MapComponent
{
	public const int updatePeriodInTicks = 250;

	public MapComponent_FishingZone(Map map)
		: base(map)
	{
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		foreach (Zone allZone in map.zoneManager.AllZones)
		{
			if (allZone is Zone_Fishing)
			{
				Zone_Fishing zone_Fishing = allZone as Zone_Fishing;
				if (Find.TickManager.TicksGame >= zone_Fishing.nextUpdateTick)
				{
					zone_Fishing.nextUpdateTick = Find.TickManager.TicksGame + 250;
					zone_Fishing.UpdateZone();
				}
			}
		}
	}
}


