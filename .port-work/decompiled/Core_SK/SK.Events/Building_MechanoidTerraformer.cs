using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SK.Events;

[StaticConstructorOnStartup]
public class Building_MechanoidTerraformer : Building
{
	public enum TerraformerState
	{
		Landing,
		DeployingPylon,
		StartingGenerator,
		Harnessingpower,
		StoppingGenerator,
		DeployingLightTurrets,
		DeployingHeavyTurrets,
		Idle
	}

	public enum ReverseEngineeringState
	{
		BuildingNotApproched,
		BuildingNotSecured,
		Studying,
		StudyCompleted,
		ReroutingPower,
		PowerRerouted,
		ExtractingWeatherController
	}

	public const int totalTicksBetweenPylonsDeployment = 120000;

	public const int totalTicksBeforeLaunchingInvasion = 3000000;

	public bool deployingLightTurretsIsDone;

	public bool deployingHeavyTurretsIsDone;

	public bool invasionIsDone;

	public TerraformerState terraformerState;

	public int ticksCounter;

	public int totalTicksCounter;

	public const int foundationRangeMax = 4;

	public int foundationRange;

	public IntVec3[] pylonsPositions = new IntVec3[8];

	public bool[] pylonIsConstructed = new bool[8];

	public List<Thing> pylonsList = new List<Thing>(8);

	public bool pylonConstructionIsInProgress;

	public int currentPylonIndex;

	public const float strikeChancePerPylon = 0.002f;

	public int terraformingThunderstormDurationInTicks;

	public int terraformingThunderstormNextStartTicks;

	public WeatherDef desiredWeather = WeatherDefOfLocal.Clear;

	public static bool studyIsCompleted;

	public ReverseEngineeringState reverseEngineeringState;

	public const int minResearchLevelToStudyArtifact = 5;

	public int studyCounter;

	public const int studyCounterTargetValue = 100;

	public bool studyIsPaused = true;

	public const int minResearchLevelToReroutePower = 8;

	public int reroutingCounter;

	public const int reroutingCounterTargetValue = 100;

	public bool reroutingIsPaused = true;

	public const int minResearchLevelToExtractWeatherController = 10;

	public int extractionCounter;

	public const int extractionCounterTargetValue = 100;

	public bool extractionIsPaused = true;

	public CompPowerTrader powerComp;

	public const int powerOutputFromInternalGenerator = 0;

	public const int powerOutputPerPylonDuringTerraformerThunderstorm = 3000;

	public const int powerOutputPerPylonDuringNaturalThunderstorm = 2000;

	private static Material generatorTexture;

	public Matrix4x4 generatorMatrix;

	public Vector3 generatorScale = new Vector3(3f, 1f, 3f);

	public bool generatorIsStarted;

	public float generatorAngleInDegrees;

	public float generatorAngleIncrementPerTickInDegrees;

	private static Texture2D displayStudyReportIcon;

	static Building_MechanoidTerraformer()
	{
		generatorTexture = MaterialPool.MatFrom("Things/Building/Generator", ShaderDatabase.Transparent);
		displayStudyReportIcon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_DisplayStudyReport");
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (studyIsCompleted && reverseEngineeringState == ReverseEngineeringState.BuildingNotApproched)
		{
			reverseEngineeringState = ReverseEngineeringState.StudyCompleted;
		}
		GetPylonsPositions();
		powerComp = GetComp<CompPowerTrader>();
	}

