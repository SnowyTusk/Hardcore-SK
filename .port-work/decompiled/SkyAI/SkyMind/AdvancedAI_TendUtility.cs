using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SkyMind;

public static class AdvancedAI_TendUtility
{
	public enum InjurySeverity
	{
		none,
		minor,
		severe,
		extreme
	}

	public static InjurySeverity injurySeverity;

	public static bool HasHediffsNeedingTend(Pawn pawn)
	{
		if (pawn.IsBurning())
		{
			return false;
		}
		if (!AdvancedAI.IsBioHumanlikeOnly(pawn))
		{
			return false;
		}
		Pawn_HealthTracker health = pawn.health;
		if (health != null && health.HasHediffsNeedingTend())
		{
			if (!pawn.Downed)
			{
				return health.hediffSet.BleedRateTotal > 0f;
			}
			return true;
		}
		return false;
	}

	public static bool TreatmentImmpossible(Pawn pawn)
	{
		return AdvancedAI.InDangerousCombat(pawn, 40f);
	}

	public static bool DoctorOnSelfTend(Pawn pawn)
	{
		if (pawn != null && pawn.CurJob != null && pawn.CurJob.targetA != null)
		{
			if (pawn.CurJob.def == JobDefOfAI.AITend)
			{
				return pawn.CurJob.targetA == pawn;
			}
			return false;
		}
		return false;
	}

