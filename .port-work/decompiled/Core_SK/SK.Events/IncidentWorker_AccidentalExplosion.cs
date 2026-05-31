using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class IncidentWorker_AccidentalExplosion : IncidentWorker
{
	protected override bool TryExecuteWorker(IncidentParms parms)
	{
		Map map = (Map)parms.target;
		List<Building> list = (from Building g in map.listerBuildings.allBuildingsColonist
			where g.def.HasModExtension<AccidentalExplosionExtension>()
			select g).ToList();
		if (list.Count != 0)
		{
			Building building = list.RandomElement();
			int num = (int)Math.Round((decimal)(building.def.size.x * building.def.size.z / 4), 1);
			GenExplosion.DoExplosion(building.Position, building.Map, (float)num, DamageDefOf.Flame, (Thing)null, -1, -1f, (SoundDef)null, (ThingDef)null, (ThingDef)null, (Thing)null, (ThingDef)null, 0f, 1, (GasType?)null, (float?)null, 255, false, (ThingDef)null, 0f, 1, 0f, false, (float?)null, (List<Thing>)null, (FloatRange?)null, true, 1f, 0f, true, (ThingDef)null, 1f, (SimpleCurve)null, (List<IntVec3>)null);
			if (!building.FlammableNow)
			{
				int num2 = building.MaxHitPoints / 6;
				building.TakeDamage(new DamageInfo(DamageDefOf.Bomb, (float)num2, -1f, -1f, (Thing)null, (BodyPartRecord)null, (ThingDef)null, DamageInfo.SourceCategory.ThingOrUnknown, (Thing)null, true, true, QualityCategory.Normal, true));
			}
			Messages.Message("DescAE".Translate(), MessageTypeDefOf.ThreatBig);
			Find.TickManager.slower.SignalForceNormalSpeedShort();
			Find.LetterStack.ReceiveLetter("LabelAE".Translate(), "DescAE".Translate(), LetterDefOf.NegativeEvent, building);
			return true;
		}
		IncidentDef shortCircuit = IncidentDefOfLocal.ShortCircuit;
		IncidentParms parms2 = new IncidentParms
		{
			target = map,
			forced = true
		};
		shortCircuit.Worker.TryExecute(parms2);
		return false;
	}
}


