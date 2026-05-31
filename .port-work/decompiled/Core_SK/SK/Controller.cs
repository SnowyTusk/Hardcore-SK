using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using CombatExtended;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Controller : Mod
{
	public static int startYear = 2100;

	public static ProjectSettings Settings;

	public static bool debugTargets = false;

	public static bool debugPath = false;

	public static int flashCellDelay = 350;

	private static Queue<Func<string>> ErrorcheckQueue = new Queue<Func<string>>();

	private static Queue<Action> OptionalPatchQueue = new Queue<Action>();

	public readonly BackCompatibility_hsk converter = new BackCompatibility_hsk();

	public static Controller Instance { get; private set; }

	public Controller(ModContentPack content)
		: base(content)
	{
		Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
		Instance = this;
		Settings = GetSettings<ProjectSettings>();
		ErrorcheckQueue.Enqueue(PlaceWorker);
		ErrorcheckQueue.Enqueue(DefaultStuff);
		ErrorcheckQueue.Enqueue(DuplicateCompReportWorkspeed);
		DateTime now = DateTime.Now;
		HarmonyBase.InitPatches();
		if (ModsConfig.ActiveModsInLoadOrder.Any((ModMetaData mod) => mod.Name.Contains("ModStreamer")))
		{
			Settings.makeIncidentDesperate = true;
		}
		ModPatches.Init();
		Log.Message($"HSK Core {Assembly.GetExecutingAssembly().GetName().Version} loaded :: Finished patching for {(DateTime.Now - now).TotalMilliseconds} ms");
		List<BackCompatibilityConverter> obj = AccessTools.StaticFieldRefAccess<List<BackCompatibilityConverter>>(typeof(BackCompatibility), "conversionChain");
		obj.Insert(obj.Count - 2, converter);
		LongEventHandler.QueueLongEvent((Action)ErrorCheck, "ErrorCheck", false, (Action<Exception>)null, true, false, (Action)null);
		LongEventHandler.QueueLongEvent((Action)InitSkillDecay, "InitSkillDecay", false, (Action<Exception>)null, true, false, (Action)null);
	}

	public override string SettingsCategory()
	{
		return "HSK Core";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		GetSettings<ProjectSettings>().DoWindowContents(inRect);
	}

	public override void WriteSettings()
	{
		base.WriteSettings();
	}

	public static void AddErrorCheckFunc(Func<string> func)
	{
		ErrorcheckQueue.Enqueue(func);
	}

	public static bool SelectedPawnDebug(Pawn pawn)
	{
		if (Find.Selector.SingleSelectedThing is Pawn pawn2 && pawn2 == pawn)
		{
			return true;
		}
		return false;
	}

	internal void OnRimworldShowMainMenu()
	{
		if (LanguageDatabase.activeLanguage.FriendlyNameNative.Equals("Русский"))
		{
			LanguageInfoUI.Open();
		}
	}

	private void InitSkillDecay()
	{
		if (!Settings.skillDecayExtensionsList.NullOrEmpty())
		{
			foreach (SkillDecayExtension skillDecayExtensions in Settings.skillDecayExtensionsList)
			{
				SkillDef named = DefDatabase<SkillDef>.GetNamed(skillDecayExtensions.skillDef, errorOnFail: false);
				if (!Settings.skillDecayExtensions.ContainsKey(named))
				{
					Settings.skillDecayExtensions.Add(named, skillDecayExtensions);
				}
			}
		}
		if (Settings.skillDecayExtensions.Keys.Count >= DefDatabase<SkillDef>.AllDefs.Count())
		{
			return;
		}
		foreach (SkillDecayExtension skillDecayExtension in ConfigDefOf.Config.skillDecayExtensions)
		{
			SkillDef named2 = DefDatabase<SkillDef>.GetNamed(skillDecayExtension.skillDef, errorOnFail: false);
			if (!Settings.skillDecayExtensions.ContainsKey(named2))
			{
				Settings.skillDecayExtensions.Add(named2, skillDecayExtension);
			}
		}
	}

	private string PlaceWorker()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		stringBuilder.AppendLine("Checking turrets that will throw NRE when trying to replace them (they inherit from TurretBase directly or indirectly, while their verbclass is not Verb_ShootCE or Verb_Shoot or derived from Verb_Spray):");
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.thingClass == typeof(Building_TurretGunCE)))
		{
			if (item.building?.turretGunDef?.Verbs?.Find((VerbProperties v) => v.verbClass == typeof(Verb_Shoot) || typeof(Verb_Spray).IsAssignableFrom(v.verbClass) || v.verbClass == typeof(Verb_ShootCE)) != null)
			{
				continue;
			}
			List<Type> placeWorkers = item.placeWorkers;
			if (placeWorkers != null && placeWorkers.Count > 0 && item.placeWorkers.Any((Type x) => x == typeof(PlaceWorker_ShowTurretRadius)))
			{
				item.placeWorkers.RemoveAll((Type x) => x == typeof(PlaceWorker_ShowTurretRadius));
				item.PlaceWorkers.RemoveAll((PlaceWorker x) => x.GetType() == typeof(PlaceWorker_ShowTurretRadius));
				stringBuilder.AppendLine(" - " + item.defName + " (" + item.modContentPack.Name + ")");
				num++;
			}
		}
		stringBuilder.AppendLine("Please either make sure it's inherited from TurretMortarBase, or set your own placeworker list with Inherit=False.");
		if (num <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	private string DefaultStuff()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		stringBuilder.AppendLine("Checking for default stuffs:");
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.MadeFromStuff))
		{
			try
			{
				if (GenStuff.AllowedStuffsFor(item).EnumerableNullOrEmpty())
				{
					stringBuilder.AppendLine(" - " + item.defName + " (" + item.modContentPack.Name + ")");
					num++;
				}
			}
			catch
			{
				stringBuilder.AppendLine(" - " + item.defName + " (" + item.modContentPack.Name + ")");
				num++;
			}
		}
		stringBuilder.AppendLine("Please set allowed stuffs for these defs.");
		if (num <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	private string DuplicateCompReportWorkspeed()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		stringBuilder.AppendLine("Checking for duplicate CompProperties_ReportWorkSpeed:");
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.comps.Count((CompProperties compProperties) => compProperties.GetType() == typeof(CompProperties_ReportWorkSpeed)) > 1))
		{
			item.comps.RemoveDuplicates((CompProperties x, CompProperties y) => x.GetType() == typeof(CompProperties_ReportWorkSpeed) && y.GetType() == typeof(CompProperties_ReportWorkSpeed));
			stringBuilder.AppendLine(" - " + item.defName + " (" + item.modContentPack.Name + ")");
			num++;
		}
		stringBuilder.AppendLine("Please remove duplicates.");
		if (num <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	private void ErrorCheck()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Log.Message("HSK Core :: Beginning Error Check...");
		while (ErrorcheckQueue.Count > 0)
		{
			string value = ErrorcheckQueue.Dequeue()();
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.AppendLine(value);
			}
		}
		if (stringBuilder.Length > 0)
		{
			Log.Error(stringBuilder.ToString());
		}
		Log.Message("HSK Core :: Error Check Finished.");
	}
}


