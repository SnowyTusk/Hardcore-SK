using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace SK.ColorPicker;

public class Dialog_ColorPicker : Window
{
	private enum controls
	{
		colorPicker,
		huePicker,
		alphaPicker,
		none
	}

	public class ColorPresets
	{
		private static List<Color> _presets = new List<Color>();

		private Dialog_ColorPicker _parent;

		private int _size = 10;

		public List<Color> presets => _presets;

		public ColorPresets(Dialog_ColorPicker parent, int size = 10)
		{
			_parent = parent;
			_size = size;
		}

		public void Add(Color col)
		{
			_presets.Add(col);
			while (_presets.Count > _size)
			{
				_presets.RemoveAt(0);
			}
		}

		public void DrawPresetBoxes()
		{
		}
	}

	public static ColorPresets presets;

	public Color Color = Color.blue;

	public Vector2 initialPosition = Vector2.zero;

	public Vector2 windowSize = Vector2.zero;

	public int numPresets;

	public int pickerSize = 300;

	public int sliderWidth = 15;

	public int alphaBGBlockSize = 10;

	public int previewSize = 90;

	public int handleSize = 10;

	public Color tempColor = Color.white;

	private controls _activeControl = controls.none;

	private Color _alphaBGColorA = Color.white;

	private Color _alphaBGColorB = new Color(0.85f, 0.85f, 0.85f);

	private Action _callback;

	private Texture2D _colorPickerBG;

	private Texture2D _huePickerBG;

	private Texture2D _alphaPickerBG;

	private Texture2D _tempPreviewBG;

	private Texture2D _previewBG;

	private Texture2D _pickerAlphaBG;

	private Texture2D _sliderAlphaBG;

	private Texture2D _previewAlphaBG;

	private string _hexOut;

	private string _hexIn;

	private float _margin = 6f;

	private float _fieldHeight = 30f;

	private float _huePosition;

	private float _alphaPosition;

	private float _unitsPerPixel;

	private float _H;

	private float _S = 1f;

	private float _V = 1f;

	private float _A = 1f;

	private Vector2 _pickerPosition = Vector2.zero;

	private bool _preview = true;

	private bool _autoApply;

	private ColorWrapper _wrapper;

	public float A
	{
		get
		{
			return _A;
		}
		set
		{
			_A = Mathf.Clamp(value, 0f, 1f);
			Notify_HSVUpdated();
			CreateColorPickerBG();
		}
	}

	public Texture2D AlphaPickerBG
	{
		get
		{
			if (_alphaPickerBG == null)
			{
				CreateAlphaPickerBG();
			}
			return _alphaPickerBG;
		}
	}

	public Texture2D ColorPickerBG
	{
		get
		{
			if (_colorPickerBG == null)
			{
				CreateColorPickerBG();
			}
			return _colorPickerBG;
		}
	}

	public float H
	{
		get
		{
			return _H;
		}
		set
		{
			_H = Mathf.Clamp(value, 0f, 1f);
			Notify_HSVUpdated();
			CreateColorPickerBG();
			CreateAlphaPickerBG();
		}
	}

	public Texture2D HuePickerBG
	{
		get
		{
			if (_huePickerBG == null)
			{
				CreateHuePickerBG();
			}
			return _huePickerBG;
		}
	}

	public Texture2D PickerAlphaBG
	{
		get
		{
			if (_pickerAlphaBG == null)
			{
				_pickerAlphaBG = CreateAlphaBG(pickerSize, pickerSize);
			}
			return _pickerAlphaBG;
		}
	}

	public Texture2D PreviewAlphaBG
	{
		get
		{
			if (_previewAlphaBG == null)
			{
				_previewAlphaBG = CreateAlphaBG(previewSize, previewSize);
			}
			return _previewAlphaBG;
		}
	}

	public Texture2D PreviewBG
	{
		get
		{
			if (_previewBG == null)
			{
				_previewBG = CreatePreviewBG(Color);
			}
			return _previewBG;
		}
	}

	public float S
	{
		get
		{
			return _S;
		}
		set
		{
			_S = Mathf.Clamp(value, 0f, 1f);
			Notify_HSVUpdated();
			CreateAlphaPickerBG();
		}
	}

