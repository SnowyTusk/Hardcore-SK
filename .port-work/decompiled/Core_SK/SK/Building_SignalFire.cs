using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class Building_SignalFire : Building
{
	public bool CanUseSignalFireNow => base.Spawned;

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
	}

	private void UseAct(Pawn myPawn, ICommunicable commTarget)
	{
		Job job = JobMaker.MakeJob(JobDefOfLocal.UseSignalFire);
		job.commTarget = commTarget;
		myPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
		PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.OpeningComms, KnowledgeAmount.Total);
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn myPawn)
	{
		if (!myPawn.CanReach(this, PathEndMode.InteractionCell, Danger.Some))
		{
			FloatMenuOption item = new FloatMenuOption("CannotUseNoPath".Translate(), null);
			return new List<FloatMenuOption> { item };
		}
		if (base.Spawned && base.Map.gameConditionManager.ConditionIsActive(GameConditionDefOf.EMIField))
		{
			FloatMenuOption item2 = new FloatMenuOption("CannotUseSolarFlare".Translate(), null);
			return new List<FloatMenuOption> { item2 };
		}
		if (!myPawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking))
		{
			FloatMenuOption item3 = new FloatMenuOption("CannotUseReason".Translate("IncapableOfCapacity".Translate(PawnCapacityDefOf.Talking.label)), null);
			return new List<FloatMenuOption> { item3 };
		}
		if (!CanUseSignalFireNow)
		{
			FloatMenuOption item4 = new FloatMenuOption("CannotUseNow".Translate(), null);
			return new List<FloatMenuOption> { item4 };
		}
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		foreach (ICommunicable commTarget in Find.FactionManager.AllFactionsInViewOrder.Cast<ICommunicable>())
		{
			ICommunicable localCommTarget = commTarget;
			string text = "CallOnRadio".Translate(localCommTarget.GetCallLabel());
			if (localCommTarget is Faction faction)
			{
				if (faction.IsPlayer)
				{
					continue;
				}
				if (!LeaderIsAvailableToTalk(faction))
				{
					string text2 = ((faction.leader == null) ? ((string)"LeaderUnavailableNoLeader".Translate()) : ((string)"LeaderUnavailable".Translate(faction.leader.LabelShort)));
					list.Add(new FloatMenuOption(text + " (" + text2 + ")", null));
					continue;
				}
			}
			Action action = delegate
			{
				if (commTarget is TradeShip && !Building_OrbitalTradeBeacon.AllPowered(base.Map).Any())
				{
					Messages.Message("MessageNeedBeaconToTradeWithShip".Translate(), this, MessageTypeDefOf.RejectInput);
				}
				else
				{
					Job job = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("UseSignalFire"), this);
					job.commTarget = localCommTarget;
					myPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					PlayerKnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.OpeningComms, KnowledgeAmount.Total);
				}
			};
			list.Add(FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(text, action, MenuOptionPriority.InitiateSocial), myPawn, this));
		}
		return list;
	}

	public static bool LeaderIsAvailableToTalk(Faction fac)
	{
		if (fac.leader != null)
		{
			if (fac.leader.Spawned)
			{
				if (!fac.leader.Downed && !fac.leader.IsPrisoner && !fac.leader.IsSlave && fac.leader.Awake())
				{
					return !fac.leader.InMentalState;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}


