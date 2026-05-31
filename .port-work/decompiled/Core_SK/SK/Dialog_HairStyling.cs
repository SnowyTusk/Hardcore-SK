using System.Collections.Generic;
using RimWorld;
using SK.ColorPicker;
using UnityEngine;
using Verse;

namespace SK;

[StaticConstructorOnStartup]
public class Dialog_HairStyling : Window
{
	public enum GraphicSlotGroup
	{
		Invalid = -1,
		Body,
		OnSkinOnLegs,
		OnSkin,
		Middle,
		Shell,
		Head,
		Hair,
		Overhead
	}

	public class Apparel
	{
		public Thing thing;

		public Graphic graphic;

		public Texture2D icon;

		public Color color = Color.white;

		private float yOffset;

		public bool Valid => thing != null;

		public Apparel()
		{
			thing = null;
			graphic = null;
			icon = null;
			yOffset = 0f;
		}

		public Apparel(Thing thing, Graphic graphic, Texture2D icon, Color color, float yOffset)
		{
			this.thing = thing;
			this.graphic = graphic;
			this.icon = icon;
			this.color = color;
			this.yOffset = yOffset;
		}

		public void Draw(Rect rect)
		{
			if (Valid && graphic != null)
			{
				Rect position = new Rect(rect.x, rect.y + yOffset, rect.width, rect.height);
				GUI.color = color;
				GUI.DrawTexture(position, graphic.MatSouth.mainTexture);
				GUI.color = Color.white;
			}
		}

		public void DrawIcon(Rect rect)
		{
			if (Valid && icon != null)
			{
				GUI.color = color;
				GUI.DrawTexture(rect, icon);
				GUI.color = Color.white;
			}
		}
	}

	private static string _title;

	private static float _titleHeight;

	private static float _previewSize;

	private static float _iconSize;

	private static Texture2D _icon;

	private static float _margin;

	private static float _listWidth;

	private static int _columns;

	private static float _entrySize;

	private static Texture2D _nameBackground;

	private static List<HairDef> _hairDefs;

	private static Pawn pawn;

	private static Apparel[] Apparels;

	private static HairDef _newHair;

	private static HairDef originalHair;

	private static Color _newColour;

	private static Color originalColour;

	private static ColorWrapper colourWrapper;

	private Vector2 _scrollPosition = Vector2.zero;

	public static Texture2D clothico;

	public HairDef newHair
	{
		get
		{
			return _newHair;
		}
		set
		{
			_newHair = value;
			SetGraphicSlot(GraphicSlotGroup.Hair, pawn, HairGraphic(value), pawn.def.uiIcon, newColour);
		}
	}

	public Color newColour
	{
		get
		{
			return _newColour;
		}
		set
		{
			_newColour = value;
			Apparels[6].color = value;
		}
	}

	public override Vector2 InitialSize => new Vector2(_previewSize + _margin + _listWidth + 36f, 40f + _previewSize * 2f + _margin * 3f + 38f + 36f);

	static Dialog_HairStyling()
	{
		clothico = ContentFinder<Texture2D>.Get("UI/ClothIcon");
		_title = "ClutterHairStylerTitle".Translate();
		_titleHeight = 40f;
		_previewSize = 100f;
		_iconSize = 24f;
		_icon = clothico;
		_margin = 6f;
		_listWidth = 200f;
		_columns = 4;
		_entrySize = _listWidth / (float)_columns;
		_nameBackground = SolidColorMaterials.NewSolidColorTexture(new Color(0f, 0f, 0f, 0.3f));
		_hairDefs = DefDatabase<HairDef>.AllDefsListForReading;
	}