	public Texture2D SliderAlphaBG
	{
		get
		{
			if (_sliderAlphaBG == null)
			{
				_sliderAlphaBG = CreateAlphaBG(sliderWidth, pickerSize);
			}
			return _sliderAlphaBG;
		}
	}

	public Texture2D TempPreviewBG
	{
		get
		{
			if (_tempPreviewBG == null)
			{
				_tempPreviewBG = CreatePreviewBG(tempColor);
			}
			return _tempPreviewBG;
		}
	}

	public float UnitsPerPixel
	{
		get
		{
			if (_unitsPerPixel == 0f)
			{
				_unitsPerPixel = 1f / (float)pickerSize;
			}
			return _unitsPerPixel;
		}
	}

	public float V
	{
		get
		{
			return _V;
		}
		set
		{
			_V = Mathf.Clamp(value, 0f, 1f);
			Notify_HSVUpdated();
			CreateAlphaPickerBG();
		}
	}

	public Vector2 WindowSize
	{
		get
		{
			return windowSize;
		}
		set
		{
			windowSize = value;
			SetWindowSize(windowSize);
		}
	}

	public Dialog_ColorPicker(ColorWrapper color, Action callback = null, bool preview = true, bool autoApply = false)
	{
		_wrapper = color;
		_callback = callback;
		_preview = preview;
		_autoApply = autoApply;
		Color = _wrapper.Color;
		tempColor = _wrapper.Color;
		Notify_RGBUpdated();
	}

	public void AlphaAction(float pos)
	{
		A = 1f - UnitsPerPixel * pos;
		_alphaPosition = pos;
	}

	public void Apply()
	{
		_wrapper.Color = tempColor;
		if (_callback != null)
		{
			_callback();
		}
	}

	public Texture2D CreatePreviewBG(Color col)
	{
		return SolidColorMaterials.NewSolidColorTexture(col);
	}

