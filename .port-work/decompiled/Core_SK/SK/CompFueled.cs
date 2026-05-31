using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class CompFueled : CompRefuelable
{
	public const int updateEveryXTicks = 25;

	public bool shouldWorkForced;

	public int currentFuelBurnDuration;

	public float currentFuelMaxTemp;

	public float internalTemp;

	public float heatPerSecond;

	public float glowRadius;

	public static string fire = "Things/Special/Fire";

	public CompHeatPusherAdvanced compHeatPusher;

	public CompGlower compGlower;

	public CompFlickable compFlickable;

	private static readonly Texture2D SetTargetFuelLevelCommand = ContentFinder<Texture2D>.Get("UI/Commands/SetTargetFuelLevel");

	private static readonly Vector2 FuelBarSize = new Vector2(1f, 0.2f);

	private static readonly Material FuelBarFilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.6f, 0.56f, 0.13f));

	private static readonly Material FuelBarUnfilledMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.3f, 0.3f, 0.3f));

	private static readonly Texture2D syncButton = ContentFinder<Texture2D>.Get("UI/UI_Change Button");

	public ThingFilter filterFuelCurrent = new ThingFilter();

	public ThingDef currentFuelDef;

	public float configuredAutoRefuelLevel = -1f;

	public float ingredientSearchRadius = 30f;

	public float rainPenalty = 2f;

	public bool ShouldWork
	{
		get
		{
			if (shouldWorkForced)
			{
				return true;
			}
			if (parent is Building_WorkTable building_WorkTable && building_WorkTable.billStack.AnyShouldDoNow && ManuallyOperated)
			{
				return true;
			}
			return false;
		}
	}

	public ThingDef CurrentFuelDef
	{
		get
		{
			if (currentFuelDef == null || !filterFuelCurrent.Allows(currentFuelDef))
			{
				currentFuelDef = filterFuelCurrent.AnyAllowedDef;
				return currentFuelDef;
			}
			return currentFuelDef;
		}
	}

	public CompFueled_Properties SKProps => (CompFueled_Properties)props;

	public ThingFilter FuelFilter => SKProps.fuelFilter;

	public float AutoRefuelLevel
	{
		get
		{
			if (configuredAutoRefuelLevel >= 0f)
			{
				return configuredAutoRefuelLevel;
			}
			return base.Props.fuelCapacity * base.Props.autoRefuelPercent;
		}
		set
		{
			configuredAutoRefuelLevel = Mathf.Clamp(value, 0f, base.Props.fuelCapacity);
		}
	}

	public float MinBurningTemp => SKProps.operatingTemp * 0.5f;

	public bool ReadyForWork
	{
		get
		{
			if (base.Fuel >= 0f)
			{
				return internalTemp > MinBurningTemp;
			}
			return false;
		}
	}

	public bool Burning => internalTemp >= MinBurningTemp;

	public float SurroundTemperature => parent.Map.regionGrid.GetRegionAt_NoRebuild_InvalidAllowed(parent.Position)?.Room?.Temperature ?? parent.Map.mapTemperature.OutdoorTemp;

	public bool ManuallyOperated
	{
		get
		{
			if (parent.Map == null)
			{
				return false;
			}
			Pawn pawn = parent.Map.thingGrid.ThingAt<Pawn>(parent.InteractionCell);
			if (pawn != null && !pawn.pather.Moving && pawn.CurJob != null && pawn.CurJob.targetA != null && pawn.CurJob.targetA.HasThing)
			{
				return pawn.CurJob.targetA.Thing == parent;
			}
			return false;
		}
	}

	public float BurnDuration
	{
		get
		{
			ThingDef thingDef = currentFuelDef;
			if (thingDef != null && thingDef.GetStatValueAbstract(StatDefOfLocal.BurnDurationHours) > 0f)
			{
				return thingDef.GetStatValueAbstract(StatDefOfLocal.BurnDurationHours);
			}
			float num = Mathf.Lerp(0.25f, 5f, Mathf.Clamp(thingDef.GetStatValueAbstract(StatDefOf.Mass), 0.1f, 25f));
			return Mathf.Clamp(Mathf.Lerp(0.6f, 1.2f, 1f - Mathf.Clamp(thingDef.GetStatValueAbstract(StatDefOf.Flammability), 0.25f, 1f)) * num, 0.3f, 5f);
		}
	}

	public float MaxBurningTempCelsius
	{
		get
		{
			ThingDef thingDef = currentFuelDef;
			if (thingDef != null)
			{
				if (thingDef.GetStatValueAbstract(StatDefOfLocal.MaxBurningTempCelsius) > 0f)
				{
					return thingDef.GetStatValueAbstract(StatDefOfLocal.MaxBurningTempCelsius);
				}
				return Mathf.Lerp(300f, 500f, 1f - Mathf.Clamp(thingDef.GetStatValueAbstract(StatDefOf.Flammability), 0.25f, 1f));
			}
			return 0f;
		}
	}

	public bool ShouldAutoBurn
	{
		get
		{
			if (compFlickable != null && !compFlickable.SwitchIsOn)
			{
				return false;
			}
			if (SKProps.canAutoBurn || ShouldWork)
			{
				return true;
			}
			return false;
		}
	}

	public bool RainEffect
	{
		get
		{
			if (SKProps.effectOnWeather && parent.Map.weatherManager.RainRate > 0.01f && !parent.Map.roofGrid.Roofed(parent.Position))
			{
				return true;
			}
			return false;
		}
	}

	public bool IsWorking
	{
		get
		{
			if (base.HasFuel)
			{
				if (!ShouldAutoBurn)
				{
					return ManuallyOperated;
				}
				return true;
			}
			return false;
		}
	}

	public float HeatChangePerTick
	{
		get
		{
			float num = 6.25f;
			float num2 = num;
			if (internalTemp < SKProps.operatingTemp)
			{
				num2 = SKProps.operatingTemp / internalTemp + num;
				float num3 = num * 5f;
				if (num2 > num3)
				{
					return num3;
				}
			}
			return num2;
		}
	}

	public int GetFuelCountToRefuel()
	{
		if (base.Fuel < 1f)
		{
			return Mathf.Max(Mathf.CeilToInt(base.TargetFuelLevel), 1);
		}
		if (base.HasFuel)
		{
			float num = base.TargetFuelLevel - base.Fuel;
			if (num < 0f)
			{
				num = 0f;
			}
			return Mathf.Max(Mathf.CeilToInt(num), 1);
		}
		return 1;
	}

	public override void Initialize(CompProperties props)
	{
		base.Initialize(props);
		SKProps.showAllowAutoRefuelToggle = true;
		filterFuelCurrent.SetAllowAll(SKProps.fuelFilter);
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		compFlickable = parent.TryGetComp<CompFlickable>();
		compHeatPusher = parent.TryGetComp<CompHeatPusherAdvanced>();
		if (compHeatPusher != null)
		{
			heatPerSecond = compHeatPusher.Props.heatPerSecond;
		}
		compGlower = parent.TryGetComp<CompGlower>();
		if (compGlower != null)
		{
			glowRadius = compGlower.Props.glowRadius;
		}
		AdjustGlowerAndHeater();
	}

	public override void CompTick()
	{
		if (parent.Map == null)
		{
			internalTemp = 0f;
			currentFuelBurnDuration = 0;
		}
		else if (parent.IsHashIntervalTick(25))
		{
			if (base.HasFuel)
			{
				CheckFuelAllowance();
			}
			AdjustGlowerAndHeater();
			DestroyWithoutFuel();
			InstantlyAdjustInternalTemp();
		}
	}

	private void DestroyWithoutFuel()
	{
		if (SKProps.destroyOnNoFuel && base.Fuel < 1f)
		{
			parent.Destroy();
		}
	}

	public override void PostDestroy(DestroyMode mode, Map previousMap)
	{
		if (previousMap != null && base.HasFuel)
		{
			DropFuel(parent.Position, previousMap);
		}
		base.PostDestroy(mode, previousMap);
	}

	private void DropFuel(IntVec3 pos, Map map)
	{
		ThingDef thingDef = currentFuelDef;
		int num = GenMath.RoundRandom(base.Fuel);
		ConsumeFuel(base.Fuel);
		while (num > 0)
		{
			Thing thing = ThingMaker.MakeThing(thingDef);
			thing.stackCount = Mathf.Min(num, thingDef.stackLimit);
			num -= thing.stackCount;
			GenPlace.TryPlaceThing(thing, pos, map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
		}
	}

	public void DropFuel()
	{
		DropFuel(parent.Position, parent.Map);
	}

	private void CheckFuelAllowance()
	{
		if (!filterFuelCurrent.Allows(currentFuelDef))
		{
			DropFuel(parent.Position, parent.Map);
		}
	}

	private void AdjustInternalTemp()
	{
		if (internalTemp < 0f)
		{
			internalTemp = 0f;
		}
		if (currentFuelBurnDuration > 0)
		{
			float num = 25f * Mathf.Clamp(internalTemp / SKProps.operatingTemp, 0.1f, 1.25f);
			currentFuelBurnDuration -= (int)num;
			if (internalTemp > currentFuelMaxTemp)
			{
				internalTemp -= ((internalTemp - HeatChangePerTick > currentFuelMaxTemp) ? HeatChangePerTick : (internalTemp - currentFuelMaxTemp));
			}
			else if (internalTemp < currentFuelMaxTemp || RainEffect)
			{
				internalTemp += ((HeatChangePerTick + internalTemp < currentFuelMaxTemp) ? HeatChangePerTick : (currentFuelMaxTemp - internalTemp));
				float num2 = parent.Map.regionGrid.GetRegionAt_NoRebuild_InvalidAllowed(parent.Position)?.Room?.Temperature ?? parent.Map.mapTemperature.OutdoorTemp;
				if (internalTemp < num2)
				{
					internalTemp = num2;
				}
			}
		}
		else if (IsWorking)
		{
			currentFuelBurnDuration = (int)(SKProps.FuelMultiplierCurrentDifficulty * 2500f * BurnDuration * SKProps.burnFuelMultiplier);
			currentFuelMaxTemp = MaxBurningTempCelsius;
			ConsumeFuel(1f);
		}
		else if (parent.Map != null && IsWorking)
		{
			internalTemp -= ((internalTemp - HeatChangePerTick > SurroundTemperature) ? HeatChangePerTick : (internalTemp - SurroundTemperature));
		}
	}

	private void InstantlyAdjustInternalTemp()
	{
		if (internalTemp < 0f)
		{
			internalTemp = 0f;
		}
		if (currentFuelBurnDuration > 0)
		{
			float num = 25f * Mathf.Clamp(internalTemp / SKProps.operatingTemp, 0.1f, 1.25f);
			if (RainEffect)
			{
				num *= rainPenalty;
			}
			currentFuelBurnDuration -= (int)num;
			internalTemp = currentFuelMaxTemp;
		}
		else if (IsWorking)
		{
			currentFuelBurnDuration = (int)(SKProps.FuelMultiplierCurrentDifficulty * 2500f * BurnDuration * SKProps.burnFuelMultiplier);
			currentFuelMaxTemp = MaxBurningTempCelsius;
			ConsumeFuel(1f);
		}
		else if (parent.Map != null)
		{
			internalTemp = 0f;
		}
	}

	private void AdjustGlowerAndHeater()
	{
		if (IsWorking)
		{
			if (Mathf.Min(internalTemp / SKProps.operatingTemp, 1f) <= 0.5f)
			{
				if (compHeatPusher != null)
				{
					compHeatPusher.ReceiveCompSignal("HeatPusherOn");
					compHeatPusher.Props.heatPerSecond = heatPerSecond + (compHeatPusher.Props.heatPushMaxTemperature - heatPerSecond) * 0.5f;
				}
				if (compGlower != null)
				{
					compGlower.Props.glowRadius = glowRadius;
					compGlower.ReceiveCompSignal("PowerTurnedOn");
				}
			}
			else
			{
				if (compHeatPusher != null)
				{
					compHeatPusher.ReceiveCompSignal("HeatPusherOn");
					compHeatPusher.Props.heatPerSecond = heatPerSecond + (compHeatPusher.Props.heatPushMaxTemperature - heatPerSecond) * Mathf.Min(internalTemp / SKProps.operatingTemp, 1f);
				}
				if (compGlower != null)
				{
					compGlower.Props.glowRadius = glowRadius;
					compGlower.ReceiveCompSignal("PowerTurnedOn");
				}
			}
		}
		else
		{
			compHeatPusher?.ReceiveCompSignal("HeatPusherOff");
			compGlower?.ReceiveCompSignal("PowerTurnedOff");
		}
	}

	public override void PostDraw()
	{
		if (!allowAutoRefuel)
		{
			parent.Map.overlayDrawer.DrawOverlay(parent, OverlayTypes.ForbiddenBig);
		}
		if (SKProps.drawfirefuel && base.HasFuel)
		{
			Vector3 drawPos = parent.DrawPos;
			Vector3 drawPos2 = parent.DrawPos;
			drawPos += SKProps.fireDrawOffset;
			drawPos2 += SKProps.fuelDrawOffset;
			if (IsWorking && SKProps.fireDrawOffset != Vector3.zero)
			{
				Graphic graphic = GraphicDatabase.Get<Graphic_Flicker>(fire, ShaderDatabase.TransparentPostLight, new Vector2(SKProps.fireDrawScale, SKProps.fireDrawScale), Color.white);
				if (!parent.Graphic.ShouldDrawRotated && parent.def.size.x == 1 && parent.def.size.z == 1)
				{
					graphic.Draw(drawPos, Rot4.North, parent);
				}
				else
				{
					graphic.Draw(drawPos.RotatedBy(parent.Rotation.AsAngle), Rot4.North, parent);
				}
			}
			if (SKProps.drawFuelGraphic && SKProps.fuelDrawOffset != Vector3.zero)
			{
				float fuelDrawScale = SKProps.fuelDrawScale;
				Graphic graphic2 = currentFuelDef.graphicData.Graphic;
				Graphic graphic3 = ((graphic2 is Graphic_StackCount graphic_StackCount) ? graphic_StackCount.SubGraphicForStackCount((int)base.Fuel, currentFuelDef) : graphic2);
				graphic3.drawSize = new Vector2(fuelDrawScale, fuelDrawScale);
				if (!parent.Graphic.ShouldDrawRotated && parent.def.size.x == 1 && parent.def.size.z == 1)
				{
					graphic3.Draw(drawPos2, Rot4.North, parent);
				}
				else
				{
					graphic3.Draw(drawPos2.RotatedBy(parent.Rotation.AsAngle), Rot4.North, parent);
				}
			}
		}
		if (base.Fuel <= 0f && AutoRefuelLevel > 0f && SKProps.drawOutOfFuelOverlay)
		{
			parent.Map.overlayDrawer.DrawOverlay(parent, OverlayTypes.OutOfFuel);
		}
		if (SKProps.drawFuelGaugeInMap)
		{
			GenDraw.FillableBarRequest r = new GenDraw.FillableBarRequest
			{
				center = parent.DrawPos + Vector3.up * 0.1f,
				size = FuelBarSize,
				fillPercent = base.FuelPercentOfMax,
				filledMat = FuelBarFilledMat,
				unfilledMat = FuelBarUnfilledMat,
				margin = 0.15f
			};
			Rot4 rotation = parent.Rotation;
			rotation.Rotate(RotationDirection.Clockwise);
			r.rotation = rotation;
			GenDraw.DrawFillableBar(r);
		}
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (SKProps.showFuelGizmo && Find.Selector.SingleSelectedThing == parent)
		{
			yield return new Command_SetTargetFuelLevel
			{
				refuelable = this,
				defaultLabel = "CommandSetTargetFuelLevel".Translate(),
				defaultDesc = "CommandSetTargetFuelLevelDesc".Translate(),
				icon = SetTargetFuelLevelCommand
			};
		}
		if (base.Props.showFuelGizmo && Find.Selector.SingleSelectedThing == parent)
		{
			yield return new Gizmo_FueledStatus
			{
				refuelable = this
			};
		}
		if (SKProps.showAllowAutoRefuelToggle)
		{
			yield return new Command_Toggle
			{
				defaultLabel = "CommandToggleAllowAutoRefuel".Translate(),
				defaultDesc = "CommandToggleAllowAutoRefuelDesc".Translate(),
				hotKey = KeyBindingDefOf.Command_ItemForbid,
				icon = (allowAutoRefuel ? TexCommand.ForbidOff : TexCommand.ForbidOn),
				isActive = () => allowAutoRefuel,
				toggleAction = delegate
				{
					allowAutoRefuel = !allowAutoRefuel;
				}
			};
		}
		if (Prefs.DevMode)
		{
			yield return new Command_Action
			{
				defaultLabel = "Debug: Set fuel to 0",
				action = delegate
				{
					ConsumeFuel(SKProps.fuelCapacity);
				}
			};
			yield return new Command_Action
			{
				defaultLabel = "Debug: Set fuel to 1",
				action = delegate
				{
					ConsumeFuel(SKProps.fuelCapacity);
					RefuelWithThing(CurrentFuelDef, 1f);
				}
			};
			yield return new Command_Action
			{
				defaultLabel = "Debug: Set fuel to max",
				action = delegate
				{
					RefuelWithThing(CurrentFuelDef, (int)SKProps.fuelCapacity);
				}
			};
		}
		yield return new Command_Action
		{
			defaultLabel = "SyncFuelFilter".Translate(),
			defaultDesc = "SyncFuelFilterDesc".Translate(),
			disabledReason = "NoIdenticalBuildings".Translate(),
			icon = syncButton,
			Disabled = !parent.Map.listerBuildings.AllBuildingsColonistOfDef(parent.def).Except(parent).Any(),
			action = delegate
			{
				CollectionExtensions.Do<CompFueled>(from x in parent.Map.listerBuildings.AllBuildingsColonistOfDef(parent.def).Except(parent)
					select x.GetComp<CompFueled>(), (Action<CompFueled>)delegate(CompFueled x)
				{
					x.filterFuelCurrent.CopyAllowancesFrom(filterFuelCurrent);
				});
			}
		};
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Defs.Look(ref currentFuelDef, "fuelDef");
		Scribe_Values.Look(ref currentFuelBurnDuration, "currentFuelBurnDurationHours", 0);
		Scribe_Values.Look(ref currentFuelMaxTemp, "currentFuelMaxTemp", 0f);
		Scribe_Values.Look(ref internalTemp, "internalTemp", 0f);
		Scribe_Values.Look(ref heatPerSecond, "heatPerSecond", 0f);
		Scribe_Values.Look(ref glowRadius, "glowRadius", 0f);
		Scribe_Values.Look(ref ingredientSearchRadius, "ingredientSearchRadius", 0f);
		Scribe_Values.Look(ref configuredAutoRefuelLevel, "configuredAutoRefuelLevel", 0f);
		Scribe_Deep.Look(ref filterFuelCurrent, "filterFuelCurrent");
		Scribe_Values.Look(ref allowAutoRefuel, "allowAutoRefuel", defaultValue: false);
	}

	public override string CompInspectStringExtra()
	{
		return string.Empty;
	}

	public void RefuelWithThing(ThingDef thing, float amount)
	{
		if (currentFuelDef != thing)
		{
			DropFuel();
		}
		currentFuelDef = thing;
		Refuel(amount);
	}
}


