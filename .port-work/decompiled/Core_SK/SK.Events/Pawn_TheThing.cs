using System;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK.Events;

internal class Pawn_TheThing : Pawn
{
	private int updateStatusEveryXTicks = 45;

	private int ticksSinceStatusUpdate;

	private int ticksToNextRepair;

	private const int TicksBetweenRepairs = 70;

	public Pawn_TheThing()
	{
		Init();
	}

	private void Init()
	{
		pather = new Pawn_PathFollower(this);
		stances = new Pawn_StanceTracker(this);
		jobs = new Pawn_JobTracker(this);
		filth = new Pawn_FilthTracker(this);
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	protected override void Tick()
	{
		if (Find.TickManager.TicksGame % 250 == 0)
		{
			TickRare();
		}
		if (!base.Spawned || !base.Position.InBounds(Find.CurrentMap))
		{
			return;
		}
		mindState.mentalStateHandler.neverFleeIndividual = true;
		if (!stances.FullBodyBusy)
		{
			try
			{
				pather.PatherTick();
			}
			catch (Exception)
			{
			}
		}
		stances.StanceTrackerTick();
		if (equipment != null)
		{
			equipment.EquipmentTrackerTick();
		}
		if (apparel != null)
		{
			apparel.ApparelTrackerTickRare();
		}
		if (jobs != null)
		{
			jobs.JobTrackerTick();
		}
		if (health.hediffSet.HasTendableHediff())
		{
			TickHeal(allowMiracles: true);
		}
		if (!base.Dead || !base.Downed)
		{
			ticksSinceStatusUpdate++;
			if (ticksSinceStatusUpdate >= updateStatusEveryXTicks)
			{
				FilthMaker.TryMakeFilth(CellFinder.RandomClosewalkCellNear(base.Position, base.Map, 1), filthDef: ThingDefOf.Filth_Blood, map: base.Map);
				ticksSinceStatusUpdate = 0;
			}
		}
		if (base.Downed)
		{
			FilthMaker.TryMakeFilth(CellFinder.RandomClosewalkCellNear(base.Position, base.Map, 2), filthDef: ThingDefOf.Filth_Blood, map: base.Map, count: 3);
			HealthUtility.DamageUntilDead(this);
		}
		base.Drawer.ProcessPostTickVisuals(10);
	}

	private void TickHeal(bool allowMiracles)
	{
		if (ticksToNextRepair-- > 0)
		{
			return;
		}
		ticksToNextRepair = 70;
		if (allowMiracles && def.repairEffect != null)
		{
			def.repairEffect.Spawn();
		}
		Hediff[] hediffs = GetHediffs(allowMiracles);
		if (hediffs.Length == 0)
		{
			return;
		}
		Hediff hediff = hediffs.RandomElement();
		_ = hediff.Severity;
		if (hediff.TendableNow())
		{
			SK_Utility.HealHediff(this, hediff, 1);
			if (allowMiracles && Rand.Value < 0.05f)
			{
				health.RemoveHediff(hediff);
			}
			else
			{
				SK_Utility.HealHediff(this, hediff, 1);
			}
		}
	}

	private Hediff[] GetHediffs(bool allowMiracles)
	{
		if (!allowMiracles)
		{
			return health.hediffSet.hediffs.Where((Hediff h) => h is Hediff_Injury).ToArray();
		}
		return health.hediffSet.hediffs.Where((Hediff h) => !(h is Hediff_AddedPart)).ToArray();
	}
}


