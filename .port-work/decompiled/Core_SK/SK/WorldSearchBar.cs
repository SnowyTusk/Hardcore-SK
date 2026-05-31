using System.Collections.Generic;
using System.Linq;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace SK;

internal static class WorldSearchBar
{
	private static Vector2 ScrollbarPosition;

	private static List<WorldObject> SearchResults;

	private static string SearchString;

	private static Dictionary<string, string> TruncatedNamesCache;

	private static float XPos;

	private static float YPos;

	static WorldSearchBar()
	{
		TruncatedNamesCache = new Dictionary<string, string>();
		XPos = 10f;
		YPos = 10f;
		SearchResults = new List<WorldObject>();
	}

	internal static void DrawSeachBox()
	{
		Rect rect = new Rect(XPos, YPos, 250f, 26f);
		GUI.SetNextControlName("WorldSearchBox");
		string text = TextEntryWithPlaceHolder(rect, SearchString, "SearchLabel".Translate());
		if (text != SearchString)
		{
			SearchString = text;
			UpdateSearchResults();
		}
		DrawResults();
	}

	private static void Clear()
	{
		SearchString = string.Empty;
	}

	private static void DrawResults()
	{
		if (SearchResults == null || SearchResults.Count <= 0)
		{
			return;
		}
		float y = YPos + 30f;
		Rect rect = new Rect(XPos, y, 250f, (float)UI.screenHeight - 240f);
		Rect rect2 = rect.ContractedBy(4f);
		rect2.width -= 8f;
		rect2.height = (float)SearchResults.Count * 32f;
		Listing_Standard listing_Standard = new Listing_Standard(GameFont.Tiny);
		Widgets.BeginScrollView(rect, ref ScrollbarPosition, rect2);
		listing_Standard.Begin(rect2);
		foreach (WorldObject item in SearchResults.OrderBy((WorldObject i) => i.Label))
		{
			string format = "{0} [{1}]";
			object arg = item?.Label;
			object arg2 = item?.Faction?.Name;
			if (listing_Standard.ButtonText(string.Format(format, arg, arg2).Truncate(rect2.width, TruncatedNamesCache)))
			{
				CameraJumper.TryJumpAndSelect(item);
			}
		}
		listing_Standard.End();
		Widgets.EndScrollView();
	}

	private static void UpdateSearchResults()
	{
		TruncatedNamesCache.Clear();
		if (SearchString.NullOrEmpty())
		{
			SearchResults.Clear();
			return;
		}
		string searchStringLowered = SearchString.ToLower();
		SearchResults = Current.Game.World.worldObjects.AllWorldObjects.FindAll((WorldObject obj) => !obj.Label.NullOrEmpty() && (obj.Label.ReplaceDiacritics().ToLower().Contains(searchStringLowered) || (obj.Faction != null && obj.Faction.Name.ReplaceDiacritics().ToLower().Contains(searchStringLowered))));
	}

	public static string TextEntryWithPlaceHolder(Rect rect, string text, string placeholderText, bool showClearButton = true)
	{
		if (text == null)
		{
			text = string.Empty;
		}
		float num = rect.height - 4f;
		Rect butRect = new Rect(rect.xMax - num - 4f, rect.y + 2f, num, num);
		if (showClearButton && Widgets.ButtonImage(butRect, Widgets.CheckboxOffTex, Color.white / 1.35f, Color.white))
		{
			text = string.Empty;
		}
		GUI.color = Color.white;
		if (text == string.Empty)
		{
			TextAnchor anchor = Text.Anchor;
			Text.Anchor = TextAnchor.LowerLeft;
			Rect position = rect;
			position.x += 5f;
			position.y += 3f;
			GUI.Label(position, placeholderText);
			Text.Anchor = anchor;
		}
		return GUI.TextField(rect, text, Text.CurTextFieldStyle);
	}
}


