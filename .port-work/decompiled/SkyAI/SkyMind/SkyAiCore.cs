using System;
using UnityEngine;
using Verse;

namespace SkyMind;

public class SkyAiCore : Mod
{
	public static string modVersion = "1.7";

	public static bool shouldClearData = false;

	public static Settings Settings;

	public static SkyAiCore Instance { get; private set; }

	public SkyAiCore(ModContentPack content)
		: base(content)
	{
		Instance = this;
		DateTime now = DateTime.Now;
		Settings = GetSettings<Settings>();
		HarmonyBase.InitPatches();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			TexturesLoader.InitTextures();
		});
		if (ShouldUpdateModVersion(Settings.modVersion))
		{
			shouldClearData = true;
			Settings.modVersion = modVersion;
			Settings.Write();
		}
		if (ModLister.GetActiveModWithIdentifier("skyarkhangel.darkestnight") != null)
		{
			Settings.DarknestNightEnabled = true;
		}
		if (ModLister.GetActiveModWithIdentifier("skyarkhangel.HSK") == null)
		{
			Log.ErrorOnce("HSK SkyAI: Core SK is not found. This will lead to game errors. ", 616233263);
		}
		if (ModLister.GetActiveModWithIdentifier("CETeam.CombatExtended") == null)
		{
			Log.ErrorOnce("HSK SkyAI: Combat Extended is not found. This will lead to game errors.", 616233264);
		}
		Log.Message($"HSK SkyAI Project loaded :: Finished patching for {(DateTime.Now - now).TotalMilliseconds} ms");
	}

	public static bool ShouldUpdateModVersion(string version)
	{
		if (!modVersion.Equals(version))
		{
			return true;
		}
		return false;
	}

	public override void WriteSettings()
	{
		base.WriteSettings();
	}

	public static bool SelectedPawnDebug(Pawn pawn)
	{
		if (Find.Selector.SingleSelectedThing is Pawn pawn2 && pawn2 == pawn)
		{
			return true;
		}
		return false;
	}

	public override string SettingsCategory()
	{
		return "SkyAI Mod";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Settings.DoWindowContents(inRect);
	}
}

