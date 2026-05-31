using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal class Building_MobileMineralSonar : Building
{
	public const int baseMaxScanRange = 30;

	public const int enhancedMaxScanRange = 50;

	public static int maxScanRange = 30;

	public const float baseDetectionChance = 0.2f;

	public const float enhancedDetectionChance = 0.4f;

	public static float detectionChance = 0.2f;

	public const int powerConsumption = 3000;

	public int scanRange = 1;

	public int scanProgress;

	private const int scanProgressThresholdPerCell = 1000;

	public float satelliteDishRotation;

	private bool isInstalled;

	public List<ThingDef> detectedDefList;

	public const int flashPeriodInSeconds = 5;

	public int nextFlashTick;

	public CompPowerTrader powerComp;

	public static Material scanRange10 = MaterialPool.MatFrom("Effects/ScanRange10");

	public static Material scanRange20 = MaterialPool.MatFrom("Effects/ScanRange20");

	public static Material scanRange30 = MaterialPool.MatFrom("Effects/ScanRange30");

	public static Material scanRange40 = MaterialPool.MatFrom("Effects/ScanRange40");

	public static Material scanRange50 = MaterialPool.MatFrom("Effects/ScanRange50");

	public static Material satelliteDish = MaterialPool.MatFrom("Things/Building/SatelliteDish");

	public static Material scanRayDynamic = MaterialPool.MatFrom("Effects/ScanRay50x50", ShaderDatabase.MetaOverlay);

	public static Material scanSpot = MaterialPool.MatFrom("Effects/ScanSpot", ShaderDatabase.Transparent);

	public Material scanRangeDynamic;

	public Matrix4x4 scanRangeMatrix10;

	public Matrix4x4 scanRangeMatrix20;

	public Matrix4x4 scanRangeMatrix30;

	public Matrix4x4 scanRangeMatrix40;

	public Matrix4x4 scanRangeMatrix50;

	public Matrix4x4 scanRangeDynamicMatrix;

	public Matrix4x4 scanRayDynamicMatrix;

	public Matrix4x4 satelliteDishMatrix;

	public Matrix4x4 scanSpotMatrix;

	public Vector3 scanRangeScale10 = new Vector3(20f, 1f, 20f);

	public Vector3 scanRangeScale20 = new Vector3(40f, 1f, 40f);

	public Vector3 scanRangeScale30 = new Vector3(60f, 1f, 60f);

	public Vector3 scanRangeScale40 = new Vector3(80f, 1f, 80f);

	public Vector3 scanRangeScale50 = new Vector3(100f, 1f, 100f);

	public Vector3 scanRangeDynamicScale = new Vector3(1f, 1f, 1f);

	public Vector3 scanRayDynamicScale = new Vector3(1f, 1f, 1f);

	public Vector3 satelliteDishScale = new Vector3(1f, 1f, 1f);

	public Vector3 scanSpotScale = new Vector3(1f, 1f, 1f);

	public static void TryUpdateScanParameters()
	{
		ResearchProjectDef researchMobileMineralSonarEnhancedScan = ResearchProjectDefOfLocal.ResearchMobileMineralSonarEnhancedScan;
		if (Find.ResearchManager.GetProgress(researchMobileMineralSonarEnhancedScan) >= researchMobileMineralSonarEnhancedScan.CostApparent)
		{
			maxScanRange = 50;
			detectionChance = 0.4f;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		detectedDefList = new List<ThingDef>();
		foreach (ThingDef scannedThingDef in ((ThingDef_MobileMineralSonar)def).scannedThingDefs)
		{
			detectedDefList.Add(scannedThingDef);
		}
		powerComp = GetComp<CompPowerTrader>();
		powerComp.powerOutputInt = 0f;
		scanRangeMatrix10.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeScale10);
		scanRangeMatrix20.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeScale20);
		scanRangeMatrix30.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeScale30);
		scanRangeMatrix40.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeScale40);
		scanRangeMatrix50.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeScale50);
		satelliteDishMatrix.SetTRS(base.DrawPos + Altitudes.AltIncVect, satelliteDishRotation.ToQuat(), satelliteDishScale);
		if (!isInstalled)
		{
			scanRange = 1;
			scanProgress = 0;
			satelliteDishRotation = 0f;
		}
		else
		{
			isInstalled = false;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		if (Scribe.mode != LoadSaveMode.Saving)
		{
			isInstalled = true;
		}
		Scribe_Values.Look(ref scanRange, "scanRange", 1);
		Scribe_Values.Look(ref scanProgress, "scanProgress", 1);
		Scribe_Values.Look(ref satelliteDishRotation, "satelliteDishRotation", 0f);
		Scribe_Values.Look(ref nextFlashTick, "nextFlashTick", 0);
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (mode == DestroyMode.Deconstruct)
		{
			scanRange = 1;
			scanProgress = 0;
			satelliteDishRotation = 0f;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		PerformScanUpdate();
		if (powerComp.PowerOn && Find.TickManager.TicksGame >= nextFlashTick && base.Position.ShouldSpawnMotesAt(base.Map))
		{
			FleckCreationData dataStatic = FleckMaker.GetDataStatic(base.Position.ToVector3Shifted(), base.Map, FleckDefOf.LightningGlow, 5f);
			dataStatic.rotationRate = Rand.Range(-3f, 3f);
			dataStatic.velocityAngle = Rand.Range(0, 360);
			dataStatic.velocitySpeed = 1.2f;
			base.Map.flecks.CreateFleck(dataStatic);
			nextFlashTick = Find.TickManager.TicksGame + 300 * (int)Find.TickManager.CurTimeSpeed;
		}
	}

	public void PerformScanUpdate()
	{
		if (powerComp.PowerOn)
		{
			satelliteDishRotation = (satelliteDishRotation + 1f) % 360f;
		}
		else
		{
			satelliteDishRotation = 0f;
		}
		if (scanRange == maxScanRange)
		{
			powerComp.powerOutputInt /= 4f;
		}
		else
		{
			if (Find.TickManager.TicksGame % 60 != 0)
			{
				return;
			}
			if (powerComp.PowerOn)
			{
				scanProgress += 300;
			}
			else
			{
				scanProgress = scanProgress;
			}
			if (scanProgress < scanRange * 1000)
			{
				return;
			}
			foreach (ThingDef detectedDef in detectedDefList)
			{
				UnfogSomeRandomThingAtScanRange(detectedDef);
			}
			scanRange++;
			scanProgress = 0;
		}
	}

	public void UnfogSomeRandomThingAtScanRange(ThingDef thingDefParameter)
	{
		IEnumerable<Thing> enumerable = base.Map.listerThings.ThingsOfDef(thingDefParameter);
		if (enumerable == null)
		{
			return;
		}
		foreach (Thing item in enumerable.Where((Thing thing) => thing.Position.InHorDistOf(base.Position, scanRange) && !thing.Position.InHorDistOf(base.Position, scanRange - 1)))
		{
			float num = detectionChance + detectionChance * (1f - (float)scanRange / 50f);
			if (Rand.Range(0f, 1f) <= num)
			{
				base.Map.fogGrid.Unfog(item.Position);
			}
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		DrawSatelliteDish();
		if (!powerComp.PowerOn || !Find.Selector.IsSelected(this))
		{
			return;
		}
		DrawMaxScanRange();
		DrawDynamicScanRangeAndScanRay();
		foreach (ThingDef detectedDef in detectedDefList)
		{
			DrawScanSpotOnThingsWithinScanRange(detectedDef);
		}
	}

	public void DrawSatelliteDish()
	{
		satelliteDishMatrix.SetTRS(base.DrawPos + Vector3.up + Altitudes.AltIncVect, satelliteDishRotation.ToQuat(), satelliteDishScale);
		GenDraw.DrawMeshNowOrLater(MeshPool.plane20, satelliteDishMatrix, satelliteDish, drawNow: false);
	}

	public void DrawMaxScanRange()
	{
		if (maxScanRange == 30)
		{
			Graphics.DrawMesh(MeshPool.plane10, scanRangeMatrix30, scanRange30, 0);
		}
		else
		{
			Graphics.DrawMesh(MeshPool.plane10, scanRangeMatrix50, scanRange50, 0);
		}
	}

	public void DrawDynamicScanRangeAndScanRay()
	{
		if (scanRange <= 10)
		{
			scanRangeDynamic = scanRange10;
		}
		else if (scanRange <= 20)
		{
			scanRangeDynamic = scanRange20;
		}
		else if (scanRange <= 30)
		{
			scanRangeDynamic = scanRange30;
		}
		else if (scanRange <= 40)
		{
			scanRangeDynamic = scanRange40;
		}
		else
		{
			scanRangeDynamic = scanRange50;
		}
		scanRangeDynamicScale = new Vector3(2f * (float)scanRange, 1f, 2f * (float)scanRange);
		scanRangeDynamicMatrix.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanRangeDynamicScale);
		Graphics.DrawMesh(MeshPool.plane10, scanRangeDynamicMatrix, scanRangeDynamic, 0);
		scanRayDynamicScale = new Vector3(2f * (float)scanRange, 1f, 2f * (float)scanRange);
		scanRayDynamicMatrix.SetTRS(base.DrawPos + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, satelliteDishRotation.ToQuat(), scanRayDynamicScale);
		Graphics.DrawMesh(MeshPool.plane10, scanRayDynamicMatrix, scanRayDynamic, 0);
	}

	public void DrawScanSpotOnThingsWithinScanRange(ThingDef thingDefParameter)
	{
		float num = 0f;
		IEnumerable<Thing> enumerable = base.Map.listerThings.ThingsOfDef(thingDefParameter);
		if (enumerable == null)
		{
			return;
		}
		enumerable = enumerable.Where((Thing thing) => thing.Position.InHorDistOf(base.Position, scanRange));
		foreach (Thing item in enumerable)
		{
			if (!base.Map.fogGrid.IsFogged(item.Position))
			{
				float num2 = (item.Position.ToVector3Shifted() - base.Position.ToVector3Shifted()).AngleFlat();
				num = 1f - (satelliteDishRotation - num2 + 360f) % 360f / 360f;
				scanSpotMatrix.SetTRS(item.Position.ToVector3Shifted() + new Vector3(0f, 10f, 0f) + Altitudes.AltIncVect, 0f.ToQuat(), scanSpotScale);
				Graphics.DrawMesh(MeshPool.plane10, scanSpotMatrix, FadedMaterialPool.FadedVersionOf(scanSpot, num), 0);
			}
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (GetType() == typeof(MinifiedThing))
		{
			stringBuilder.Append("NotInstalled".Translate());
			stringBuilder.AppendLine();
		}
		else
		{
			float num = 0f - powerComp.powerOutputInt;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (powerComp.PowerNet != null)
			{
				num2 = powerComp.PowerNet.CurrentEnergyGainRate() / CompPower.WattsToWattDaysPerTick;
				num3 = powerComp.PowerNet.CurrentStoredEnergy();
			}
			stringBuilder.AppendLine("MSPowerNeeded".Translate() + "(" + num.ToString() + ")/" + num2.ToString("F0") + "/" + num3.ToString("F0"));
			stringBuilder.Append("MSScanRange".Translate() + scanRange.ToString() + "/" + maxScanRange.ToString());
			if (scanRange < maxScanRange)
			{
				num4 = (float)scanProgress / (float)(scanRange * 1000) * 100f;
				stringBuilder.AppendLine();
				stringBuilder.Append("MSScanProcess".Translate() + ((int)num4).ToString() + "%");
			}
		}
		return stringBuilder.ToString();
	}
}