	public void GetPylonsPositions()
	{
		for (int i = 0; i < 4; i++)
		{
			Rot4 rot = new Rot4(i);
			pylonsPositions[2 * i] = base.Position + new IntVec3(-2, 0, 6).RotatedBy(rot);
			pylonsPositions[2 * i + 1] = base.Position + new IntVec3(2, 0, 6).RotatedBy(rot);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref terraformerState, "terraformerState", TerraformerState.Landing);
		Scribe_Values.Look(ref ticksCounter, "ticksCounter", 0);
		Scribe_Values.Look(ref totalTicksCounter, "totalTicksCounter", 0);
		Scribe_Values.Look(ref deployingLightTurretsIsDone, "deployingLightTurretsIsDone", defaultValue: false);
		Scribe_Values.Look(ref deployingHeavyTurretsIsDone, "deployingHeavyTurretsIsDone", defaultValue: false);
		Scribe_Values.Look(ref invasionIsDone, "invasionIsDone", defaultValue: false);
		Scribe_Values.Look(ref foundationRange, "foundationRange", 0);
		for (int i = 0; i < 8; i++)
		{
			Scribe_Values.Look(ref pylonIsConstructed[i], "pylonIsConstructed" + i, defaultValue: false);
		}
		Scribe_Collections.Look(ref pylonsList, "pylonsList", LookMode.Reference);
		Scribe_Values.Look(ref pylonConstructionIsInProgress, "pylonConstructionIsInProgress", defaultValue: false);
		Scribe_Values.Look(ref currentPylonIndex, "currentPylonIndex", 0);
		Scribe_Values.Look(ref terraformingThunderstormDurationInTicks, "terraformingThunderstormDurationInTicks", 0);
		Scribe_Values.Look(ref terraformingThunderstormNextStartTicks, "terraformingThunderstormNextStartTicks", 0);
		Scribe_Defs.Look(ref desiredWeather, "desiredWeather");
		Scribe_Values.Look(ref studyIsCompleted, "studyIsCompleted", defaultValue: false);
		Scribe_Values.Look(ref reverseEngineeringState, "reverseEngineeringState", ReverseEngineeringState.BuildingNotApproched);
		if (reverseEngineeringState >= ReverseEngineeringState.StudyCompleted)
		{
			def.label = "Mechanoid terraformer";
		}
		Scribe_Values.Look(ref studyCounter, "studyCounter", 0);
		Scribe_Values.Look(ref studyIsPaused, "studyIsPaused", defaultValue: false);
		Scribe_Values.Look(ref reroutingCounter, "reroutingCounter", 0);
		Scribe_Values.Look(ref reroutingIsPaused, "reroutingIsPaused", defaultValue: false);
		Scribe_Values.Look(ref extractionCounter, "extractingCounter", 0);
		Scribe_Values.Look(ref extractionIsPaused, "extractingIsPaused", defaultValue: false);
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		Map map = base.Map ?? Find.CurrentMap;
		for (int i = 0; i < pylonsList.Count; i++)
		{
			IntVec3 position = pylonsList[i].Position;
			pylonsList[i].Destroy();
			Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.MechanoidPylonDestructible);
			thing.SetFaction(base.Faction);
			GenSpawn.Spawn(thing, position, map);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		ticksCounter++;
		totalTicksCounter++;
		switch (terraformerState)
		{
		case TerraformerState.Landing:
			PerformLandingTreatment();
			break;
		case TerraformerState.DeployingPylon:
			PerformDeployingPylonTreatment();
			break;
		case TerraformerState.StartingGenerator:
			PerformStartingGeneratorTreatment();
			break;
		case TerraformerState.Harnessingpower:
			PerformHarnessingPowerTreatment();
			break;
		case TerraformerState.StoppingGenerator:
			PerformStoppingGeneratorTreatment();
			break;
		case TerraformerState.Idle:
			PerformIdleTreatment();
			break;
		}
		PerformTreatmentAccordingToWeather();
		if (Find.TickManager.TicksGame % 300 == 0 && !invasionIsDone)
		{
			CheckIfBuildingIsAttacked();
		}
		ComputeDrawingParameters();
	}