	public Dialog_HairStyling(Pawn p)
	{
		absorbInputAroundWindow = false;
		forcePause = true;
		closeOnClickedOutside = false;
		pawn = p;
		originalColour = (_newColour = pawn.story.HairColor);
		colourWrapper = new ColorWrapper(newColour);
		_newHair = (originalHair = pawn.story.hairDef);
		Apparels = new Apparel[8];
		for (int i = 0; i < 8; i++)
		{
			Apparels[i] = new Apparel();
		}
		SetGraphicSlot(GraphicSlotGroup.Body, pawn, GraphicDatabase.Get<Graphic_Multi>(pawn.story.bodyType.bodyNakedGraphicPath, ShaderDatabase.CutoutSkin, Vector2.one, pawn.story.SkinColor), pawn.def.uiIcon, pawn.story.SkinColor);
		SetGraphicSlot(GraphicSlotGroup.Head, pawn, GraphicDatabase.Get<Graphic_Multi>(pawn.story.headType.graphicPath, ShaderDatabase.CutoutSkin, Vector2.one, pawn.story.SkinColor), pawn.def.uiIcon, pawn.story.SkinColor);
		SetGraphicSlot(GraphicSlotGroup.Hair, pawn, HairGraphic(pawn.story.hairDef), pawn.def.uiIcon, pawn.story.HairColor);
		foreach (RimWorld.Apparel item in pawn.apparel.WornApparel)
		{
			GraphicSlotGroup slotForApparel = GetSlotForApparel(item);
			if (slotForApparel != GraphicSlotGroup.Invalid)
			{
				SetGraphicSlot(slotForApparel, item, ApparelGraphic(item.def, pawn.story.bodyType), item.def.uiIcon, item.DrawColor);
			}
		}
	}

	public override void PostOpen()
	{
		windowRect.x -= (windowRect.width - _margin) / 2f;
	}

	public override void PreClose()
	{
		while (Find.WindowStack.TryRemove(typeof(Dialog_ColorPicker), doCloseSound: false))
		{
		}
	}

	private Graphic HairGraphic(HairDef def)
	{
		if (def.texPath != null)
		{
			return GraphicDatabase.Get<Graphic_Multi>(def.texPath, ShaderDatabase.Cutout, new Vector2(38f, 38f), Color.white, Color.white);
		}
		return null;
	}

	private Graphic ApparelGraphic(ThingDef def, BodyTypeDef bodyType)
	{
		if (def.apparel == null || def.apparel.wornGraphicPath.NullOrEmpty())
		{
			return null;
		}
		return GraphicDatabase.Get<Graphic_Multi>((def.apparel.LastLayer != ApparelLayerDefOf.Overhead) ? (def.apparel.wornGraphicPath + "_" + bodyType.ToString()) : def.apparel.wornGraphicPath, ShaderDatabase.Cutout, new Vector2(38f, 38f), Color.white, Color.white);
	}

	private void SetGraphicSlot(GraphicSlotGroup slotIndex, Thing newThing, Graphic newGraphic, Texture2D newIcon, Color newColor)
	{
		Apparels[(int)slotIndex] = new Apparel(newThing, newGraphic, newIcon, newColor, (slotIndex < GraphicSlotGroup.Head) ? 0f : (-16f));
	}

	private GraphicSlotGroup GetSlotForApparel(Thing apparel)
	{
		ApparelProperties apparel2 = apparel.def.apparel;
		ApparelLayerDef lastLayer = apparel2.LastLayer;
		if (lastLayer == ApparelLayerDefOf.OnSkin)
		{
			if (apparel2.bodyPartGroups.Count == 1 && apparel2.bodyPartGroups[0].Equals((object)BodyPartGroupDefOf.Legs))
			{
				return GraphicSlotGroup.OnSkinOnLegs;
			}
			return GraphicSlotGroup.OnSkin;
		}
		if (lastLayer == ApparelLayerDefOf.Middle)
		{
			return GraphicSlotGroup.Middle;
		}
		if (lastLayer == ApparelLayerDefOf.Shell)
		{
			return GraphicSlotGroup.Shell;
		}
		if (lastLayer == ApparelLayerDefOf.Overhead)
		{
			return GraphicSlotGroup.Overhead;
		}
		Log.Warning("Could not resolve 'LastLayer' " + lastLayer.ToString());
		return GraphicSlotGroup.Invalid;
	}