	public override void DoWindowContents(Rect inRect)
	{
		Rect rect = new Rect(inRect.xMin, inRect.yMin, pickerSize, pickerSize);
		Rect rect2 = new Rect(rect.xMax + _margin, inRect.yMin, sliderWidth, pickerSize);
		Rect rect3 = new Rect(rect2.xMax + _margin, inRect.yMin, sliderWidth, pickerSize);
		Rect position = new Rect(rect3.xMax + _margin, inRect.yMin, previewSize, previewSize);
		Rect position2 = new Rect(position.xMax, inRect.yMin, previewSize, previewSize);
		Rect rect4 = new Rect(rect3.xMax + _margin, inRect.yMax - _fieldHeight, previewSize * 2, _fieldHeight);
		Rect rect5 = new Rect(rect3.xMax + _margin, inRect.yMax - 2f * _fieldHeight - _margin, (float)previewSize - _margin / 2f, _fieldHeight);
		Rect rect6 = new Rect(rect5.xMax + _margin, rect5.yMin, (float)previewSize - _margin / 2f, _fieldHeight);
		Rect rect7 = new Rect(rect3.xMax + _margin, inRect.yMax - 3f * _fieldHeight - 2f * _margin, previewSize * 2, _fieldHeight);
		if (!_preview && !_autoApply)
		{
			rect6 = new Rect(inRect.xMin, rect.yMax + _margin, ((float)pickerSize - _margin) / 2f, _fieldHeight);
			rect4 = rect6;
			rect4.x += ((float)pickerSize + _margin) / 2f;
		}
		GUI.DrawTexture(rect, PickerAlphaBG);
		GUI.DrawTexture(rect3, SliderAlphaBG);
		if (_preview)
		{
			GUI.DrawTexture(position, PreviewAlphaBG);
			GUI.DrawTexture(position2, PreviewAlphaBG);
		}
		GUI.DrawTexture(rect, ColorPickerBG);
		GUI.DrawTexture(rect2, HuePickerBG);
		GUI.DrawTexture(rect3, AlphaPickerBG);
		if (_preview)
		{
			GUI.DrawTexture(position, TempPreviewBG);
			GUI.DrawTexture(position2, PreviewBG);
		}
		Rect rect8 = new Rect(rect2.xMin - 3f, rect2.yMin + _huePosition - (float)(handleSize / 2), (float)sliderWidth + 6f, handleSize);
		Rect rect9 = new Rect(rect.xMin + _pickerPosition.x - (float)(handleSize / 2), rect.yMin + _pickerPosition.y - (float)(handleSize / 2), handleSize, handleSize);
		Rect rect10 = new Rect(rect3.xMin - 3f, rect3.yMin + _alphaPosition - (float)(handleSize / 2), (float)sliderWidth + 6f, handleSize);
		GUI.DrawTexture(rect8, TempPreviewBG);
		GUI.DrawTexture(rect9, TempPreviewBG);
		GUI.DrawTexture(rect10, TempPreviewBG);
		GUI.color = Color.gray;
		Widgets.DrawBox(rect8);
		Widgets.DrawBox(rect9);
		Widgets.DrawBox(rect10);
		GUI.color = Color.white;
		if (Input.GetMouseButtonUp(0))
		{
			_activeControl = controls.none;
		}
		if (Mouse.IsOver(rect))
		{
			if (Input.GetMouseButtonDown(0))
			{
				_activeControl = controls.colorPicker;
			}
			if (_activeControl == controls.colorPicker)
			{
				Vector2 pos = Event.current.mousePosition - new Vector2(rect.xMin, rect.yMin);
				PickerAction(pos);
			}
		}
		if (Mouse.IsOver(rect2))
		{
			if (Input.GetMouseButtonDown(0))
			{
				_activeControl = controls.huePicker;
			}
			if (Event.current.type == EventType.ScrollWheel)
			{
				H -= Event.current.delta.y * UnitsPerPixel;
				_huePosition = Mathf.Clamp(_huePosition + Event.current.delta.y, 0f, pickerSize);
				Event.current.Use();
			}
			if (_activeControl == controls.huePicker)
			{
				float pos2 = Event.current.mousePosition.y - rect2.yMin;
				HueAction(pos2);
			}
		}
		if (Mouse.IsOver(rect3))
		{
			if (Input.GetMouseButtonDown(0))
			{
				_activeControl = controls.alphaPicker;
			}
			if (Event.current.type == EventType.ScrollWheel)
			{
				A -= Event.current.delta.y * UnitsPerPixel;
				_alphaPosition = Mathf.Clamp(_alphaPosition + Event.current.delta.y, 0f, pickerSize);
				Event.current.Use();
			}
			if (_activeControl == controls.alphaPicker)
			{
				float pos3 = Event.current.mousePosition.y - rect3.yMin;
				AlphaAction(pos3);
			}
		}
		if (!_autoApply)
		{
			Text.Font = GameFont.Small;
			if (Widgets.ButtonText(rect4, "OK"))
			{
				Apply();
				Close();
			}
			if (Widgets.ButtonText(rect5, "Apply"))
			{
				Apply();
				SetColor();
			}
			if (Widgets.ButtonText(rect6, "Cancel"))
			{
				Close();
			}
		}
		if (_preview)
		{
			if (_hexIn != _hexOut)
			{
				if (ColorHelper.TryHexToRGB(_hexIn, ref tempColor))
				{
					Notify_RGBUpdated();
				}
				else
				{
					GUI.color = Color.red;
				}
			}
			_hexIn = Widgets.TextField(rect7, _hexIn);
		}
		GUI.color = Color.white;
	}

	public void HueAction(float pos)
	{
		H = 1f - UnitsPerPixel * pos;
		_huePosition = pos;
	}

	public void Notify_HSVUpdated()
	{
		tempColor = ColorHelper.HSVtoRGB(H, S, V);
		tempColor.a = A;
		_tempPreviewBG = CreatePreviewBG(tempColor);
		if (_preview)
		{
			_hexOut = (_hexIn = ColorHelper.RGBtoHex(tempColor));
		}
		if (_autoApply)
		{
			Apply();
		}
	}

	public void Notify_RGBUpdated()
	{
		ColorHelper.RGBtoHSV(tempColor, out _H, out _S, out _V);
		_A = tempColor.a;
		CreateColorPickerBG();
		CreateHuePickerBG();
		if (_preview)
		{
			CreateAlphaPickerBG();
		}
		_huePosition = (1f - _H) / UnitsPerPixel;
		_pickerPosition.x = _S / UnitsPerPixel;
		_pickerPosition.y = (1f - _V) / UnitsPerPixel;
		if (_preview)
		{
			_alphaPosition = (1f - _A) / UnitsPerPixel;
		}
		_tempPreviewBG = CreatePreviewBG(tempColor);
		if (_preview)
		{
			_hexOut = (_hexIn = ColorHelper.RGBtoHex(tempColor));
		}
		if (_autoApply)
		{
			Apply();
		}
	}