	public void PerformLandingTreatment()
	{
		if (ticksCounter % 600 != 0)
		{
			return;
		}
		IntVec2 intVec = new IntVec2
		{
			x = 1 + 2 * foundationRange,
			z = 1 + 2 * foundationRange
		};
		if (foundationRange <= 4)
		{
			foreach (IntVec3 item in GenRadial.RadialCellsAround(base.Position, foundationRange, useCenter: true))
			{
				base.Map.terrainGrid.SetTerrain(item, TerrainDefOf.Concrete);
			}
			foundationRange++;
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			Rot4 rot = new Rot4(i);
			base.Map.terrainGrid.SetTerrain(base.Position + new IntVec3(0, 0, 2).RotatedBy(rot), TerrainDefOf.MetalTile);
		}
		ticksCounter = 0;
		terraformerState = TerraformerState.Idle;
	}

	public void PerformDeployingPylonTreatment()
	{
		if (!pylonConstructionIsInProgress)
		{
			if (pylonsList.Count == 8)
			{
				ticksCounter = 0;
				terraformerState = TerraformerState.Idle;
				return;
			}
			do
			{
				currentPylonIndex = Rand.RangeInclusive(0, 7);
			}
			while (pylonIsConstructed[currentPylonIndex]);
			pylonConstructionIsInProgress = true;
			ticksCounter = 0;
		}
		if (ticksCounter == 600)
		{
			base.Map.terrainGrid.SetTerrain(pylonsPositions[currentPylonIndex], TerrainDefOf.Concrete);
		}
		else if (ticksCounter == 1200)
		{
			for (int i = 0; i < 5; i++)
			{
				base.Map.terrainGrid.SetTerrain(pylonsPositions[currentPylonIndex] + GenRadial.RadialPattern[i], TerrainDefOf.Concrete);
			}
		}
		else if (ticksCounter == 1800)
		{
			for (int j = 0; j < 9; j++)
			{
				base.Map.terrainGrid.SetTerrain(pylonsPositions[currentPylonIndex] + GenRadial.RadialPattern[j], TerrainDefOf.Concrete);
			}
		}
		else if (ticksCounter == 2400)
		{
			for (int k = 0; k < 13; k++)
			{
				base.Map.terrainGrid.SetTerrain(pylonsPositions[currentPylonIndex] + GenRadial.RadialPattern[k], TerrainDefOf.Concrete);
			}
		}
		else if (ticksCounter == 3000)
		{
			Thing thing = ThingMaker.MakeThing(ThingDefOfLocal.MechanoidPylon);
			thing.SetFactionDirect(Faction.OfMechanoids);
			GenSpawn.Spawn(thing, pylonsPositions[currentPylonIndex], base.Map);
			pylonsList.Add(thing);
			pylonIsConstructed[currentPylonIndex] = true;
		}
		else if (ticksCounter == 3600)
		{
			pylonConstructionIsInProgress = false;
			ticksCounter = 0;
			terraformerState = TerraformerState.Idle;
		}
		else
		{
			FleckMaker.ThrowDustPuff(pylonsPositions[currentPylonIndex].ToVector3ShiftedWithAltitude(AltitudeLayer.Blueprint) + Gen.RandomHorizontalVector(1.2f), base.Map, 0.8f);
		}
	}

	public void PerformStartingGeneratorTreatment()
	{
		if (!generatorIsStarted)
		{
			StartNewTerraformingThunderStorm();
			generatorIsStarted = true;
		}
		generatorAngleIncrementPerTickInDegrees += 0.01f;
		if (ticksCounter >= 600)
		{
			ticksCounter = 0;
			terraformerState = TerraformerState.Harnessingpower;
		}
	}

	public void StartNewTerraformingThunderStorm()
	{
		WeatherDef terraformingThunderstorm = WeatherDefOfLocal.TerraformingThunderstorm;
		terraformingThunderstormDurationInTicks = (int)((float)Rand.Range(terraformingThunderstorm.durationRange.min, terraformingThunderstorm.durationRange.max) * ((float)pylonsList.Count / 8f));
		base.Map.weatherManager.TransitionTo(terraformingThunderstorm);
	}

