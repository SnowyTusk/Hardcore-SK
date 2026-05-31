using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SK;

[StaticConstructorOnStartup]
internal class Building_OffWorldStargate : Building
{
	public enum ReverseEngineeringState
	{
		Studying,
		StudyCompleted
	}

	public static bool studyIsCompleted;

	public ReverseEngineeringState reverseEngineeringState;

	public const int minResearchLevelToStudyArtifact = 5;

	public int studyCounter;

	public const int studyCounterTargetValue = 100;

	public bool studyIsPaused = true;

	public const int minResearchLevelToReroutePower = 8;

	private static Texture2D displayStudyReportIcon;

	private List<Thing> listOfBufferThings = new List<Thing>();

	private static Texture2D UI_GATE_IN;

	private string FileLocationPrimary;

	private string FileLocationSecondary;

	private bool canRecall;

	static Building_OffWorldStargate()
	{
		UI_GATE_IN = ContentFinder<Texture2D>.Get("UI/StargateGUI-In");
		displayStudyReportIcon = ContentFinder<Texture2D>.Get("UI/Commands/CommandButton_DisplayStudyReport");
	}

	public override void SpawnSetup(Map map, bool respawningAfterLoad)
	{
		base.SpawnSetup(map, respawningAfterLoad);
		if (def is StargateThingDef)
		{
			FileLocationPrimary = ((StargateThingDef)def).FileLocationPrimary;
			FileLocationSecondary = ((StargateThingDef)def).FileLocationSecondary;
		}
		else
		{
			Log.Error("Stargate definition not of type StargateThingDef");
		}
		if (string.IsNullOrEmpty(FileLocationPrimary))
		{
			FileLocationPrimary = GenFilePaths.SaveDataFolderPath + "\\Stargate\\Stargate.xml";
			if (!Directory.Exists(GenFilePaths.SaveDataFolderPath + "\\Stargate\\"))
			{
				Directory.CreateDirectory(GenFilePaths.SaveDataFolderPath + "\\Stargate\\");
			}
		}
		if (string.IsNullOrEmpty(FileLocationSecondary))
		{
			FileLocationSecondary = GenFilePaths.SaveDataFolderPath + "\\Stargate\\StargateBackup.xml";
			if (!Directory.Exists(GenFilePaths.SaveDataFolderPath + "\\Stargate\\"))
			{
				Directory.CreateDirectory(GenFilePaths.SaveDataFolderPath + "\\Stargate\\");
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref listOfBufferThings, "listOfBufferThings", LookMode.Deep);
		Scribe_Values.Look(ref studyCounter, "studyCounter", 0);
		Scribe_Values.Look(ref studyIsPaused, "studyIsPaused", defaultValue: false);
		Scribe_Values.Look(ref studyIsCompleted, "studyIsCompleted", defaultValue: false);
		Scribe_Values.Look(ref reverseEngineeringState, "reverseEngineeringState", ReverseEngineeringState.Studying);
	}

	public override void TickRare()
	{
		base.TickRare();
		if (File.Exists(FileLocationPrimary) && base.Faction != null && base.Faction == Faction.OfPlayer)
		{
			canRecall = true;
		}
		else
		{
			canRecall = false;
		}
	}

	public override IEnumerable<Gizmo> GetGizmos()
	{
		if (reverseEngineeringState < ReverseEngineeringState.StudyCompleted)
		{
			yield break;
		}
		int groupKeyBase = 700000200;
		if (canRecall)
		{
			Command_Action command_Action = new Command_Action();
			command_Action.action = delegate
			{
				StargateRecall();
			};
			command_Action.icon = UI_GATE_IN;
			command_Action.defaultLabel = "RecallSGLabel".Translate();
			command_Action.defaultDesc = "RecallSGDesc".Translate();
			command_Action.activateSound = SoundDefOf.Click;
			yield return command_Action;
		}
		Command_Action command_Action2 = new Command_Action();
		command_Action2.icon = displayStudyReportIcon;
		command_Action2.defaultDesc = "Displaystudyreport".Translate();
		command_Action2.defaultLabel = "Displaystudyreport".Translate();
		command_Action2.activateSound = SoundDefOf.Click;
		command_Action2.action = DisplayStudyReport;
		command_Action2.groupKey = groupKeyBase + 1;
		yield return command_Action2;
	}

	public void StargateRecall()
	{
		if (File.Exists(FileLocationPrimary))
		{
			Messages.Message("RecOfft".Translate(), MessageTypeDefOf.TaskCompletion);
			List<Thing> thingsToLoad = null;
			SaveThings.load(out thingsToLoad, FileLocationPrimary, this);
			List<Pawn> list = new List<Pawn>();
			foreach (Thing item in thingsToLoad)
			{
				if (item is Pawn sourcePawn && !StargateUtilities.CheatedPawn(sourcePawn))
				{
					Pawn pawn = StargateUtilities.GeneratePawnFromSource(sourcePawn, base.Map);
					pawn.SetFactionDirect(Faction.OfPlayer);
					GenPlace.TryPlaceThing((Thing)pawn, base.Position + new IntVec3(0, 0, -2), base.Map, ThingPlaceMode.Near, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Rot4?)null);
					list.Add(pawn);
				}
			}
			StargateUtilities.UpdateRelationsBetweenLists(thingsToLoad, list);
			thingsToLoad.Clear();
			base.Map.mapDrawer.MapMeshDirty(base.Position, MapMeshFlagDefOf.Things, regenAdjacentCells: true, regenAdjacentSections: false);
			MoveToBackup();
		}
		else
		{
			Messages.Message("OffNotFound".Translate(), MessageTypeDefOf.RejectInput);
		}
	}

