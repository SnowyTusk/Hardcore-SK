using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SK;

[HarmonyPatch(typeof(MainMenuDrawer), "DoTranslationInfoRect")]
internal class Patch_MainMenuDrawer_DoTranslationInfoRect
{
	private static bool Prefix(ref Rect outRect)
	{
		Vector2 scrollbarPosition = (Vector2)AccessTools.Field(typeof(MainMenuDrawer), "translationInfoScrollbarPos").GetValue(null);
		string url = (string)AccessTools.Field(typeof(MainMenuDrawer), "TranslationsContributeURL").GetValue(null);
		if (!LanguageDatabase.activeLanguage.ToString().Contains("Russian"))
		{
			return true;
		}
		Widgets.DrawWindowBackground(outRect);
		Rect rect = outRect.ContractedBy(8f);
		GUI.BeginGroup(rect);
		rect = rect.AtZero();
		Rect rect2 = new Rect(5f, rect.height - 25f, rect.width - 10f, 25f);
		rect.height -= 29f;
		Rect rect3 = new Rect(5f, rect.height - 25f, rect.width - 10f, 25f);
		rect.height -= 29f;
		Rect rect4 = new Rect(5f, rect.height - 25f, rect.width - 10f, 25f);
		rect.height -= 29f;
		Widgets.LabelScrollable(label: "Новости по переводу игры. \n\nПожалуйста, проверьте, активен ли мод coreTranslation. Добавляет Russian-SK язык со встроенным переводом ядра, специально адаптированным под HSK. \nДля комфортной игры настоятельно рекомендуем выбрать данный язык в меню выбора языка." + "\n\nС уважением, SK Team.", rect: rect, scrollbarPosition: ref scrollbarPosition, dontConsumeScrollEventsIfNoScrollbar: false, takeScrollbarSpaceEvenIfNoScrollbar: false);
		if (Widgets.ButtonText(rect4, "LearnMore".Translate()))
		{
			Application.OpenURL(url);
		}
		if (Widgets.ButtonText(rect3, "SaveTranslationReport".Translate()))
		{
			LanguageReportGenerator.SaveTranslationReport();
		}
		if (Widgets.ButtonText(rect2, "CleanupTranslationFiles".Translate()))
		{
			TranslationFilesCleaner.CleanupTranslationFiles();
		}
		GUI.EndGroup();
		return false;
	}
}


