using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
internal class Building_AquacultureBasin : Building_WorkTable
{
	public const int updatePeriodInTicks = 250;

	public int nextUpdateTick;

	public CompPowerTrader powerComp;

	public PawnKindDef desiredSpeciesDef = Util_FishIndustry.BluebladePawnKindDef;

	public PawnKindDef speciesDef;

	public int breedingProgressInTicks;

	public const int foodDispensePeriodInTicks = 60000;

	public int nextFeedingTick;

	public bool foodIsAvailable;

	public bool fishesAreFed;

	public const float minWaterQuality = 0.1f;

	public const float waterCompleteDegradationPeriodInTicks = 30000f;

	public const float waterQualityVariation = 1f / 120f;

	public float waterQuality = 0.2f;

	public int microFungusRemainingDurationInTicks;

	public float fishesHealth = 1f;

	public const int maintenanceCompleteDegradationPeriodInTicks = 60000;

	public const float maintenanceVariation = 0.004166667f;

	public const int breedingProgressPerMaintenanceInTicks = 5000;

	public const int microFungusReductionPerMaintenanceInTicks = 5000;

	public float maintenanceQuality = 1f;

	public const int fishMotePeriodInTicks = 600;

	public int nextFishMoteTick;

	public Material breedingSpeciesTexture;

	public Matrix4x4 breedingSpeciesMatrix;

	public Vector3 breedingSpeciesScale = new Vector3(0.5f, 1f, 0.5f);

	public static Material mashgonTexture = MaterialPool.MatFrom(Util_FishIndustry.MashgonTexturePath);

	public static Material bluebladeTexture = MaterialPool.MatFrom(Util_FishIndustry.BluebladeTexturePath);

	public static Material tailTeethTexture = MaterialPool.MatFrom(Util_FishIndustry.TailteethTexturePath);

	public static Material microFungusTexture = MaterialPool.MatFrom("Effects/MicroFungus", ShaderDatabase.Transparent);

	public Matrix4x4 microFungusMatrix;

	public Vector3 microFungusScale = new Vector3(3f, 1f, 3f);

	public float microFungusFadingFactor = 1f;

	public int breedingDurationInTicks
	{
		get
		{
			if (speciesDef != null)
			{
				return (int)(60000f * (speciesDef as PawnKindDef_FishSpecies).breedingDurationInDays);
			}
			return 0;
		}
	}

	public bool isWellMaintained => maintenanceQuality >= 0.5f;

	public bool isBadlyMaintained => maintenanceQuality == 0f;

	public bool fishIsHarvestable
	{
		get
		{
			if (speciesDef != null)
			{
				return breedingProgressInTicks == breedingDurationInTicks;
			}
			return false;
		}
	}

	public bool speciesShouldBeChanged
	{
		get
		{
			if (powerComp.PowerOn && desiredSpeciesDef != null && microFungusRemainingDurationInTicks == 0)
			{
				return foodIsAvailable;
			}
			return false;
		}
	}

