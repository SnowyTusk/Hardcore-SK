using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace SK;

public class CompPowerLowIdleDraw : ThingComp
{
	[Unsaved(false)]
	private List<IntVec3> scanPosition;

	private Pawn curUser;

	private Job curJob;

	public const float MinIdleDraw = -0.01f;

	public float IdlePower;

	private float curPower = 1f;

	private bool onIfOn;

	private int keepOnTicks;

	public CompProperties_LowIdleDraw IdleProps;

	private CompGlower _CompGlower;

	private CompPowerTrader _CompPower;

	private CompFacility _CompFacility;

	private CompAffectedByFacilities _CompAffectedByFacilities;

	private CompGlower CompGlower
	{
		get
		{
			if (_CompGlower == null)
			{
				_CompGlower = parent.TryGetComp<CompGlower>();
			}
			return _CompGlower;
		}
	}

	private CompPowerTrader CompPower
	{
		get
		{
			if (_CompPower == null)
			{
				_CompPower = parent.TryGetComp<CompPowerTrader>();
			}
			return _CompPower;
		}
	}

	private CompFacility CompFacility
	{
		get
		{
			if (_CompFacility == null)
			{
				_CompFacility = parent.TryGetComp<CompFacility>();
			}
			return _CompFacility;
		}
	}

	private CompAffectedByFacilities CompAffectedByFacilities
	{
		get
		{
			if (_CompAffectedByFacilities == null)
			{
				_CompAffectedByFacilities = parent.TryGetComp<CompAffectedByFacilities>();
			}
			return _CompAffectedByFacilities;
		}
	}