	public void PerformHarnessingPowerTreatment()
	{
		if (ticksCounter >= terraformingThunderstormDurationInTicks)
		{
			ticksCounter = 0;
			terraformerState = TerraformerState.StoppingGenerator;
			base.Map.weatherManager.TransitionTo(desiredWeather);
			desiredWeather = WeatherDefOfLocal.Clear;
		}
		else if (base.Map.weatherManager.curWeather != WeatherDefOfLocal.TerraformingThunderstorm)
		{
			desiredWeather = base.Map.weatherManager.curWeather;
			base.Map.weatherManager.TransitionTo(WeatherDefOfLocal.TerraformingThunderstorm);
		}
	}

	public void PerformStoppingGeneratorTreatment()
	{
		generatorAngleIncrementPerTickInDegrees -= 0.01f;
		if (generatorAngleIncrementPerTickInDegrees <= 0f)
		{
			generatorAngleIncrementPerTickInDegrees = 0f;
			generatorIsStarted = false;
			terraformingThunderstormNextStartTicks = totalTicksCounter + (int)((float)WeatherDefOfLocal.TerraformingThunderstorm.durationRange.max * (20f + Rand.Range(-5f, 5f)));
			ticksCounter = 0;
			terraformerState = TerraformerState.Idle;
		}
	}

	public void PerformIdleTreatment()
	{
		if (totalTicksCounter >= 120000 * (pylonsList.Count + 1) && pylonsList.Count < 8)
		{
			ticksCounter = 0;
			terraformerState = TerraformerState.DeployingPylon;
		}
		else if (totalTicksCounter >= 3000000 && !invasionIsDone)
		{
			ticksCounter = 0;
			string eventText = "invaders".Translate();
			LaunchInvasion("Invasion".Translate(), eventText, 2f, 10, LetterDefOf.NegativeEvent);
		}
		else if (totalTicksCounter >= terraformingThunderstormNextStartTicks && pylonsList.Count >= 1)
		{
			ticksCounter = 0;
			terraformerState = TerraformerState.StartingGenerator;
		}
	}

	public void PerformTreatmentAccordingToWeather()
	{
		if (reverseEngineeringState == ReverseEngineeringState.PowerRerouted)
		{
			if ((base.Map.weatherManager.curWeather == WeatherDefOfLocal.TerraformingThunderstorm || base.Map.weatherManager.curWeather == WeatherDefOfLocal.DryThunderstorm || base.Map.weatherManager.curWeather == WeatherDefOfLocal.RainyThunderstorm) && base.Map.weatherManager.curWeatherAge >= 600)
			{
				TryFireLightningStrikeOnPylon();
				if (base.Map.weatherManager.curWeather == WeatherDefOfLocal.TerraformingThunderstorm)
				{
					powerComp.powerOutputInt = 3000 * pylonsList.Count;
				}
				else if (base.Map.weatherManager.curWeather == WeatherDefOfLocal.DryThunderstorm || base.Map.weatherManager.curWeather == WeatherDefOfLocal.RainyThunderstorm)
				{
					powerComp.powerOutputInt = 2000 * pylonsList.Count;
				}
			}
			else
			{
				powerComp.powerOutputInt = 0f;
			}
		}
		else
		{
			powerComp.powerOutputInt = 0f;
		}
	}

	public void TryFireLightningStrikeOnPylon()
	{
		if (Rand.Value < (float)pylonsList.Count * 0.002f && pylonsList.Count > 0)
		{
			IntVec3 position = pylonsList.RandomElement().Position;
			WeatherEvent_LightningStrike newEvent = new WeatherEvent_LightningStrike(base.Map, position);
			base.Map.weatherManager.eventHandler.AddEvent(newEvent);
		}
	}

	public void FinishPowerRerouting()
	{
		SetFaction(Faction.OfPlayer);
		string text = "success_reroute".Translate();
		Find.LetterStack.ReceiveLetter("Rerouting".Translate(), text, LetterDefOf.PositiveEvent, new TargetInfo(base.Position, base.Map));
		reverseEngineeringState = ReverseEngineeringState.PowerRerouted;
	}