	private void DrawUI(Rect parentRect)
	{
		GUI.BeginGroup(parentRect);
		string labelShort = pawn.LabelShort;
		Vector2 vector = Text.CalcSize(labelShort);
		Rect rect = new Rect(0f, 0f, _previewSize, _previewSize);
		Rect rect2 = new Rect(0f, rect.yMax - vector.y, vector.x, vector.y);
		Rect rect3 = new Rect(0f, rect.yMax + _margin, _previewSize, _previewSize);
		Rect rect4 = new Rect(_previewSize + _margin, 0f, _listWidth, parentRect.height - _margin);
		rect2 = rect2.CenteredOnXIn(rect);
		for (int i = 0; i < 6; i++)
		{
			Apparels[i].Draw(rect);
		}
		if (Apparels[7].Valid)
		{
			Apparels[7].Draw(rect);
		}
		else if (Apparels[6].Valid)
		{
			Apparels[6].Draw(rect);
		}
		Apparels[6].Draw(rect3);
		GUI.DrawTexture(new Rect(rect2.xMin - 3f, rect2.yMin, rect2.width + 6f, rect2.height), _nameBackground);
		Widgets.Label(rect2, labelShort);
		Widgets.DrawMenuSection(rect4);
		DrawHairPicker(rect4);
		GUI.EndGroup();
	}

	private void DrawHairPicker(Rect rect)
	{
		Rect rect2 = rect.ContractedBy(1f);
		Rect rect3 = rect2;
		int num = Mathf.CeilToInt((float)_hairDefs.Count / (float)_columns);
		rect3.height = (float)num * _entrySize;
		Vector2 vector = new Vector2(_entrySize, _entrySize);
		if (rect3.height > rect2.height)
		{
			vector.x -= 16f / (float)_columns;
			vector.y -= 16f / (float)_columns;
			rect3.width -= 16f;
			rect3.height = vector.y * (float)num;
		}
		Widgets.BeginScrollView(rect2, ref _scrollPosition, rect3);
		GUI.BeginGroup(rect3);
		for (int i = 0; i < _hairDefs.Count; i++)
		{
			int num2 = i / _columns;
			int num3 = i % _columns;
			DrawHairPickerCell(rect: new Rect((float)num3 * vector.x, (float)num2 * vector.y, vector.x, vector.y), hair: _hairDefs[i]);
		}
		GUI.EndGroup();
		Widgets.EndScrollView();
	}

	private void DrawHairPickerCell(HairDef hair, Rect rect)
	{
		GUI.DrawTexture(rect, HairGraphic(hair).MatSouth.mainTexture);
		string text = hair.LabelCap;
		Widgets.DrawHighlightIfMouseover(rect);
		if (hair == newHair)
		{
			Widgets.DrawHighlightSelected(rect);
			text += "\n(selected)";
		}
		else if (hair == originalHair)
		{
			Widgets.DrawAltRect(rect);
			text += "\n(original)";
		}
		TooltipHandler.TipRegion(rect, text);
		if (Widgets.ButtonInvisible(rect, doMouseoverSound: false))
		{
			newHair = hair;
			while (Find.WindowStack.TryRemove(typeof(Dialog_ColorPicker)))
			{
			}
			Find.WindowStack.Add(new Dialog_ColorPicker(colourWrapper, delegate
			{
				newColour = colourWrapper.Color;
			}, preview: false, autoApply: true)
			{
				initialPosition = new Vector2(windowRect.xMax + _margin, windowRect.yMin),
				pickerSize = (int)(windowRect.height - 36f)
			});
		}
	}

	public override void DoWindowContents(Rect inRect)
	{
		Rect rect = new Rect(_iconSize + _margin, 0f, inRect.width - _iconSize - _margin, _titleHeight);
		Text.Font = GameFont.Medium;
		Text.Anchor = TextAnchor.MiddleLeft;
		Widgets.Label(rect, _title);
		Text.Anchor = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		GUI.DrawTexture(new Rect(0f, 0f, _iconSize, _iconSize).CenteredOnYIn(rect), _icon);
		DrawUI(new Rect(0f, _titleHeight + _margin, inRect.width, inRect.height - _titleHeight - 38f - _margin));
		DialogUtility.DoNextBackButtons(inRect, "ClutterColorChangerButtonAccept".Translate(), delegate
		{
			pawn.story.HairColor = newColour;
			pawn.story.hairDef = newHair;
			PortraitsCache.SetDirty(pawn);
			Close();
		}, delegate
		{
			Close();
		});
	}
}


