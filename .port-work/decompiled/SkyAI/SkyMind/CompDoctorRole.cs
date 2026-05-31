using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SkyMind;

public class CompDoctorRole : ThingComp
{
	public enum TreatmentType
	{
		standart,
		remote,
		unknown
	}

	public TreatmentType treatmentType;

	public Pawn patient;

	public IntVec3 focusCell;

	public CompProperties_DoctorRole Props => (CompProperties_DoctorRole)props;

	public Pawn Doctor => parent as Pawn;

	public bool PatientNotFound
	{
		get
		{
			bool flag = !PatientsAround(Doctor).Contains(Patient) && !PatientOnTheWay;
			if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(Doctor))
			{
				Log.Message($"{Doctor} {Doctor.Position}: PatientNotFound: {flag}");
			}
			return flag;
		}
	}

	public TreatmentType GetTreatmentType
	{
		get
		{
			IntVec3 intVec = ((Doctor.mindState != null && Doctor.mindState.duty != null && Doctor.mindState.duty.focus != null) ? Doctor.mindState.duty.focus.Cell : IntVec3.Invalid);
			if (treatmentType != TreatmentType.standart && AdvancedAI_TendUtility.PawnShouldUseStandartMedicalTreatment(Patient, intVec))
			{
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(Doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
				{
					Log.Message($"{Doctor} {Doctor.Position}: PawnShouldUseStandartMedicalTreatment selected: Standart");
				}
				return TreatmentType.standart;
			}
			if (treatmentType == TreatmentType.unknown)
			{
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(Doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
				{
					Log.Message($"{Doctor} {Doctor.Position}: treatmentType is unknown. Selected: Standart");
				}
				return TreatmentType.standart;
			}
			if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(Doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
			{
				Log.Message($"{Doctor} {Doctor.Position}: treatmentType. Selected: {treatmentType}");
			}
			return treatmentType;
		}
		set
		{
			treatmentType = value;
		}
	}

	public bool AlreadyTreated
	{
		get
		{
			if (patient != null)
			{
				return !AdvancedAI_TendUtility.HasHediffsNeedingTend(patient);
			}
			return true;
		}
	}

	public bool PatientOnTheWay
	{
		get
		{
			foreach (IntVec3 item in from c in GenAdjFast.AdjacentCells8Way(Doctor.Position)
				where c.InBounds(Doctor.Map)
				select c)
			{
				Pawn firstPawn = item.GetFirstPawn(Doctor.Map);
				if (firstPawn != null && firstPawn == Patient)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool DoctorIsBusy
	{
		get
		{
			if (CurrentJob(Doctor) != null)
			{
				return CurrentJob(Doctor) == JobDefOfAI.AITend;
			}
			return false;
		}
	}

	public Thing Medicine => AdvancedAI_TendUtility.MedicineInInventory(Doctor);

	public bool DoctorHasMedicine
	{
		get
		{
			if (Doctor != null)
			{
				if (Medicine == null && AdvancedAI.ClosestThing(Doctor, ThingRequestGroup.Medicine, 3f) == null)
				{
					return AdvancedAI_TendUtility.CarryMedicine(Doctor) != null;
				}
				return true;
			}
			return false;
		}
	}

	public Pawn Patient
	{
		get
		{
			if (AdvancedAI.HasExitJob(Doctor))
			{
				patient = null;
				return null;
			}
			if (AlreadyTreated)
			{
				patient = null;
				return null;
			}
			if (!patient.Spawned || patient.Destroyed || patient.Dead || !DoctorHasMedicine || (!patient.Downed && AdvancedAI.HasExitJob(patient)))
			{
				patient = null;
				return null;
			}
			return patient;
		}
		set
		{
			patient = value;
		}
	}

	public bool Reserved
	{
		get
		{
			if (Patient != null)
			{
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(Doctor) || SkyAiCore.SelectedPawnDebug(Patient)))
				{
					Log.Message($"{Doctor} {Doctor.Position}: Is reserved by: {Patient}");
				}
				return true;
			}
			if (DoctorIsBusy)
			{
				if (SkyAiCore.Settings.debugLog && (SkyAiCore.SelectedPawnDebug(Doctor) || (Patient != null && SkyAiCore.SelectedPawnDebug(Patient))))
				{
					LocalTargetInfo targetA = Doctor.CurJob.targetA;
					string arg = ((targetA != null) ? targetA.ToString() : "");
					Log.Message($"{Doctor} {Doctor.Position}: Is busy by: {arg}");
				}
				return true;
			}
			return false;
		}
	}

	public JobDef CurrentJob(Pawn doctor)
	{
		if (doctor != null && doctor.CurJob != null)
		{
			return doctor.CurJob.def;
		}
		return null;
	}

	public List<Pawn> PatientsAround(Pawn pawn)
	{
		List<Pawn> list = new List<Pawn>();
		foreach (IntVec3 item in GenRadial.RadialCellsAround(pawn.Position, 2f, useCenter: true))
		{
			if (!item.InBounds(pawn.Map))
			{
				continue;
			}
			foreach (Thing item2 in pawn.Map.thingGrid.ThingsListAtFast(item))
			{
				if (item2 is Pawn pawn2 && pawn2 != pawn && AdvancedAI_TendUtility.RequireTreatment(pawn2))
				{
					list.Add(pawn2);
				}
			}
		}
		return list;
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_References.Look(ref patient, "patient");
		Scribe_Values.Look(ref focusCell, "focusCell");
	}

	public override void CompTick()
	{
		base.CompTick();
		if (!(parent is Pawn pawn) || !pawn.IsHashIntervalTick(250))
		{
			return;
		}
		if (pawn.Map == null)
		{
			pawn.AllComps.Remove(this);
			return;
		}
		if (!AdvancedAI.HasExitJob(pawn) && AdvancedAI.IsActivePawn(pawn) && !DoctorIsBusy && !AdvancedAI.HasKidnapOrStealJob(pawn) && !AdvancedAI_TendUtility.HasAlreadyStartTendJob(pawn, checkBuffJob: true))
		{
			float radius = ((Patient == null) ? 15 : 7);
			Job job = AdvancedAI_Jobs.TakeThingsOfGroupJob(pawn, ThingRequestGroup.Medicine, radius);
			if (job != null)
			{
				if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(pawn))
				{
					Log.Message($"{pawn} {pawn.Position}: take medicine job!");
				}
				pawn.jobs.StartJob(job, JobCondition.InterruptOptional);
			}
		}
		if (SkyAiCore.Settings.debugLog && SkyAiCore.SelectedPawnDebug(Doctor))
		{
			Log.Message($"{pawn} {pawn.Position}: I'm doctor. Patient: {Patient} Reserved: {Reserved} doctorIsBusy: {DoctorIsBusy} PatientNotFound: {PatientNotFound} PatientOnTheWay: {PatientOnTheWay} doctorHasMedicine: {DoctorHasMedicine}");
		}
	}

	public override void PostDraw()
	{
		base.PostDraw();
		if (SkyAiCore.Settings.enableRoleIcons)
		{
			Material doctorIconMat = Materials.doctorIconMat;
			Pawn pawn = parent as Pawn;
			if (doctorIconMat != null && pawn != null && !pawn.Dead && !pawn.Downed)
			{
				Vector3 position = parent.TrueCenter();
				position.y = AltitudeLayer.VisEffects.AltitudeFor() + 9f / 32f;
				position.z += 1.2f;
				position.x += parent.def.size.x / 2;
				Graphics.DrawMesh(MeshPool.plane08, position, Quaternion.identity, doctorIconMat, 0);
			}
		}
	}
}