	public void FinishWeatherControllerExtraction()
	{
		Map currentMap = Find.CurrentMap;
		string text = "success_extract".Translate();
		Find.LetterStack.ReceiveLetter("Extraction".Translate(), text, LetterDefOf.PositiveEvent, new TargetInfo(base.Position, currentMap));
		Destroy(DestroyMode.Deconstruct);
		GenSpawn.Spawn(ThingMaker.MakeThing(ThingDefOfLocal.WeatherControllerCore), base.Position, currentMap);
		if (Find.ResearchManager.GetProject().defName.Contains("ResearchSkywrathController") != Find.ResearchManager.GetProject().IsFinished)
		{
			ResearchProjectDef researchSkywrathController = ResearchProjectDefOfLocal.ResearchSkywrathController;
			Find.ResearchManager.SetCurrentProject(researchSkywrathController);
			Find.ResearchManager.FinishProject(researchSkywrathController);
		}
		if (!invasionIsDone)
		{
			string eventText = "Before_extraction".Translate();
			LaunchInvasion("Invasion".Translate(), eventText, 0.8f, 4, LetterDefOf.NegativeEvent);
		}
	}

	public void LaunchInvasion(string eventTitle, string eventText, float raidPointsFactor, int dropsNumber, LetterDef letterDef)
	{
		LaunchInvasion(eventTitle, eventText, raidPointsFactor, dropsNumber, letterDef, IntVec3.Invalid);
	}