	public static Pawn ClosestDoctor(Pawn pawn)
	{
		List<Pawn> list = RaidDoctors(pawn);
		if (!list.NullOrEmpty())
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} : Doctors count: {list.Count()}");
			}
			IEnumerable<Pawn> enumerable = list.Where(delegate(Pawn doc)
			{
				if (doc != pawn)
				{
					CompDoctorRole comp = doc.GetComp<CompDoctorRole>();
					if (comp != null && comp != null && (!comp.Reserved || comp.Patient == pawn) && comp.DoctorHasMedicine && !RequireTreatment(doc) && !TreatmentImmpossible(doc) && !DoctorOnSelfTend(doc) && !AdvancedAI.HasExitJob(doc))
					{
						return maxDistanceToDoctor(doc);
					}
				}
				return false;
			});
			if (!enumerable.EnumerableNullOrEmpty())
			{
				if (SkyAiCore.Settings.debugLog && list != null && !list.NullOrEmpty() && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message(string.Format("{0} : Free doctors: {1} count: {2}", pawn, GeneralExtensions.Join<Pawn>((IEnumerable<Pawn>)list, (Func<Pawn, string>)null, ", ").ToString(), list.Count()));
				}
				return enumerable.MinBy((Pawn doctor) => pawn.Position.DistanceTo(doctor.Position));
			}
		}
		return null;
		bool maxDistanceToDoctor(Pawn doc)
		{
			return doc.Position.DistanceTo(pawn.Position) <= 45f;
		}
	}

	public static Pawn InjuriedAllyPawn(Pawn pawn)
	{
		Lord lord = pawn.GetLord();
		if (lord != null)
		{
			CompDoctorRole comp = pawn.GetComp<CompDoctorRole>();
			bool flag = comp != null && comp.Patient != null;
			if (TreatmentImmpossible(pawn))
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} InjuriedAllyPawn. I'am in dangerous close combat, can't tend now.");
				}
				if (flag)
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} InjuriedAllyPawn. Patient goes to null.");
					}
					comp.patient = null;
				}
				return null;
			}
			if (flag)
			{
				if (!TreatmentImmpossible(comp.Patient) && AdvancedAI.IsActivePawn(comp.Patient))
				{
					if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
					{
						Log.Message($"{pawn} {pawn.Position} InjuriedAllyPawn. Selected injuired pawn: {comp.Patient}");
					}
					return comp.Patient;
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: InjuriedAllyPawn. Selected {comp.Patient} is injuried, but is in dangerous close combat, can't tend now. Patient goes to null.");
				}
				comp.patient = null;
			}
			IEnumerable<Pawn> enumerable = from p in lord.ownedPawns
				where p != null && RequireTreatment(p) && canHealPlayerPawn(p) && canHealEnemyFactionPawn(p) && AdvancedAI.IsActivePawn(p) && !AdvancedAI.HasExitJob(p)
				where !AdvancedAI.InDangerousCellList(pawn, p.Position) && !TreatmentImmpossible(p)
				select p;
			if (!enumerable.EnumerableNullOrEmpty())
			{
				Pawn pawn2 = enumerable.MinBy((Pawn closest) => pawn.Position.DistanceTo(closest.Position));
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} InjuriedAllyPawn. Found closest injuried pawn: {pawn2} on {pawn2.Position}");
				}
				return pawn2;
			}
		}
		return null;
		bool canHealEnemyFactionPawn(Pawn p)
		{
			if (!SkyAiCore.Settings.allyDoctorCanHealPlayerEnemyFactions)
			{
				if (pawn.Faction.HostileTo(Faction.OfPlayer))
				{
					return true;
				}
				return !p.Faction.HostileTo(Faction.OfPlayer);
			}
			return true;
		}
		static bool canHealPlayerPawn(Pawn p)
		{
			if (!SkyAiCore.Settings.allyDoctorCanHealPlayerPawns)
			{
				return p.Faction != Faction.OfPlayer;
			}
			return true;
		}
	}

	public static Pawn IncapableAllyPawn(Pawn pawn)
	{
		if (pawn.GetLord() != null)
		{
			if (TreatmentImmpossible(pawn))
			{
				CompDoctorRole comp = pawn.GetComp<CompDoctorRole>();
				if (comp != null && comp.Patient != null)
				{
					comp.patient = null;
				}
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} IncapableAllyPawn. I'am in dangerous close combat, can't tend now. Patient goes to null.");
				}
				return null;
			}
			IEnumerable<Pawn> enumerable = from c in GenRadial.RadialCellsAround(pawn.Position, SkyAiCore.Settings.downedAlliesScanRange, useCenter: true)
				where c.InBounds(pawn.Map)
				select c.GetFirstPawn(pawn.Map) into p
				where p != null && p.Downed && p.Faction != null && canHealPlayerPawn(p) && canHealEnemyFactionPawn(p) && !pawn.HostileTo(p) && (RequireTreatment(p) || (!RequireTreatment(p) && RequireConsciousnessBuff(pawn, p)))
				where !AdvancedAI.InDangerousCellList(pawn, p.Position) && !TreatmentImmpossible(p)
				select p;
			if (!enumerable.EnumerableNullOrEmpty())
			{
				Pawn pawn2 = enumerable.MinBy((Pawn closest) => pawn.Position.DistanceTo(closest.Position));
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position} IncapableAllyPawn. Found closest incapable patient: {pawn2} on {pawn2.Position}");
				}
				return pawn2;
			}
		}
		return null;
		bool canHealEnemyFactionPawn(Pawn p)
		{
			if (!SkyAiCore.Settings.allyDoctorCanHealPlayerEnemyFactions)
			{
				if (pawn.Faction.HostileTo(Faction.OfPlayer))
				{
					return true;
				}
				return !p.Faction.HostileTo(Faction.OfPlayer);
			}
			return true;
		}
		static bool canHealPlayerPawn(Pawn p)
		{
			if (!SkyAiCore.Settings.allyDoctorCanHealPlayerPawns)
			{
				return p.Faction != Faction.OfPlayer;
			}
			return true;
		}
	}

	public static List<Pawn> RaidDoctors(Pawn pawn)
	{
		return AdvancedAI.PawnRaidData(pawn)?.raidDoctors.Where((Pawn doctor) => doctor != pawn && AdvancedAI.IsActivePawn(doctor)).ToList();
	}

	public static bool AnyAllyDoctorNearby(Pawn pawn, float radius, bool checkMedicineAvailable)
	{
		bool result = false;
		foreach (IntVec3 item in from c in GenRadial.RadialCellsAround(pawn.Position, radius, useCenter: true)
			where c.InBounds(pawn.Map)
			select c)
		{
			Pawn firstPawn = item.GetFirstPawn(pawn.Map);
			if (firstPawn != null && AdvancedAI.IsAlly(pawn, firstPawn, checkSelf: false))
			{
				CompDoctorRole comp = firstPawn.GetComp<CompDoctorRole>();
				if (comp != null)
				{
					result = !checkMedicineAvailable || comp.DoctorHasMedicine;
					break;
				}
			}
		}
		return result;
	}

	public static bool IsReservedForTreatment(Pawn pawn, bool useForRemoteTreatment = false, bool waitDoctor = false)
	{
		bool result = false;
		List<Pawn> list = RaidDoctors(pawn);
		if (!list.NullOrEmpty())
		{
			if (!waitDoctor && SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: isReservedForTreatment. Check for doctors.");
			}
			foreach (Pawn item in list)
			{
				CompDoctorRole compDoctorRole = item.TryGetComp<CompDoctorRole>();
				if (compDoctorRole == null || !compDoctorRole.DoctorHasMedicine)
				{
					continue;
				}
				if (!waitDoctor && SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(item)))
				{
					Log.Message($"{pawn} {pawn.Position}: isReservedForTreatment could be reserved by {item} {item.Position} treatmentType: {compDoctorRole.GetTreatmentType}");
				}
				if (compDoctorRole.Patient != pawn)
				{
					continue;
				}
				if (waitDoctor && pawn.Position.DistanceTo(item.Position) <= 2f)
				{
					result = true;
					break;
				}
				if (useForRemoteTreatment)
				{
					result = false;
					break;
				}
				if (!waitDoctor && SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(pawn) || SkyAiCore.SelectedPawnDebug(item)))
				{
					Log.Message($"{pawn} {pawn.Position}: isReservedForTreatment2 by {item} {item.Position}");
				}
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool ReservedByDoctor(Pawn patient, out Pawn doctor)
	{
		List<Pawn> list = RaidDoctors(patient);
		if (!list.NullOrEmpty())
		{
			foreach (Pawn item in list)
			{
				if (patient != item)
				{
					CompDoctorRole compDoctorRole = item.TryGetComp<CompDoctorRole>();
					if (compDoctorRole != null && compDoctorRole.Patient != null && compDoctorRole.Patient == patient)
					{
						doctor = item;
						return true;
					}
				}
			}
		}
		doctor = null;
		return false;
	}

	public static bool ReservedByAnotherDoctor(Pawn doctor, Pawn Patient)
	{
		List<Pawn> list = RaidDoctors(doctor);
		if (!list.NullOrEmpty())
		{
			foreach (Pawn item in list)
			{
				if (item == doctor)
				{
					continue;
				}
				CompDoctorRole compDoctorRole = item.TryGetComp<CompDoctorRole>();
				if (compDoctorRole == null || compDoctorRole.Patient == null || compDoctorRole.Patient != Patient)
				{
					continue;
				}
				if (SkyAiCore.Settings.debugLog && !list.NullOrEmpty() && (SkyAiCore.SelectedPawnDebug(doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
				{
					if (list != null)
					{
						Log.Message(string.Format("{0} {1}: Patient {2} is already reserved by {3} Doctors in list: {4}", doctor, doctor.Position, Patient, item, GeneralExtensions.Join<Pawn>((IEnumerable<Pawn>)list, (Func<Pawn, string>)null, ", ").ToString()));
					}
					else
					{
						Log.Message($"{doctor} {doctor.Position}: Patient {Patient} is already reserved by {item} Doctors count: {list.Count}");
					}
				}
				return true;
			}
		}
		else if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
		{
			Log.Message($"{doctor} {doctor.Position}: doctors list null or empty.");
		}
		if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(doctor) || SkyAiCore.SelectedPawnDebug(Patient)) && list != null)
		{
			Log.Message(string.Format("{0} {1}: Patient {2} ReservedByAnotherDoctor? False. Doctors in list: {3}", doctor, doctor.Position, Patient, GeneralExtensions.Join<Pawn>((IEnumerable<Pawn>)list, (Func<Pawn, string>)null, ", ").ToString()));
		}
		return false;
	}

	public static bool RequireTreatment(Pawn pawn, out InjurySeverity injurySeverity)
	{
		Pawn_HealthTracker health = pawn.health;
		if (health != null && HasHediffsNeedingTend(pawn))
		{
			if (health.hediffSet.BleedRateTotal >= 3f || (double)health.hediffSet.PainTotal >= 0.6)
			{
				injurySeverity = InjurySeverity.extreme;
				return true;
			}
			if (health.hediffSet.BleedRateTotal >= 2f || (double)health.hediffSet.PainTotal >= 0.5)
			{
				injurySeverity = InjurySeverity.severe;
				return true;
			}
			if (health.hediffSet.BleedRateTotal > 0f)
			{
				injurySeverity = InjurySeverity.minor;
				return true;
			}
		}
		injurySeverity = InjurySeverity.none;
		return false;
	}

	public static bool CanUseFirstAidSkills(Pawn pawn, bool selfTend)
	{
		if (!pawn.RaceProps.Humanlike || pawn.InAggroMentalState)
		{
			return false;
		}
		if (pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor))
		{
			return false;
		}
		if (!AdvancedAI.CanMove(pawn) && !selfTend)
		{
			return false;
		}
		return true;
	}

	public static bool RequireTreatment(Pawn pawn)
	{
		RequireTreatment(pawn, out var injurySeverity);
		if (!CanUseFirstAidSkills(pawn, selfTend: true))
		{
			return injurySeverity >= InjurySeverity.minor;
		}
		return injurySeverity >= InjurySeverity.extreme;
	}

	public static bool PawnShouldUseStandartMedicalTreatment(Pawn patient, IntVec3 focusCell)
	{
		if (patient != null && patient.RaceProps.Animal)
		{
			return true;
		}
		if (!AdvancedAI.IsValidLoc(focusCell))
		{
			return true;
		}
		return false;
	}

	public static bool IsReadyForSelfTend(Pawn pawn)
	{
		if (pawn.Downed || pawn.InBed())
		{
			return false;
		}
		if (Find.TickManager.TicksGame < pawn.mindState.lastHarmTick + 300)
		{
			return false;
		}
		return true;
	}

	public static bool RequireConsciousnessBuff(Pawn doctor, Pawn patient)
	{
		if (patient.Faction == null || doctor.Faction == null || patient.RaceProps.Animal)
		{
			return false;
		}
		if (!AdvancedAI.IsBioHumanlikeOnly(patient))
		{
			return false;
		}
		if (patient.CurJob != null && patient.jobs.curDriver.asleep)
		{
			return false;
		}
		HediffDef hediffDef = CureDef(doctor.Faction);
		if (patient.Downed && hediffDef != null && !patient.health.hediffSet.HasHediff(hediffDef) && doctor.Faction == patient.Faction)
		{
			return true;
		}
		return false;
	}

	public static bool HasAlreadyStartTendJob(Pawn pawn, bool checkBuffJob)
	{
		Job job = pawn?.jobs?.curJob;
		if (job != null)
		{
			if (checkBuffJob && job.def == JobDefOfAI.AddConsciousnessBuff)
			{
				return true;
			}
			if (job.def != JobDefOfAI.AITend)
			{
				return job.def == JobDefOf.TendPatient;
			}
			return true;
		}
		return false;
	}

	public static Thing MedicineInInventory(Pawn doctor)
	{
		Thing result = null;
		CompInventory val = ((Thing)doctor).TryGetComp<CompInventory>();
		ThingOwner container = val.container;
		if (container != null && val.container != null)
		{
			foreach (Thing item in (IEnumerable<Thing>)container)
			{
				if (item != null && !item.def.thingCategories.NullOrEmpty() && item.def.thingCategories.Contains(ThingCategoryDefOf.Medicine) && item.GetStatValue(StatDefOf.MedicalPotency) > 0f)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public static Thing CarryMedicine(Pawn doctor)
	{
		Thing result = null;
		if (doctor.carryTracker != null)
		{
			ThingOwner<Thing> innerContainer = doctor.carryTracker.innerContainer;
			if (innerContainer != null)
			{
				foreach (Thing item in innerContainer)
				{
					if (item != null && !item.def.thingCategories.NullOrEmpty() && item.def.thingCategories.Contains(ThingCategoryDefOf.Medicine) && item.GetStatValue(StatDefOf.MedicalPotency) > 0f)
					{
						result = item;
						break;
					}
				}
			}
		}
		return result;
	}

	public static Thing StartCarryMedicine(Pawn pawn, Pawn patient, bool takeMedicine)
	{
		Thing thing = null;
		if (patient == null)
		{
			return null;
		}
		if (Medicine.GetMedicineCountToFullyHeal(patient) <= 0)
		{
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn}: CarriedMedicine. GetMedicineCountToFullyHeal for {patient}: {Medicine.GetMedicineCountToFullyHeal(patient)}");
			}
			return null;
		}
		Thing thing2 = MedicineInInventory(pawn);
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
		{
			Log.Message($"{pawn} {pawn.Position}: CarriedMedicine. getFromInventory");
		}
		if (thing2 != null)
		{
			if (!takeMedicine)
			{
				return thing2;
			}
			thing = CarryMedicine(pawn);
			if (thing == null)
			{
				int num = Mathf.Min(thing2.stackCount, Medicine.GetMedicineCountToFullyHeal(patient));
				Thing thing3 = pawn.inventory.innerContainer.Take(thing2, num);
				pawn.carryTracker.TryStartCarry(thing3);
				thing = thing3;
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: CarriedMedicine. Medicine found: {thing}, {num}");
				}
			}
			else if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
			{
				Log.Message($"{pawn} {pawn.Position}: CarriedMedicine. Already carry: {thing}");
			}
		}
		return thing;
	}

	public static HediffDef CureDef(Faction faction)
	{
		return faction.def.techLevel switch
		{
			TechLevel.Animal => HediffDefOfAI.Berserk_herb_high, 
			TechLevel.Neolithic => HediffDefOfAI.Berserk_herb_high, 
			TechLevel.Medieval => HediffDefOfAI.Berserk_herb_high, 
			TechLevel.Industrial => HediffDefOfAI.IbuprofenHigh, 
			TechLevel.Spacer => HediffDefOfAI.IbuprofenHigh, 
			TechLevel.Ultra => HediffDefOfAI.IbuprofenHigh, 
			TechLevel.Archotech => HediffDefOfAI.IbuprofenHigh, 
			_ => HediffDefOfAI.IbuprofenHigh, 
		};
	}

	public static ThingDef MedicineDef(Faction faction)
	{
		return faction.def.techLevel switch
		{
			TechLevel.Animal => DefDatabase<ThingDef>.GetNamed("MedicineHerbal"), 
			TechLevel.Neolithic => DefDatabase<ThingDef>.GetNamed("MedicineHerbal"), 
			TechLevel.Medieval => DefDatabase<ThingDef>.GetNamed("HerbMedicine"), 
			TechLevel.Industrial => DefDatabase<ThingDef>.GetNamed("MedicineIndustrial"), 
			TechLevel.Spacer => DefDatabase<ThingDef>.GetNamed("MedicineIndustrial"), 
			TechLevel.Ultra => DefDatabase<ThingDef>.GetNamed("MedicineUltratech"), 
			TechLevel.Archotech => DefDatabase<ThingDef>.GetNamed("MedicineUltratech"), 
			_ => DefDatabase<ThingDef>.GetNamed("MedicineIndustrial"), 
		};
	}

	public static void AddMedicineToInventory(Pawn doctor, ThingDef medDef, IntRange intRange)
	{
		int randomInRange = intRange.RandomInRange;
		CompInventory val = ((Thing)doctor).TryGetComp<CompInventory>();
		if (val == null || val.container == null || doctor.inventory == null)
		{
			return;
		}
		float num = medDef.GetStatValueAbstract(StatDefOf.Mass) * (float)randomInRange;
		if (val.currentWeight + num > val.capacityWeight)
		{
			IOrderedEnumerable<Thing> orderedEnumerable = from mass in doctor.inventory.innerContainer
				where mass.def != medDef
				orderby mass.GetStatValue(StatDefOf.Mass) * (float)mass.stackCount descending
				select mass;
			if (!orderedEnumerable.EnumerableNullOrEmpty())
			{
				for (int num2 = 0; num2 < orderedEnumerable.Count(); num2++)
				{
					if (!(val.currentWeight + num >= val.capacityWeight))
					{
						break;
					}
					doctor.inventory.innerContainer.Remove(orderedEnumerable.FirstOrDefault());
				}
			}
		}
		if (val.currentWeight + num <= val.capacityWeight)
		{
			for (int num3 = 0; num3 < randomInRange; num3++)
			{
				Thing item = ThingMaker.MakeThing(medDef);
				doctor.inventory.innerContainer.TryAdd(item, 1);
			}
		}
	}
}