	private void MoveToBackup()
	{
		if (File.Exists(FileLocationSecondary))
		{
			File.Delete(FileLocationSecondary);
		}
		if (File.Exists(FileLocationPrimary))
		{
			File.Move(FileLocationPrimary, FileLocationSecondary);
		}
		canRecall = false;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (base.Faction != null && base.Faction == Faction.OfPlayer && reverseEngineeringState == ReverseEngineeringState.Studying)
		{
			string text = "";
			if (studyIsPaused)
			{
				text = "paused".Translate();
			}
			float num = (float)studyCounter / 100f * 100f;
			stringBuilder.Append("Studyprogress".Translate() + text + ": " + num.ToString("F0") + " %");
		}
		else if (reverseEngineeringState == ReverseEngineeringState.StudyCompleted)
		{
			stringBuilder.Append(string.Concat("BufferItemsSG".Translate(), listOfBufferThings.Count.ToString()));
		}
		return stringBuilder.ToString();
	}

	public void DisplayStudyReport()
	{
		DisplayStudyReport("");
	}

	public void DisplayStudyReport(string studyReportHeader)
	{
		string text = studyReportHeader + "AncientStargate_StudyReport".Translate() + base.Position.ToString() + "AncientStargate_Observation".Translate();
		Find.LetterStack.ReceiveLetter("Studyreportrec".Translate(), text, LetterDefOf.PositiveEvent, new TargetInfo(base.Position, base.Map));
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
		case ReverseEngineeringState.Studying:
			if (pawn.drafter.Drafted)
			{
				break;
			}
			if (studyIsPaused)
			{
				Action action = delegate
				{
					studyIsPaused = false;
					if (!pawn.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled && pawn.skills.GetSkill(SkillDefOf.Intellectual).Level >= 5)
					{
						Job job = JobMaker.MakeJob(JobDefOfLocal.JobDef_StudyAncientStargate, this);
						pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
					}
					else
					{
						Messages.Message(string.Concat(pawn.Name.ToStringShort + "noskill_study".Translate(), 5.ToString()) + "request_study".Translate(), MessageTypeDefOf.RejectInput);
						pawn.jobs.StopAll(ifLayingKeepLaying: true);
					}
				};
				yield return new FloatMenuOption("Startstudy".Translate(), action);
			}
			else
			{
				Action action2 = delegate
				{
					studyIsPaused = true;
					pawn.jobs.StopAll(ifLayingKeepLaying: true);
				};
				yield return new FloatMenuOption("Pausestudy".Translate(), action2);
			}
			break;
		case ReverseEngineeringState.StudyCompleted:
			_ = pawn.drafter.Drafted;
			break;
		}
	}
}