	public void LaunchInvasion(string eventTitle, string eventText, float raidPointsFactor, int dropsNumber, LetterDef letterDef, IntVec3 spawnPosition)
	{
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		invasionIsDone = true;
		float wealthTotal = base.Map.wealthWatcher.WealthTotal;
		int num = (from Pawn pwn in base.Map.mapPawns.AllPawns
			where pwn.RaceProps.Humanlike && pwn.Faction == Faction.OfPlayer
			select pwn).ToList().Count();
		float num2 = (wealthTotal / 15000f + (float)num) * 80f;
		int value = Rand.Int;
		IncidentParms incidentParms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, base.Map);
		incidentParms.forced = true;
		incidentParms.faction = Faction.OfMechanoids;
		incidentParms.points = num2 * 2f;
		incidentParms.pawnGroupMakerSeed = value;
		incidentParms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
		incidentParms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeDrop;
		incidentParms.spawnCenter = base.Position;
		incidentParms.raidNeverFleeIndividual = true;
		incidentParms.podOpenDelay = 800;
		if (dropsNumber > 0)
		{
			incidentParms.points *= raidPointsFactor / (float)dropsNumber;
			if (incidentParms.points < 1500f)
			{
				incidentParms.points = 1500f;
			}
			for (int num3 = 0; num3 < dropsNumber; num3++)
			{
				float num4 = incidentParms.points;
				if (spawnPosition.IsValid)
				{
					incidentParms.spawnCenter = spawnPosition;
				}
				else
				{
					RCellFinder.TryFindRandomPawnEntryCell(out incidentParms.spawnCenter, base.Map, 0f);
				}
				List<Pawn> list = new List<Pawn>();
				while (num4 >= PawnKindDefOfLocal.Mech_Scyther.combatPower)
				{
					if (!DropCellFinder.TryFindDropSpotNear(incidentParms.spawnCenter, base.Map, out var result, allowFogged: false, canRoofPunch: true))
					{
						continue;
					}
					Faction ofMechanoids = Faction.OfMechanoids;
					Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Mech_Scyther, ofMechanoids);
					num4 -= PawnKindDefOfLocal.Mech_Scyther.combatPower;
					if (Rand.Value >= 0.6f)
					{
						int num5 = Rand.Range(0, 100);
						if (num5 >= 0 && num5 < 50)
						{
							pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Mech_CentipedeBlaster, ofMechanoids);
							num4 -= (float)(int)PawnKindDefOfLocal.Mech_CentipedeBlaster.combatPower;
						}
						if (num5 >= 50 && num5 < 80)
						{
							pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Mech_CentipedeGunner, ofMechanoids);
							num4 -= (float)(int)PawnKindDefOfLocal.Mech_CentipedeGunner.combatPower;
						}
						if (num5 >= 80 && num5 <= 100)
						{
							pawn = PawnGenerator.GeneratePawn(PawnKindDefOfLocal.Mech_CentipedeBurner, ofMechanoids);
							num4 -= (float)(int)PawnKindDefOfLocal.Mech_CentipedeBurner.combatPower;
						}
					}
					list.Add(pawn);
					DropPodUtility.MakeDropPodAt(result, base.Map, new ActiveTransporterInfo
					{
						SingleContainedThing = pawn,
						openDelay = 800,
						leaveSlag = true
					}, (Faction)null);
				}
				LordJob_AssaultColony lordJob = new LordJob_AssaultColony(Faction.OfMechanoids, canKidnap: false, canTimeoutOrFlee: false, sappers: false, useAvoidGridSmart: false, canSteal: false);
				LordMaker.MakeNewLord(Faction.OfMechanoids, lordJob, base.Map, list);
				foreach (Pawn item in list)
				{
					Lord lord = item.GetLord();
					if (lord != null)
					{
						LordToil lordToil = new LordToil_AssaultColony();
						lordToil.lord = lord;
						lord.GotoToil(lordToil);
						StateGraph graph = lord.Graph;
						if (graph != null)
						{
							graph.AddToil(lordToil);
							Transition transition = new Transition(lordToil, lordToil, canMoveToSameState: true);
							transition.AddTrigger(new Trigger_PawnLost());
							graph.AddTransition(transition);
						}
					}
					if (item.mindState.duty == null)
					{
						item.mindState.duty = new PawnDuty(DutyDefOf.AssaultColony);
					}
				}
			}
		}
		Find.LetterStack.ReceiveLetter(eventTitle, eventText, letterDef, this);
	}

	public void CheckIfBuildingIsAttacked()
	{
		if (HitPoints < base.MaxHitPoints)
		{
			string eventText = "attack".Translate();
			LaunchInvasion("Invasion".Translate(), eventText, 1f, 1, LetterDefOf.NegativeEvent, InteractionCell);
		}
	}

	public virtual bool ClaimableBy(Faction faction, StringBuilder reason = null)
	{
		return false;
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn pawn)
	{
		new List<FloatMenuOption>();
		if (pawn.Dead || pawn.Downed || pawn.IsBurning())
		{
			yield return new FloatMenuOption("Cannot_use_incapacitated".Translate(), null);
			yield break;
		}
		if (!pawn.CanReserve(this))
		{
			yield return new FloatMenuOption("Cannot_use_reserved".Translate(), null);
			yield break;
		}
		if (!pawn.CanReach(this, PathEndMode.ClosestTouch, Danger.Some))
		{
			yield return new FloatMenuOption("Cannot_use_no_path".Translate(), null);
			yield break;
		}
		switch (reverseEngineeringState)
		{
		case ReverseEngineeringState.BuildingNotApproched:
		{
			Action action10 = delegate
			{
				Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_ScoutStrangeArtifact, this);
				pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			};
			yield return new FloatMenuOption("Scoutstrangeartifact".Translate(), action10);
			break;
		}
		case ReverseEngineeringState.BuildingNotSecured:
		{
			Action action3 = delegate
			{
				Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_SecureStrangeArtifact, this);
				pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			};
			yield return new FloatMenuOption("Securestrangeartifact".Translate(), action3);
			break;
		}
		case ReverseEngineeringState.Studying:
			if (pawn.drafter.Drafted)
			{
				yield break;
			}
			if (studyIsPaused)
			{
				Action action4 = delegate
				{
					studyIsPaused = false;
					if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 5)
					{
						Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_StudyStrangeArtifact, this);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					}
					else
					{
						Messages.Message(string.Concat(pawn.Name.ToStringShort + "noskill_study".Translate(), 5.ToString()) + "request_study".Translate(), MessageTypeDefOf.RejectInput);
						pawn.jobs.StopAll(ifLayingKeepLaying: true);
					}
				};
				yield return new FloatMenuOption("Startstudy".Translate(), action4);
			}
			else
			{
				Action action5 = delegate
				{
					studyIsPaused = true;
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				};
				yield return new FloatMenuOption("Pausestudy".Translate(), action5);
			}
			break;
		case ReverseEngineeringState.StudyCompleted:
		{
			if (pawn.drafter.Drafted)
			{
				yield break;
			}
			Action action6 = delegate
			{
				reroutingIsPaused = false;
				reverseEngineeringState = ReverseEngineeringState.ReroutingPower;
				if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 8)
				{
					Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_ReroutePower, this);
					pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
				}
				else
				{
					Messages.Message(string.Concat(pawn.Name.ToStringShort + "noskill_rer".Translate(), 8.ToString()) + "request_rer".Translate(), MessageTypeDefOf.RejectInput);
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				}
			};
			yield return new FloatMenuOption("reroute_power".Translate(), action6);
			Action action7 = delegate
			{
				extractionIsPaused = false;
				reverseEngineeringState = ReverseEngineeringState.ExtractingWeatherController;
				if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 10)
				{
					Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_ExtractWeatherController, this);
					pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
				}
				else
				{
					Messages.Message(string.Concat(pawn.Name.ToStringShort + "request_ext".Translate(), 10.ToString()) + "request_ext".Translate(), MessageTypeDefOf.RejectInput);
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				}
			};
			yield return new FloatMenuOption("Extractweathercontroller_2".Translate(), action7);
			break;
		}
		case ReverseEngineeringState.ReroutingPower:
			if (pawn.drafter.Drafted)
			{
				yield break;
			}
			if (reroutingIsPaused)
			{
				Action action8 = delegate
				{
					reroutingIsPaused = false;
					if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 8)
					{
						Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_ReroutePower, this);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					}
					else
					{
						Messages.Message(string.Concat(pawn.Name.ToStringShort + "noskill_net".Translate(), 8.ToString()) + "request_net".Translate(), MessageTypeDefOf.RejectInput);
						pawn.jobs.StopAll(ifLayingKeepLaying: true);
					}
				};
				yield return new FloatMenuOption("Reroutepowernetwork".Translate(), action8);
			}
			else
			{
				Action action9 = delegate
				{
					reroutingIsPaused = true;
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				};
				yield return new FloatMenuOption("Pausepowerrerouting".Translate(), action9);
			}
			break;
		case ReverseEngineeringState.ExtractingWeatherController:
			if (pawn.drafter.Drafted)
			{
				yield break;
			}
			if (extractionIsPaused)
			{
				Action action = delegate
				{
					extractionIsPaused = false;
					if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 10)
					{
						Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_ReroutePower, this);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					}
					else
					{
						Messages.Message(string.Concat(pawn.Name.ToStringShort + "noskill".Translate(), 10.ToString()) + "request".Translate(), MessageTypeDefOf.RejectInput);
						pawn.jobs.StopAll(ifLayingKeepLaying: true);
					}
				};
				yield return new FloatMenuOption("Extractweathercontroller".Translate(), action);
			}
			else
			{
				Action action2 = delegate
				{
					extractionIsPaused = true;
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				};
				yield return new FloatMenuOption("Pauseweathercontrollerextraction".Translate(), action2);
			}
			break;
		}
		if (reverseEngineeringState >= ReverseEngineeringState.StudyCompleted && !invasionIsDone)
		{
			Action action11 = delegate
			{
				Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_DisableBeacon, this);
				pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			};
			yield return new FloatMenuOption("Disablebeacon".Translate(), action11);
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		int num = 700000200;
		List<Gizmo> list = new List<Gizmo>();
		if (reverseEngineeringState >= ReverseEngineeringState.StudyCompleted)
		{
			Command_Action command_Action = new Command_Action();
			command_Action.icon = displayStudyReportIcon;
			command_Action.defaultDesc = "Displaystudyreport".Translate();
			command_Action.defaultLabel = "Displaystudyreport".Translate();
			command_Action.activateSound = SoundDefOf.Click;
			command_Action.action = DisplayStudyReport;
			command_Action.groupKey = num + 1;
			list.Add(command_Action);
		}
		return list;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		if (reverseEngineeringState == ReverseEngineeringState.Studying)
		{
			string text = "";
			if (studyIsPaused)
			{
				text = "paused".Translate();
			}
			float num = (float)studyCounter / 100f * 100f;
			stringBuilder.AppendLine().Append("Studyprogress".Translate() + text + ": " + num.ToString("F0") + " %");
		}
		else if (reverseEngineeringState == ReverseEngineeringState.ReroutingPower)
		{
			string text2 = "";
			if (reroutingIsPaused)
			{
				text2 = "paused".Translate();
			}
			float num2 = (float)reroutingCounter / 100f * 100f;
			stringBuilder.AppendLine().Append("Reroutingprogress".Translate() + text2 + ": " + num2.ToString("F0") + " %");
		}
		else if (reverseEngineeringState == ReverseEngineeringState.ExtractingWeatherController)
		{
			string text3 = "";
			if (extractionIsPaused)
			{
				text3 = "paused".Translate();
			}
			float num3 = (float)extractionCounter / 100f * 100f;
			stringBuilder.AppendLine().Append("Extraction progress" + text3 + ": " + num3.ToString("F0") + " %");
		}
		return stringBuilder.ToString();
	}

	public void DisplayStudyReport()
	{
		DisplayStudyReport("");
	}

	public void DisplayStudyReport(string studyReportHeader)
	{
		string text = studyReportHeader + "studyreport".Translate() + base.Position.ToString() + "observation".Translate();
		Find.LetterStack.ReceiveLetter("Studyreportrec".Translate(), text, LetterDefOf.NegativeEvent, new TargetInfo(base.Position, base.Map));
	}

	public string GetStateAsString(TerraformerState state)
	{
		string result = "";
		switch (state)
		{
		case TerraformerState.Idle:
			result = "idlestate".Translate();
			break;
		case TerraformerState.Landing:
			result = "landingstate".Translate();
			break;
		case TerraformerState.DeployingPylon:
			result = "DeployingPylon".Translate();
			break;
		case TerraformerState.StartingGenerator:
			result = "StartingGenerator".Translate();
			break;
		case TerraformerState.Harnessingpower:
			result = "HarnessingPower".Translate();
			break;
		case TerraformerState.StoppingGenerator:
			result = "StoppingGenerator".Translate();
			break;
		case TerraformerState.DeployingLightTurrets:
			result = "DeployingLightTurrets".Translate();
			break;
		case TerraformerState.DeployingHeavyTurrets:
			result = "DeployingHeavyTurrets".Translate();
			break;
		}
		return result;
	}

	public void ComputeDrawingParameters()
	{
		generatorAngleInDegrees += generatorAngleIncrementPerTickInDegrees;
		if (generatorIsStarted && (double)Rand.Value < 0.015)
		{
			FleckMaker.Static(base.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.Blueprint) + Gen.RandomHorizontalVector(0.6f), base.Map, FleckDefOf.ExplosionFlash, 3f);
		}
	}

	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		generatorMatrix.SetTRS(base.DrawPos + Altitudes.AltIncVect + new Vector3(0f, 0.1f, 0f), generatorAngleInDegrees.ToQuat(), generatorScale);
		Graphics.DrawMesh(MeshPool.plane10, generatorMatrix, generatorTexture, 0);
	}
}


