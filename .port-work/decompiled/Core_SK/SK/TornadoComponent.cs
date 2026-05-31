using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

public class TornadoComponent : MapComponent
{
	public TornadoComponent(Map map)
		: base(map)
	{
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		if (Find.TickManager.TicksGame % 3000 != 0)
		{
			return;
		}
		float num = Mathf.FloorToInt(Mathf.Min(3f * map.windManager.WindSpeed, 12f));
		if (!((double)Rand.Value > 0.8) || !(num >= 9f))
		{
			return;
		}
		Map obj = map;
		if (obj != null && obj.mapTemperature?.OutdoorTemp >= 20f && !map.listerThings.AllThings.Where((Thing t) => t.def.category == ThingCategory.Ethereal && (t.def == ThingDefOfLocal.Tornado || t.def == ThingDefOfLocal.SandTornado)).Any())
		{
			bool num2 = map.TileInfo.rainfall <= 800f;
			IncidentDef sandTornado = IncidentDefOfLocal.SandTornado;
			IncidentDef tornado = IncidentDefOfLocal.Tornado;
			IncidentParms parms = new IncidentParms
			{
				forced = false,
				target = Find.CurrentMap
			};
			if (num2 && sandTornado.Worker.CanFireNow(parms))
			{
				sandTornado.Worker.TryExecute(parms);
			}
			if (!num2 && tornado.Worker.CanFireNow(parms))
			{
				tornado.Worker.TryExecute(parms);
			}
		}
	}
}


