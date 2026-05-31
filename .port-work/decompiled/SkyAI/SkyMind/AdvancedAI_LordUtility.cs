using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_LordUtility
{
	public static List<Type> EndAssaultColonyLordToils = new List<Type>
	{
		typeof(LordToil_ExitMap),
		typeof(LordToil_KidnapCover),
		typeof(LordToil_StealCover)
	};

	public static List<Lord> RaidLords(RaidData raidData)
	{
		List<Lord> list = new List<Lord>();
		if (raidData != null && !raidData.raidPawns.NullOrEmpty())
		{
			foreach (Pawn raidPawn in raidData.raidPawns)
			{
				if (raidPawn != null && raidPawn.Spawned)
				{
					Lord lord = raidPawn.GetLord();
					if (lord != null && !list.Contains(lord))
					{
						list.Add(lord);
					}
				}
			}
		}
		return list;
	}

	public static bool InStageAttack(Pawn pawn, Lord lord)
	{
		CompGuardRole comp = pawn.GetComp<CompGuardRole>();
		if (comp != null)
		{
			Pawn escortee = comp.escortee;
			if (escortee != null)
			{
				Lord lord2 = escortee.GetLord();
				if (lord2 != null)
				{
					if (lord2.LordJob is LordJob_StageAttack && lord2.CurLordToil != null)
					{
						return lord2.CurLordToil is LordToil_Stage;
					}
					return false;
				}
			}
		}
		else if (lord != null)
		{
			if (lord.LordJob is LordJob_StageAttack && lord.CurLordToil != null)
			{
				return lord.CurLordToil is LordToil_Stage;
			}
			return false;
		}
		return false;
	}

	public static void RemovePawnFromCurrentLord(Pawn pawn)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			lord.ownedPawns.Remove(pawn);
			if (pawn.mindState != null)
			{
				pawn.mindState.duty = null;
			}
			pawn.Map.attackTargetsCache.UpdateTarget(pawn);
		}
	}

	public static void PawnAddPanicFleeOrExitLordToil(Pawn pawn, LocomotionUrgency locomotion, bool usePanicFlee)
	{
		Lord lord = pawn.GetLord();
		if (lord == null)
		{
			return;
		}
		if (!usePanicFlee || (lord.faction != null && !lord.faction.def.autoFlee))
		{
			LordToil lordToil = lord.Graph.lordToils.Where((LordToil st) => st is LordToil_ExitMap).FirstOrDefault();
			if (lordToil != null)
			{
				lordToil.lord = lord;
				lord.GotoToil(lordToil);
				pawn.Map.attackTargetsCache.UpdateTarget(pawn);
				if (pawn.jobs != null && pawn.jobs.curJob != null)
				{
					pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				}
				return;
			}
			LordToil lordToil2 = new LordToil_ExitMap(locomotion, canDig: false, interruptCurrentJob: true);
			lordToil2.lord = lord;
			lord.Graph.lordToils.Add(lordToil2);
			lord.GotoToil(lordToil2);
			pawn.Map.attackTargetsCache.UpdateTarget(pawn);
			if (pawn.jobs != null && pawn.jobs.curJob != null)
			{
				pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			}
		}
		else
		{
			if (lord.faction == null || !lord.faction.def.autoFlee)
			{
				return;
			}
			LordToil lordToil3 = lord.Graph.lordToils.FirstOrDefault((LordToil st) => st is LordToil_PanicFlee);
			if (lordToil3 != null)
			{
				lordToil3.lord = lord;
				lord.Graph.lordToils.Add(lordToil3);
				lord.GotoToil(lordToil3);
				pawn.Map.attackTargetsCache.UpdateTarget(pawn);
				if (pawn.jobs != null && pawn.jobs.curJob != null)
				{
					pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
				}
			}
		}
	}

	public static void PawnAddExitLord(Pawn pawn, bool panicFlee)
	{
		if (!pawn.Faction.IsPlayer)
		{
			if (!panicFlee || (pawn.Faction != null && !pawn.Faction.def.autoFlee))
			{
				PawnAddExitMapBestLord(pawn);
			}
			else
			{
				PawnAddExitPanicFleeLord(pawn);
			}
		}
	}

	public static void PawnAddExitPanicFleeLord(Pawn pawn)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			if (lord.LordJob is LordJob_ExitMapPanicFlee)
			{
				return;
			}
			RemovePawnFromCurrentLord(pawn);
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			List<Lord> list = RaidLords(raidData);
			if (!list.NullOrEmpty())
			{
				foreach (Lord item in list)
				{
					if (item.LordJob is LordJob_ExitMapPanicFlee)
					{
						item.AddPawn(pawn);
						pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapRandom);
						if (pawn.mindState != null && pawn.mindState.mentalStateHandler.CurStateDef != MentalStateDefOf.PanicFlee)
						{
							pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee);
						}
						return;
					}
				}
			}
		}
		IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
		if (!enumerable.EnumerableNullOrEmpty())
		{
			foreach (Pawn item2 in enumerable)
			{
				Lord lord2 = item2.GetLord();
				if (lord2 != null && lord2.LordJob is LordJob_ExitMapPanicFlee)
				{
					lord2.AddPawn(pawn);
					pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapRandom);
					if (pawn.mindState != null && pawn.mindState.mentalStateHandler.CurStateDef != MentalStateDefOf.PanicFlee)
					{
						pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee);
					}
					return;
				}
			}
		}
		LordJob_ExitMapPanicFlee lordJob = new LordJob_ExitMapPanicFlee();
		LordMaker.MakeNewLord(pawn.Faction, lordJob, pawn.Map, new List<Pawn> { pawn });
		pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapRandom);
		if (pawn.mindState != null && pawn.mindState.mentalStateHandler.CurStateDef != MentalStateDefOf.PanicFlee)
		{
			pawn.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.PanicFlee);
		}
	}

	public static void PawnAddExitMapBestLord(Pawn pawn)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			if (lord.LordJob is LordJob_ExitMapBest)
			{
				return;
			}
			RemovePawnFromCurrentLord(pawn);
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			List<Lord> list = RaidLords(raidData);
			if (!list.NullOrEmpty())
			{
				foreach (Lord item in list)
				{
					if (item.LordJob is LordJob_ExitMapBest)
					{
						item.AddPawn(pawn);
						pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapBest);
						return;
					}
				}
			}
		}
		IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
		if (!enumerable.EnumerableNullOrEmpty())
		{
			foreach (Pawn item2 in enumerable)
			{
				Lord lord2 = item2.GetLord();
				if (lord2 != null && lord2.LordJob is LordJob_ExitMapBest)
				{
					lord2.AddPawn(pawn);
					pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapBest);
					return;
				}
			}
		}
		LordJob_ExitMapBest lordJob = new LordJob_ExitMapBest(SkyAiCore.Settings.boostEnemyDashSpeed ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog);
		LordMaker.MakeNewLord(pawn.Faction, lordJob, pawn.Map, new List<Pawn> { pawn });
		pawn.mindState.duty = new PawnDuty(DutyDefOf.ExitMapBest);
	}

	public static void PawnAddAssaultColonyLord(Pawn pawn)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			if (lord.LordJob is LordJob_AssaultColony)
			{
				return;
			}
			RemovePawnFromCurrentLord(pawn);
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			List<Lord> list = RaidLords(raidData);
			if (!list.NullOrEmpty())
			{
				foreach (Lord item in list)
				{
					if (item.LordJob is LordJob_AssaultColony)
					{
						item.AddPawn(pawn);
						pawn.mindState.duty = new PawnDuty(DutyDefOf.AssaultColony);
						return;
					}
				}
			}
		}
		IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
		if (!enumerable.EnumerableNullOrEmpty())
		{
			foreach (Pawn item2 in enumerable)
			{
				Lord lord2 = item2.GetLord();
				if (lord2 != null && lord2.LordJob is LordJob_AssaultColony)
				{
					lord2.AddPawn(pawn);
					pawn.mindState.duty = new PawnDuty(DutyDefOf.AssaultColony);
					return;
				}
			}
		}
		LordJob_AssaultColony lordJob = new LordJob_AssaultColony(pawn.Faction, canKidnap: true, canTimeoutOrFlee: true, sappers: true);
		LordMaker.MakeNewLord(pawn.Faction, lordJob, pawn.Map, new List<Pawn> { pawn });
		pawn.mindState.duty = new PawnDuty(DutyDefOf.AssaultColony);
	}

	public static void PawnAddBodyGuardLord(Pawn pawn, Pawn escortee, bool checkLordOnMap)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			if (lord.LordJob is LordJob_Bodyguard)
			{
				return;
			}
			RemovePawnFromCurrentLord(pawn);
		}
		RaidData raidData = AdvancedAI.PawnRaidData(pawn);
		if (raidData != null)
		{
			List<Lord> list = RaidLords(raidData);
			if (!list.NullOrEmpty())
			{
				foreach (Lord item in list)
				{
					if (item.LordJob is LordJob_Bodyguard)
					{
						item.AddPawn(pawn);
						return;
					}
				}
			}
		}
		if (checkLordOnMap)
		{
			IEnumerable<Pawn> enumerable = AdvancedAI.PawnsOfFactionOnMap(pawn);
			if (!enumerable.EnumerableNullOrEmpty())
			{
				foreach (Pawn item2 in enumerable)
				{
					Lord lord2 = item2.GetLord();
					if (lord2 != null && lord2.LordJob is LordJob_Bodyguard)
					{
						lord2.AddPawn(pawn);
						return;
					}
				}
			}
		}
		LordJob_Bodyguard lordJob = new LordJob_Bodyguard(pawn, escortee);
		LordMaker.MakeNewLord(pawn.Faction, lordJob, pawn.Map, new List<Pawn> { pawn });
	}

	public static void PawnAddDefendLordToil(Pawn pawn, IntVec3 loc, float radius)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			LordToil lordToil = lord.Graph.lordToils.FirstOrDefault((LordToil st) => st is LordToil_DefendPoint && st.FlagLoc == loc);
			if (lordToil != null)
			{
				lordToil.lord = lord;
				lord.GotoToil(lordToil);
			}
			else
			{
				LordToil lordToil2 = new LordToil_DefendPoint(loc, radius);
				lordToil2.lord = lord;
				lord.Graph.lordToils.Add(lordToil2);
				lord.GotoToil(lordToil2);
			}
			pawn.Map.attackTargetsCache.UpdateTarget(pawn);
			if (pawn.jobs != null && pawn.jobs.curJob != null)
			{
				pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			}
		}
	}

	public static void PawnRemoveDefendLordToil(Pawn pawn, LordToil previousLordToil)
	{
		bool flag = false;
		if (previousLordToil == null)
		{
			return;
		}
		Lord lord = pawn.GetLord();
		if (lord == null)
		{
			return;
		}
		LordToil lordToil = lord.Graph.lordToils.FirstOrDefault((LordToil st) => st is LordToil_DefendPoint);
		if (lordToil != null)
		{
			lord.Graph.lordToils.Remove(lordToil);
			flag = true;
		}
		LordToil lordToil2 = lord.Graph.lordToils.Where((LordToil st) => st == previousLordToil).FirstOrDefault();
		if (lordToil2 != null)
		{
			lordToil2.lord = lord;
			lord.GotoToil(lordToil2);
		}
		if (!flag)
		{
			return;
		}
		foreach (Pawn ownedPawn in lord.ownedPawns)
		{
			ownedPawn.Map.attackTargetsCache.UpdateTarget(ownedPawn);
			ownedPawn.jobs.StopAll();
			ownedPawn.jobs.ClearQueuedJobs();
		}
	}

	public static void AddLordToil(Pawn pawnGetter, LordToil lordToilGetter)
	{
		if (lordToilGetter == null)
		{
			return;
		}
		Lord lord = pawnGetter.GetLord();
		if (lord == null)
		{
			return;
		}
		LordToil lordToil = lord.Graph.lordToils.FirstOrDefault((LordToil newToil) => newToil.GetType() == lordToilGetter.GetType());
		if (lordToil == null)
		{
			return;
		}
		lordToil.lord = lord;
		lord.Graph.lordToils.Add(lordToil);
		lord.GotoToil(lordToil);
		int num = lord.ownedPawns.Count - 1;
		while (num >= 0 && !lord.ownedPawns.NullOrEmpty())
		{
			Pawn pawn = lord.ownedPawns[num];
			pawn.Map.attackTargetsCache.UpdateTarget(pawn);
			if (pawn != null && pawn.jobs != null && pawnGetter.jobs.curJob != null)
			{
				pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
			}
			num--;
		}
	}
}