	public bool shouldBeMaintained
	{
		get
		{
			if (powerComp.PowerOn)
			{
				if (microFungusRemainingDurationInTicks <= 0)
				{
					if (speciesDef != null)
					{
						return !isWellMaintained;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		powerComp = GetComp<CompPowerTrader>();
		if (speciesDef != null)
		{
			if (speciesDef == Util_FishIndustry.MashgonPawnKindDef)
			{
				breedingSpeciesTexture = mashgonTexture;
			}
			else if (speciesDef == Util_FishIndustry.BluebladePawnKindDef)
			{
				breedingSpeciesTexture = bluebladeTexture;
			}
			else if (speciesDef == Util_FishIndustry.TailteethPawnKindDef)
			{
				breedingSpeciesTexture = tailTeethTexture;
			}
		}
		breedingSpeciesMatrix.SetTRS(base.DrawPos + new Vector3(-1f, 0f, -0.7f).RotatedBy(base.Rotation.AsAngle) + Altitudes.AltIncVect + new Vector3(0f, 0.1f, 0f), 0f.ToQuat(), breedingSpeciesScale);
		microFungusMatrix.SetTRS(base.DrawPos + Altitudes.AltIncVect + new Vector3(0f, 0.1f, 0f), 0f.ToQuat(), microFungusScale);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref nextUpdateTick, "nextUpdateTick", 0);
		Scribe_Defs.Look(ref desiredSpeciesDef, "desiredSpeciesDef");
		Scribe_Defs.Look(ref speciesDef, "speciesDef");
		Scribe_Values.Look(ref breedingProgressInTicks, "breedingProgressInTicks", 0);
		Scribe_Values.Look(ref nextFeedingTick, "nextFeedingTick", 0);
		Scribe_Values.Look(ref foodIsAvailable, "foodIsAvailable", defaultValue: false);
		Scribe_Values.Look(ref fishesAreFed, "fishesAreFed", defaultValue: false);
		Scribe_Values.Look(ref waterQuality, "waterQuality", 0f);
		Scribe_Values.Look(ref microFungusRemainingDurationInTicks, "microFungusRemainingDurationInTicks", 0);
		Scribe_Values.Look(ref fishesHealth, "fishesHealth", 0f);
		Scribe_Values.Look(ref maintenanceQuality, "maintenanceQuality", 0f);
		Scribe_Values.Look(ref nextFishMoteTick, "nextFishMoteTick", 0);
	}

	protected override void Tick()
	{
		base.Tick();
		if (microFungusRemainingDurationInTicks > 0)
		{
			microFungusRemainingDurationInTicks--;
		}
		if (Find.TickManager.TicksGame >= nextUpdateTick)
		{
			nextUpdateTick = Find.TickManager.TicksGame + 250;
			UpdateFoodAvailability();
			TryFeedFishes();
			UpdateWaterQuality();
			UpdateFishesHealth();
			UpdateMaintenanceQuality();
			if (powerComp.PowerOn && speciesDef != null && fishesAreFed)
			{
				breedingProgressInTicks += (int)(250f * (0.75f * waterQuality + 0.25f * maintenanceQuality));
				breedingProgressInTicks = Math.Min(breedingProgressInTicks, breedingDurationInTicks);
			}
		}
		ComputeDrawingParameters();
	}

	public void UpdateFoodAvailability()
	{
		float num = 0f;
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(this))
		{
			Thing thing = null;
			Thing thing2 = null;
			List<Thing> thingList = item.GetThingList(base.Map);
			for (int i = 0; i < thingList.Count; i++)
			{
				Thing thing3 = thingList[i];
				if (thing3.def == ThingDefOf.Hopper)
				{
					thing2 = thing3;
				}
				if (IsAcceptableFeedstock(thing3.def))
				{
					thing = thing3;
				}
			}
			if (thing2 != null && thing != null)
			{
				num += (float)thing.stackCount * thing.def.ingestible.CachedNutrition;
				if (num >= def.building.nutritionCostPerDispense)
				{
					foodIsAvailable = true;
					return;
				}
			}
		}
		foodIsAvailable = false;
	}

	public void TryFeedFishes()
	{
		if (speciesDef != null && Find.TickManager.TicksGame >= nextFeedingTick)
		{
			if (powerComp.PowerOn && foodIsAvailable)
			{
				ConsumeFoodFromHoppers();
				fishesAreFed = true;
				nextFeedingTick = Find.TickManager.TicksGame + 60000;
			}
			else
			{
				fishesAreFed = false;
			}
		}
	}

	public bool ConsumeFoodFromHoppers()
	{
		float num = def.building.nutritionCostPerDispense;
		foreach (IntVec3 item in GenAdj.CellsAdjacentCardinal(this))
		{
			Thing thing = null;
			Thing thing2 = null;
			List<Thing> thingList = item.GetThingList(base.Map);
			for (int i = 0; i < thingList.Count; i++)
			{
				Thing thing3 = thingList[i];
				if (thing3.def == ThingDefOf.Hopper)
				{
					thing2 = thing3;
				}
				if (IsAcceptableFeedstock(thing3.def))
				{
					thing = thing3;
				}
			}
			if (thing2 != null && thing != null)
			{
				int num2 = Mathf.Min(thing.stackCount, Mathf.CeilToInt(num / thing.def.ingestible.CachedNutrition));
				thing.SplitOff(num2);
				num -= (float)num2 * thing.def.ingestible.CachedNutrition;
				if (num <= 0f)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsAcceptableFeedstock(ThingDef def)
	{
		if (def.IsNutritionGivingIngestible && def.ingestible.preferability != FoodPreferability.Undefined)
		{
			if (def.ingestible.foodType != FoodTypeFlags.Seed && def.ingestible.foodType != FoodTypeFlags.Meat && def.ingestible.foodType != FoodTypeFlags.VegetableOrFruit && def.ingestible.foodType != FoodTypeFlags.AnimalProduct && def.ingestible.foodType != FoodTypeFlags.Fungus)
			{
				return def.ingestible.foodType == FoodTypeFlags.Kibble;
			}
			return true;
		}
		return false;
	}

	public void UpdateWaterQuality()
	{
		if (microFungusRemainingDurationInTicks > 0)
		{
			waterQuality -= 0.050000004f;
		}
		else if (powerComp.PowerOn)
		{
			waterQuality += 0.025000002f;
		}
		else
		{
			waterQuality -= 1f / 120f;
		}
		waterQuality = Mathf.Clamp01(waterQuality);
	}

	public void UpdateFishesHealth()
	{
		if (speciesDef != null)
		{
			float num = 0.001f;
			if (!fishesAreFed)
			{
				num -= 0.01f;
			}
			if (waterQuality < 0.1f)
			{
				num -= 0.01f;
			}
			fishesHealth += num;
			if (fishesHealth <= 0f)
			{
				fishesHealth = 0f;
				StopBreeding();
				Messages.Message("FishIndustry.FishesDied".Translate(), this, MessageTypeDefOf.NegativeEvent);
			}
			fishesHealth = Mathf.Clamp01(fishesHealth);
		}
	}

	public void UpdateMaintenanceQuality()
	{
		maintenanceQuality -= 0.004166667f;
		maintenanceQuality = Mathf.Max(0f, maintenanceQuality);
	}

	public void StopBreeding()
	{
		desiredSpeciesDef = speciesDef;
		speciesDef = null;
		breedingProgressInTicks = 0;
	}

	public void StartNewBreedingCycle()
	{
		if (desiredSpeciesDef != null)
		{
			speciesDef = desiredSpeciesDef;
			desiredSpeciesDef = null;
		}
		breedingProgressInTicks = 0;
		maintenanceQuality = 1f;
		if (waterQuality < 0.1f)
		{
			waterQuality = 0.1f;
		}
		fishesHealth = 1f;
		breedingSpeciesTexture = MaterialPool.MatFrom(speciesDef.lifeStages.First().bodyGraphicData.texPath, ShaderDatabase.Transparent);
	}

	public Thing GetProduction()
	{
		Thing thing = ThingMaker.MakeThing(speciesDef.race.race.meatDef);
		thing.stackCount = Mathf.CeilToInt((float)((PawnKindDef_FishSpecies)speciesDef).breedQuantity * fishesHealth * 1f);
		if (microFungusRemainingDurationInTicks == 0)
		{
			StartNewBreedingCycle();
			return thing;
		}
		StopBreeding();
		return thing;
	}

	public void StartMicroFungusInfestation(int infestationDuration)
	{
		microFungusRemainingDurationInTicks = infestationDuration;
	}

	public void Notify_MaintenanceDone()
	{
		maintenanceQuality = 1f;
		if (microFungusRemainingDurationInTicks > 0)
		{
			microFungusRemainingDurationInTicks = Math.Max(0, microFungusRemainingDurationInTicks - 5000);
		}
		else if (speciesDef != null)
		{
			breedingProgressInTicks = Math.Min(breedingProgressInTicks + 5000, breedingDurationInTicks);
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		bool flag = false;
		PawnKindDef pawnKindDef = null;
		string namePlural = "";
		string description = "";
		string buttonTexturePath = "";
		int num = 700000113;
		IList<Gizmo> list = new List<Gizmo>();
		foreach (Gizmo gizmo in base.GetGizmos())
		{
			list.Add(gizmo);
		}
		flag = desiredSpeciesDef != null;
		pawnKindDef = ((!flag) ? speciesDef : desiredSpeciesDef);
		GetFishesNamePluralAndDescription(pawnKindDef, out namePlural, out description);
		GetButtonTexturePath(pawnKindDef, flag, out buttonTexturePath);
		Command_Action command_Action = new Command_Action();
		if (flag)
		{
			command_Action.defaultLabel = "FishIndustry.ChangeSpecies".Translate();
			command_Action.defaultDesc = "FishIndustry.ChangeSpeciesDescription1".Translate() + namePlural + " (" + description + ") " + "FishIndustry.ChangeSpeciesDescription2".Translate();
		}
		else
		{
			command_Action.defaultLabel = "FishIndustry.Breeding".Translate();
			command_Action.defaultDesc = "FishIndustry.BasinIsBreeding".Translate() + namePlural + " (" + description + ").";
		}
		command_Action.icon = ContentFinder<Texture2D>.Get(buttonTexturePath);
		command_Action.action = SetDesiredSpecies;
		command_Action.activateSound = SoundDef.Named("Click");
		command_Action.groupKey = num + 1;
		list.Add(command_Action);
		return list;
	}

	public void GetFishesNamePluralAndDescription(PawnKindDef speciesDef, out string namePlural, out string description)
	{
		namePlural = "";
		description = "";
		if (speciesDef == Util_FishIndustry.MashgonPawnKindDef)
		{
			namePlural = "FishIndustry.FishLabelPluralMashgon".Translate();
			description = "FishIndustry.FishDescriptionMashgon".Translate();
		}
		else if (speciesDef == Util_FishIndustry.BluebladePawnKindDef)
		{
			namePlural = "FishIndustry.FishLabelPluralBlueblade".Translate();
			description = "FishIndustry.FishDescriptionBlueblade".Translate();
		}
		else if (speciesDef == Util_FishIndustry.TailteethPawnKindDef)
		{
			namePlural = "FishIndustry.FishLabelPluralTailteeth".Translate();
			description = "FishIndustry.FishDescriptionTailteeth".Translate();
		}
		else
		{
			Log.Warning("FishIndustry: unhandled PawnKindDef (" + speciesDef.ToString() + ").");
		}
	}

	public void GetButtonTexturePath(PawnKindDef species, bool changingBredSpecies, out string buttonTexturePath)
	{
		buttonTexturePath = "";
		if (changingBredSpecies)
		{
			if (species == Util_FishIndustry.MashgonPawnKindDef)
			{
				buttonTexturePath = Util_FishIndustry.MashgonTexturePathWithChangeIcon;
			}
			else if (species == Util_FishIndustry.BluebladePawnKindDef)
			{
				buttonTexturePath = Util_FishIndustry.BluebladeTexturePathWithChangeIcon;
			}
			else if (species == Util_FishIndustry.TailteethPawnKindDef)
			{
				buttonTexturePath = Util_FishIndustry.TailteethTexturePathWithChangeIcon;
			}
			else
			{
				Log.Warning("FishIndustry: unhandled PawnKindDef (" + species.ToString() + ").");
			}
		}
		else if (species == Util_FishIndustry.MashgonPawnKindDef)
		{
			buttonTexturePath = Util_FishIndustry.MashgonTexturePath;
		}
		else if (species == Util_FishIndustry.BluebladePawnKindDef)
		{
			buttonTexturePath = Util_FishIndustry.BluebladeTexturePath;
		}
		else if (species == Util_FishIndustry.TailteethPawnKindDef)
		{
			buttonTexturePath = Util_FishIndustry.TailteethTexturePath;
		}
		else
		{
			Log.Warning("FishIndustry: unhandled PawnKindDef (" + species.ToString() + ").");
		}
	}

	public void SetDesiredSpecies()
	{
		PawnKindDef pawnKindDef = null;
		PawnKindDef pawnKindDef2 = null;
		pawnKindDef = ((desiredSpeciesDef == null) ? speciesDef : desiredSpeciesDef);
		if (pawnKindDef == Util_FishIndustry.MashgonPawnKindDef)
		{
			pawnKindDef2 = Util_FishIndustry.BluebladePawnKindDef;
		}
		else if (pawnKindDef == Util_FishIndustry.BluebladePawnKindDef)
		{
			pawnKindDef2 = Util_FishIndustry.TailteethPawnKindDef;
		}
		else if (pawnKindDef == Util_FishIndustry.TailteethPawnKindDef)
		{
			pawnKindDef2 = Util_FishIndustry.MashgonPawnKindDef;
		}
		if (pawnKindDef2 == speciesDef)
		{
			desiredSpeciesDef = null;
		}
		else
		{
			desiredSpeciesDef = pawnKindDef2;
		}
	}

	public override string GetInspectString()
	{
		string text = "";
		string text2 = "";
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine();
		text = ((speciesDef != null) ? string.Concat("FishIndustry.ProgressLabel".Translate(), Mathf.RoundToInt((float)breedingProgressInTicks / (float)breedingDurationInTicks * 100f).ToString(), "%") : ((string)"FishIndustry.ProgressLabelNotBreeding".Translate()));
		stringBuilder.AppendLine(text);
		if (speciesDef != null)
		{
			stringBuilder.Append("FishIndustry.WaterQualityFishesHealth".Translate(Mathf.RoundToInt(waterQuality * 100f), Mathf.RoundToInt(fishesHealth * 100f)));
		}
		else
		{
			stringBuilder.Append("FishIndustry.WaterQuality".Translate(Mathf.RoundToInt(waterQuality * 100f)));
		}
		if (shouldBeMaintained)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("FishIndustry.NeedsMaintenanceNow".Translate());
		}
		if (microFungusRemainingDurationInTicks > 0)
		{
			list.Add("FishIndustry.Issue_MicroFungus".Translate());
		}
		if (!foodIsAvailable)
		{
			list.Add("FishIndustry.Issue_NoFood".Translate());
		}
		if (waterQuality < 0.1f)
		{
			list.Add("FishIndustry.Issue_CriticalWaterQuality".Translate());
		}
		if (speciesDef != null && isBadlyMaintained)
		{
			list.Add("FishIndustry.Issue_BadlyMaintained".Translate());
		}
		if (list.Count > 0)
		{
			text2 = ((list.Count != 1) ? string.Format("{0}: {1}", "FishIndustry.Issues".Translate(), list.ToCommaList()) : string.Format("{0}: {1}", "FishIndustry.Issue".Translate(), list.First()));
			stringBuilder.AppendLine();
			stringBuilder.Append(text2);
		}
		return stringBuilder.ToString();
	}

	public void ComputeDrawingParameters()
	{
		if (microFungusRemainingDurationInTicks > 0)
		{
			microFungusFadingFactor = Mathf.Clamp01(0.2f + (float)microFungusRemainingDurationInTicks / (60000f * IncidentDef.Named("MicroFungus").durationDays.max));
		}
		else if (speciesDef != null && Find.TickManager.TicksGame >= nextFishMoteTick)
		{
			nextFishMoteTick = Find.TickManager.TicksGame + 600;
			ThrowFishMote();
		}
	}

	public Mote ThrowFishMote()
	{
		if (!base.Position.ShouldSpawnMotesAt(base.Map) || base.Map.moteCounter.Saturated)
		{
			return null;
		}
		bool flag = Rand.Chance(0.5f);
		ThingDef thingDef = null;
		if (speciesDef == Util_FishIndustry.MashgonPawnKindDef)
		{
			thingDef = ((!flag) ? Util_FishIndustry.MoteFishMashgonWestDef : Util_FishIndustry.MoteFishMashgonEastDef);
		}
		else if (speciesDef == Util_FishIndustry.BluebladePawnKindDef)
		{
			thingDef = ((!flag) ? Util_FishIndustry.MoteFishBluebladeWestDef : Util_FishIndustry.MoteFishBluebladeEastDef);
		}
		else if (speciesDef == Util_FishIndustry.TailteethPawnKindDef)
		{
			thingDef = ((!flag) ? Util_FishIndustry.MoteFishTailteethWestDef : Util_FishIndustry.MoteFishTailteethEastDef);
		}
		MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(thingDef);
		moteThrown.Scale = Mathf.Lerp(0.2f, 0.6f, (float)breedingProgressInTicks / (float)breedingDurationInTicks);
		Vector3 exactPosition = base.Position.ToVector3Shifted();
		moteThrown.exactRotation = Rand.Range(0f, 45f);
		if (flag)
		{
			exactPosition += 0.8f * Vector3Utility.HorizontalVectorFromAngle(270f + moteThrown.exactRotation);
			moteThrown.SetVelocity(90f + moteThrown.exactRotation, 0.25f);
		}
		else
		{
			exactPosition += 0.8f * Vector3Utility.HorizontalVectorFromAngle(90f + moteThrown.exactRotation);
			moteThrown.SetVelocity(270f + moteThrown.exactRotation, 0.25f);
		}
		moteThrown.exactPosition = exactPosition;
		GenSpawn.Spawn(moteThrown, base.Position, base.Map);
		return moteThrown;
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (speciesDef != null)
		{
			Graphics.DrawMesh(MeshPool.plane10, breedingSpeciesMatrix, breedingSpeciesTexture, 0);
		}
		if (microFungusRemainingDurationInTicks > 0)
		{
			Graphics.DrawMesh(MeshPool.plane10, microFungusMatrix, FadedMaterialPool.FadedVersionOf(microFungusTexture, microFungusFadingFactor), 0);
		}
	}
}