	public bool LowPowerMode => !(CompPower.PowerOutput < IdlePower);

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref keepOnTicks, "keepOnTicks", 30);
		Scribe_Values.Look(ref curPower, "curPower", 1f);
		Scribe_References.Look(ref curUser, "curUser");
		if (Scribe.mode == LoadSaveMode.LoadingVars && curUser != null)
		{
			curJob = curUser.CurJob;
		}
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		IdleProps = this.CompProperties_LowIdleDraw();
		BuildScanList();
		if (IdleProps.idlePowerFactor < 1f)
		{
			IdlePower = IdleProps.idlePowerFactor * (0f - CompPower.Props.PowerConsumption);
		}
		else
		{
			IdlePower = 0f - IdleProps.idlePowerFactor;
		}
		if (IdlePower > -0.01f)
		{
			IdlePower = -0.01f;
		}
		if (curPower > IdlePower)
		{
			curPower = IdlePower;
		}
		CompPower.PowerOutput = curPower;
	}

	public override void CompTick()
	{
		base.CompTick();
		if (CompPower.PowerOn && parent.IsHashIntervalTick(30))
		{
			PowerLevelToggle(30);
		}
	}

	public override void CompTickRare()
	{
		base.CompTickRare();
		if (CompPower.PowerOn)
		{
			PowerLevelToggle(250);
		}
	}

	public override void ReceiveCompSignal(string signal)
	{
		if (signal == "PowerTurnedOn" || signal == "PowerTurnedOff")
		{
			PowerLevelToggle(1000000);
		}
	}

	private static bool HasJobOnTarget(Pawn pawn, Thing target)
	{
		if (pawn == null || pawn.CurJob == null)
		{
			return false;
		}
		if (pawn.CurJob.targetA != null && pawn.CurJob.targetA.Thing == target)
		{
			return true;
		}
		if (pawn.CurJob.targetB != null && pawn.CurJob.targetB.Thing == target)
		{
			return true;
		}
		if (pawn.CurJob.targetB != null && pawn.CurJob.targetB.Thing == target)
		{
			return true;
		}
		return false;
	}

	private void PowerLevelToggle(int thisTickCount)
	{
		keepOnTicks -= thisTickCount;
		if (keepOnTicks > 0)
		{
			return;
		}
		bool flag = false;
		if (!onIfOn)
		{
			switch (IdleProps.operationalMode)
			{
			case LowIdleDrawMode.InUse:
				if (CompFacility != null && CompAffectedByFacilities == null)
				{
					foreach (Thing item in CompFacility.LinkedBuildings())
					{
						if (item.def.hasInteractionCell)
						{
							Pawn pawn = parent.Map.thingGrid.ThingAt<Pawn>(item.InteractionCell);
							if (pawn != null && HasJobOnTarget(pawn, item))
							{
								flag = true;
							}
						}
						else
						{
							foreach (IntVec3 item2 in item.OccupiedRect())
							{
								Pawn pawn2 = parent.Map.thingGrid.ThingAt<Pawn>(item2);
								if (pawn2 != null && HasJobOnTarget(pawn2, item))
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
				else if (curUser != null && curUser.Position == scanPosition[0] && curUser.CurJob != null && curUser.CurJob == curJob)
				{
					flag = true;
				}
				else
				{
					Pawn pawn3 = parent.Map.thingGrid.ThingAt<Pawn>(scanPosition[0]);
					if (pawn3 != null && HasJobOnTarget(pawn3, parent))
					{
						curUser = pawn3;
						curJob = pawn3.CurJob;
						flag = true;
					}
				}
				break;
			case LowIdleDrawMode.Cycle:
				if (LowPowerMode)
				{
					flag = true;
				}
				break;
			}
		}
		else
		{
			bool flag2 = !parent.def.GetJoyGiverDefsUsing().NullOrEmpty();
			foreach (IntVec3 item3 in scanPosition)
			{
				Pawn pawn4 = parent.Map.thingGrid.ThingAt<Pawn>(item3);
				if (pawn4 != null && (!flag2 || HasJobOnTarget(pawn4, parent)))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (LowPowerMode)
			{
				TogglePower();
			}
			else
			{
				keepOnTicks = IdleProps.cycleHighTicks;
			}
		}
		else if (!LowPowerMode)
		{
			TogglePower();
		}
		else
		{
			keepOnTicks = IdleProps.cycleLowTicks;
		}
		if (LowPowerMode && CompGlower != null)
		{
			ToggleGlower(turnItOn: false);
		}
	}

	private void TogglePower()
	{
		if (LowPowerMode)
		{
			curPower = 0f - CompPower.Props.PowerConsumption;
			CompPower.PowerOutput = curPower;
			keepOnTicks = IdleProps.cycleHighTicks;
		}
		else
		{
			curPower = IdlePower;
			CompPower.PowerOutput = curPower;
			keepOnTicks = IdleProps.cycleLowTicks;
			curUser = null;
			curJob = null;
		}
		if (CompGlower != null)
		{
			ToggleGlower(!LowPowerMode);
		}
	}

	private void ToggleGlower(bool turnItOn)
	{
		if (IdleProps.operationalMode != LowIdleDrawMode.Cycle || turnItOn)
		{
			if (CompGlower is CompGlowerToggleable compGlowerToggleable)
			{
				compGlowerToggleable.Lit = turnItOn;
			}
			CompGlower.UpdateLit(parent.Map);
		}
	}

	private void BuildScanList()
	{
		onIfOn = false;
		if (IdleProps.operationalMode == LowIdleDrawMode.Cycle)
		{
			IdleProps.cycleLowTicks = 1000;
			if (IdleProps.cycleHighTicks < 0)
			{
				IdleProps.cycleHighTicks = 500;
			}
			return;
		}
		if (CompFacility == null || CompAffectedByFacilities != null)
		{
			scanPosition = new List<IntVec3>();
			if (parent.def.hasInteractionCell)
			{
				scanPosition.Add(parent.InteractionCell);
				if (IdleProps.operationalMode == LowIdleDrawMode.WhenNear)
				{
					foreach (IntVec3 item in GenAdj.CellsAdjacent8Way(parent))
					{
						AddScanPositionIfAllowed(item);
					}
					onIfOn = true;
				}
			}
			else
			{
				onIfOn = true;
				if (parent.def.passability == Traversability.Standable)
				{
					foreach (IntVec3 item2 in GenAdj.CellsOccupiedBy(parent))
					{
						AddScanPositionIfAllowed(item2);
					}
				}
				if (IdleProps.operationalMode == LowIdleDrawMode.WhenNear)
				{
					foreach (IntVec3 item3 in GenAdj.CellsAdjacent8Way(parent))
					{
						AddScanPositionIfAllowed(item3);
					}
				}
				if (IdleProps.operationalMode == LowIdleDrawMode.GroupUse)
				{
					foreach (IntVec3 item4 in WatchBuildingUtility.CalculateWatchCells(parent.def, parent.Position, parent.Rotation, parent.Map))
					{
						scanPosition.Add(item4);
					}
				}
			}
		}
		if (IdleProps.cycleLowTicks < 0)
		{
			IdleProps.cycleLowTicks = 30;
		}
		if (IdleProps.cycleHighTicks < 0)
		{
			if (parent is Building_Door)
			{
				IdleProps.cycleHighTicks = ((Building_Door)parent).TicksToOpenNow * 3;
			}
			else
			{
				IdleProps.cycleHighTicks = 500;
			}
		}
	}

	private void AddScanPositionIfAllowed(IntVec3 position)
	{
		foreach (Thing item in parent.Map.thingGrid.ThingsListAt(position))
		{
			if (item.def.passability == Traversability.Impassable || item.def.IsEdifice())
			{
				return;
			}
		}
		scanPosition.Add(position);
	}
}


