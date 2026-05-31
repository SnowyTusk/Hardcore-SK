using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using LWM.DeepStorage;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK;

public class Building_FishTrap : Building_Storage
{
	private readonly System.Random rnd = new System.Random();

	private int ticksToCatch;

	private int totalTicks;

	private bool isFull;

	private bool showTicks;

	private int fueledSpeed = 5;

	private CompRefuelable fueled;

	private CompFlickable flickComp;

	private CompPowerTrader powerComp;

	private SoundDef splash = SoundDefOfLocal.FishTrap_Splash;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref ticksToCatch, "ticksToCatch", 0);
	}

	public override void SpawnSetup(Map currentGame, bool respawningAfterLoad)
	{
		base.SpawnSetup(currentGame, respawningAfterLoad);
		fueled = this.TryGetComp<CompRefuelable>();
		flickComp = this.TryGetComp<CompFlickable>();
		powerComp = this.TryGetComp<CompPowerTrader>();
		if (ticksToCatch > 0)
		{
			return;
		}
		ticksToCatch = (6 + rnd.Next(24) + rnd.Next(24)) * 5;
		float num = Mathf.Clamp(50f + (0f - currentGame.TileInfo.temperature), 0f, 100f) / 100f;
		float num2 = 1f - num / 0.7f;
		float num3 = Mathf.Clamp(currentGame.TileInfo.rainfall, 0f, 2000f) / 2000f;
		if ((double)num2 != 0.7)
		{
			ticksToCatch += 6 + rnd.Next(Mathf.Clamp(Convert.ToInt32((1.0 - (double)num3 * 0.3) * ((num2 < 0f) ? ((double)(0f - num2) * 2.3) : ((double)num2))) * 50, 0, 50)) * 8;
		}
		if (!base.Position.GetTerrain(base.Map).IsRiver)
		{
			if (Util_PlaceWorker.GetAquaticCellsInRadius(base.Map, base.Position, 10f) < 40)
			{
				ticksToCatch += (6 + rnd.Next(18) + rnd.Next(18)) * 5;
			}
			else
			{
				ticksToCatch += (6 + rnd.Next(12) + rnd.Next(12)) * 5;
			}
		}
		ticksToCatch = (int)((double)ticksToCatch / 1.0);
		totalTicks = ticksToCatch;
	}

	[DebuggerHidden]
	public override IEnumerable<Gizmo> GetGizmos()
	{
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			yield return gizmo;
		}
		if (DebugSettings.ShowDevGizmos)
		{
			Command_Action command_Action = new Command_Action();
			command_Action.defaultDesc = "FindFishDesc".Translate();
			command_Action.action = Find_Fish;
			command_Action.defaultLabel = "FindFishLabel".Translate();
			yield return command_Action;
			Command_Action command_Action2 = new Command_Action();
			command_Action2.defaultDesc = "ShowTicksTitle".Translate();
			command_Action2.action = ToggleTicks;
			command_Action2.defaultLabel = "ShowTicksLabel".Translate();
			yield return command_Action2;
		}
	}

	private void Find_Fish()
	{
		ticksToCatch = 0;
	}

	private void ToggleTicks()
	{
		showTicks = !showTicks;
	}

	public override string GetInspectString()
	{
		string text = base.GetInspectString();
		if (!base.Spawned && storageGroup == null)
		{
			return text;
		}
		TerrainDef terrainDef = base.Map.terrainGrid.TerrainAt(base.Position);
		if (isFull)
		{
			text = text + Environment.NewLine + "Trap is full.";
		}
		else if (terrainDef.tags.Contains("Frozen") || terrainDef.defName.Contains("Ice"))
		{
			text = text + Environment.NewLine + "Water is frozen.";
		}
		else if ((double)totalTicks * 0.6 < (double)ticksToCatch)
		{
			text = text + Environment.NewLine + "No Activity" + (showTicks ? ("(" + ticksToCatch + ")") : "");
		}
		else if ((double)totalTicks * 0.2 < (double)ticksToCatch)
		{
			text = text + Environment.NewLine + "There is some activity" + (showTicks ? ("(" + ticksToCatch + ")") : "");
		}
		else if ((double)totalTicks * 0.05 < (double)ticksToCatch)
		{
			text = text + Environment.NewLine + "There are fish nearby" + (showTicks ? ("(" + ticksToCatch + ")") : "");
		}
		return text;
	}

	protected override void Tick()
	{
		if (!this.IsHashIntervalTick(250) && !base.Destroyed)
		{
			return;
		}
		base.Tick();
		if (Util_PlaceWorker.GetAquaticCellsInRadius(base.Map, base.Position, 10f) < 25)
		{
			Messages.Message("FishIndustry.FishingPier_TooFewWater".Translate(), new TargetInfo(base.Position, base.Map), MessageTypeDefOf.NeutralEvent);
			this.Uninstall();
			return;
		}
		if (fueled != null)
		{
			fueled.CompTick();
			if (!fueled.Props.consumeFuelOnlyWhenUsed && (flickComp == null || flickComp.SwitchIsOn) && (!fueled.Props.consumeFuelOnlyWhenPowered || (powerComp != null && powerComp.PowerOn)) && !fueled.Props.externalTicking)
			{
				fueled.ConsumeFuel(fueled.Props.fuelConsumptionRate * 2.6f / 600f);
			}
			if ((double)fueled.Props.fuelConsumptionPerTickInRain > 0.0 && base.Spawned && (double)base.Map.weatherManager.RainRate > 0.400000005960464 && !base.Map.roofGrid.Roofed(base.Position) && !fueled.Props.externalTicking)
			{
				fueled.ConsumeFuel(fueled.Props.fuelConsumptionPerTickInRain * 2.6f / 600f);
			}
		}
		if (slotGroup != null && slotGroup.HeldThings.Count() < def.GetCompProperties<Properties>().maxNumberStacks)
		{
			isFull = false;
			TerrainDef terrainDef = base.Map.terrainGrid.TerrainAt(base.Position);
			if (terrainDef.defName.Contains("Water") || terrainDef.defName.Equals("Marsh"))
			{
				if (ticksToCatch > 0)
				{
					ticksToCatch -= 1 + ((fueled != null && fueled.HasFuel) ? fueledSpeed : 0);
				}
				if (ticksToCatch <= 0)
				{
					PlaceProduct();
				}
			}
			else if (!terrainDef.defName.Contains("Ice") && !terrainDef.tags.Contains("Frozen") && !((double)Rand.Value <= 0.5))
			{
				if (ticksToCatch > 0)
				{
					ticksToCatch -= 1 + ((fueled != null && fueled.HasFuel) ? fueledSpeed : 0);
				}
				if (ticksToCatch <= 0)
				{
					PlaceProduct();
				}
			}
		}
		else
		{
			isFull = true;
		}
	}

	private void PlaceProduct()
	{
		float value = Rand.Value;
		float value2 = Rand.Value;
		float num = 0f;
		string text = "";
		int num2 = 0;
		bool flag = false;
		float num3 = 0.5f;
		if (this.TryGetQuality(out var qc))
		{
			switch (qc)
			{
			case QualityCategory.Awful:
				num3 = 0.7f;
				break;
			case QualityCategory.Poor:
				num3 = 0.6f;
				break;
			case QualityCategory.Good:
				num3 = 0.4f;
				break;
			case QualityCategory.Excellent:
				num3 = 0.3f;
				break;
			case QualityCategory.Masterwork:
				num3 = 0.2f;
				break;
			case QualityCategory.Legendary:
				num3 = 0.15f;
				break;
			}
		}
		if (value <= num3)
		{
			num2 = Rand.RangeInclusive(0, 10);
			if ((double)Rand.Value < 0.5)
			{
				num2 += Rand.RangeInclusive(10, 20);
			}
		}
		if (HitPoints <= num2)
		{
			Destroy(DestroyMode.KillFinalize);
			text = "HSK.FishTrapDestroyed".Translate();
		}
		else
		{
			HitPoints -= num2;
			if (num2 != 0)
			{
				splash.PlayOneShot(new TargetInfo(base.Position, base.Map));
			}
			List<Thing> list = base.Map.listerThings.ThingsOfDef(ThingDef.Named("HSK_FishTrap"));
			if (list != null)
			{
				num = (float)((double)list.Count((Thing building) => base.Position.InHorDistOf(building.Position, 18f)) * 0.05 + (double)list.Count((Thing building) => base.Position.InHorDistOf(building.Position, 15f)) * 0.1 + (double)list.Count((Thing building) => base.Position.InHorDistOf(building.Position, 12f)) * 0.15);
				if (!fueled.HasFuel)
				{
					num += 0.2f;
				}
				num = Mathf.Clamp(num, 0f, 0.9f);
			}
			if ((double)value2 > (double)num)
			{
				IntVec3 position = base.Position;
				bool num4 = base.Map.terrainGrid.TerrainAt(position) == TerrainDefOf.WaterOceanShallow || base.Map.terrainGrid.TerrainAt(position) == TerrainDefOf.WaterOceanDeep;
				bool flag2 = base.Map.terrainGrid.TerrainAt(position) == TerrainDef.Named("Marsh");
				PawnKindDef pawnKindDef = null;
				pawnKindDef = (num4 ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
					where fishSpecies.livesInOcean
					select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : ((!flag2) ? (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
					where fishSpecies.livesInRiver
					select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality) : (from fishSpecies in Util_FishIndustry.GetFishSpeciesList(base.Map.TileInfo.PrimaryBiome)
					where fishSpecies.livesInMarsh
					select fishSpecies).RandomElementByWeight((PawnKindDef_FishSpecies def) => def.commonality)));
				Pawn pawn = PawnGenerator.GeneratePawn(pawnKindDef, (Faction)null);
				Corpse obj = (Corpse)ThingMaker.MakeThing(pawn.RaceProps.corpseDef);
				obj.InnerPawn = pawn;
				GenSpawn.Spawn(obj, base.Position, base.Map);
				flag = true;
			}
			ticksToCatch = (6 + rnd.Next(24) + rnd.Next(24)) * 5;
			float num5 = Mathf.Clamp(50f + base.Map.TileInfo.temperature, 0f, 100f) / 100f;
			float num6 = 1f - num5 / 0.7f;
			float num7 = Mathf.Clamp(base.Map.TileInfo.rainfall, 0f, 2000f) / 2000f;
			if ((double)num6 != 0.7)
			{
				ticksToCatch += 6 + rnd.Next(Mathf.Clamp(Convert.ToInt32((1.0 - (double)num7 * 0.3) * ((num6 < 0f) ? ((double)(0f - num6) * 2.3) : ((double)num6))) * 50, 0, 50)) * 8;
			}
			if (!base.Position.GetTerrain(base.Map).IsRiver)
			{
				if (Util_PlaceWorker.GetAquaticCellsInRadius(base.Map, base.Position, 10f) < 40)
				{
					ticksToCatch += (6 + rnd.Next(18) + rnd.Next(18)) * 5;
				}
				else
				{
					ticksToCatch += (6 + rnd.Next(12) + rnd.Next(12)) * 5;
				}
			}
			ticksToCatch = (int)((double)ticksToCatch / 1.0);
			totalTicks = ticksToCatch;
		}
		if (flag)
		{
			Messages.Message("HSK.TrapSuccessTitle".Translate(), new TargetInfo(base.Position, base.Map), MessageTypeDefOf.SilentInput);
		}
		if (base.Destroyed)
		{
			Messages.Message(text, new TargetInfo(base.Position, base.Map), MessageTypeDefOf.NeutralEvent);
		}
	}
}