	public void PickerAction(Vector2 pos)
	{
		_S = UnitsPerPixel * pos.x;
		_V = 1f - UnitsPerPixel * pos.y;
		CreateAlphaPickerBG();
		Notify_HSVUpdated();
		_pickerPosition = pos;
	}

	public override void PostOpen()
	{
		if (initialPosition != Vector2.zero)
		{
			windowRect.x = initialPosition.x;
			windowRect.y = initialPosition.y;
		}
		if (windowSize == Vector2.zero)
		{
			float num2;
			float num = (num2 = (float)pickerSize + 36f);
			num += ((float)sliderWidth + _margin) * 2f;
			if (_preview)
			{
				num += _margin * 2f + (float)(previewSize * 2);
			}
			else if (!_autoApply)
			{
				num2 += _fieldHeight + _margin;
			}
			SetWindowSize(new Vector2(num, num2));
		}
		else
		{
			SetWindowSize(windowSize);
		}
		Notify_RGBUpdated();
		_alphaPosition = Color.a / UnitsPerPixel;
	}

	public void SetColor()
	{
		Color = tempColor;
		_previewBG = CreatePreviewBG(tempColor);
	}

	public void SetWindowLocation(Vector2 location)
	{
		windowRect.xMin = location.x;
		windowRect.yMin = location.y;
	}

	public void SetWindowRcet(Rect rect)
	{
		windowRect = rect;
	}

	public void SetWindowSize(Vector2 size)
	{
		windowRect.width = size.x;
		windowRect.height = size.y;
	}

	private Texture2D CreateAlphaBG(int width, int height)
	{
		Texture2D texture2D = new Texture2D(width, height);
		Color[] array = new Color[alphaBGBlockSize * alphaBGBlockSize];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _alphaBGColorA;
		}
		Color[] array2 = new Color[alphaBGBlockSize * alphaBGBlockSize];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = _alphaBGColorB;
		}
		int num = 0;
		for (int k = 0; k < width; k += alphaBGBlockSize)
		{
			int num2 = num;
			for (int l = 0; l < height; l += alphaBGBlockSize)
			{
				texture2D.SetPixels(k, l, alphaBGBlockSize, alphaBGBlockSize, (num2 % 2 == 0) ? array : array2);
				num2++;
			}
			num++;
		}
		texture2D.Apply();
		return texture2D;
	}

	private void CreateAlphaPickerBG()
	{
		if (_alphaPickerBG == null)
		{
			_alphaPickerBG = new Texture2D(1, pickerSize);
		}
		int num = pickerSize;
		float num2 = 1f / (float)num;
		for (int i = 0; i < num; i++)
		{
			_alphaPickerBG.SetPixel(0, i, new Color(tempColor.r, tempColor.g, tempColor.b, (float)i * num2));
		}
		_alphaPickerBG.Apply();
	}

	private void CreateColorPickerBG()
	{
		if (_colorPickerBG == null)
		{
			_colorPickerBG = new Texture2D(pickerSize, pickerSize);
		}
		int num = pickerSize;
		int num2 = pickerSize;
		float unitsPerPixel = UnitsPerPixel;
		float unitsPerPixel2 = UnitsPerPixel;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				float s = (float)i * unitsPerPixel;
				float v = (float)j * unitsPerPixel2;
				_colorPickerBG.SetPixel(i, j, ColorHelper.HSVtoRGB(H, s, v, A));
			}
		}
		_colorPickerBG.Apply();
	}

	private void CreateHuePickerBG()
	{
		if (_huePickerBG == null)
		{
			_huePickerBG = new Texture2D(1, pickerSize);
		}
		int num = pickerSize;
		float unitsPerPixel = UnitsPerPixel;
		for (int i = 0; i < num; i++)
		{
			_huePickerBG.SetPixel(0, i, ColorHelper.HSVtoRGB(unitsPerPixel * (float)i, 1f, 1f));
		}
		_huePickerBG.Apply();
	}
}


