using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace SK.Events;

public class GameCondition_PowerBeamStrike : GameCondition
{
	private static readonly IntRange TicksBetweenStrikes = new IntRange(500, 1000);

	private int nextPowerBeamStrike;

	private float startdelay;

	public Faction enemyfaction;

	public List<Map> mapRecord = new List<Map>();

	public override void Init()
	{
		base.Init();
		startdelay = 1500f;
		foreach (Map affectedMap in base.AffectedMaps)
		{
			Building building = (from Building g in affectedMap.listerBuildings.allBuildingsColonist
				where g.TryGetComp<CompShield>() != null && g.TryGetComp<CompPowerTrader>() != null && g.TryGetComp<CompPowerTrader>().PowerOn && !g.IsBrokenDown()
				select g).FirstOrDefault();
			if (building != null)
			{
				Messages.Message("OrbitalShieldBlockPowerBeam".Translate(), building, MessageTypeDefOf.PositiveEvent);
			}
			else
			{
				mapRecord.Add(affectedMap);
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref enemyfaction, "enemyfaction");
		Scribe_Values.Look(ref startdelay, "startdelay", 1500f);
	}

	public override void GameConditionTick()
	{
		startdelay -= 1f;
		if (!(startdelay <= 0f) || mapRecord == null || mapRecord.Count <= 0)
		{
			return;
		}
		if (Find.TickManager.TicksGame > nextPowerBeamStrike)
		{
			foreach (Map item in mapRecord)
			{
				IntVec3 invalid = IntVec3.Invalid;
				invalid = OrbitalStrikeHelper.TargetFinder(item, enemyfaction);
				if (invalid.IsValid)
				{
					SK_Utility.PowerBeamStrike(null, item, invalid, Rand.Range(400, 600));
				}
			}
		}
		nextPowerBeamStrike = Find.TickManager.TicksGame + TicksBetweenStrikes.RandomInRange;
	}

	public override void End()
	{
		foreach (Map item in mapRecord)
		{
			item.weatherDecider.DisableRainFor(30000);
		}
		base.End();
	}
}


