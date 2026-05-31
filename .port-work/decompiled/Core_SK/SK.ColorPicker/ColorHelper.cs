using System.Globalization;
using UnityEngine;

namespace SK.ColorPicker;

public class ColorHelper
{
	public static Color HSVtoRGB(float H, float S, float V, float A = 1f)
	{
		if (S == 0f)
		{
			return new Color(V, V, V, A);
		}
		if (V == 0f)
		{
			return new Color(0f, 0f, 0f, A);
		}
		Color black = Color.black;
		float num = H * 6f;
		int num2 = Mathf.FloorToInt(num);
		float num3 = num - (float)num2;
		float num4 = V * (1f - S);
		float num5 = V * (1f - S * num3);
		float num6 = V * (1f - S * (1f - num3));
		switch (num2)
		{
		case -1:
			black.r = V;
			black.g = num4;
			black.b = num5;
			break;
		case 0:
			black.r = V;
			black.g = num6;
			black.b = num4;
			break;
		case 1:
			black.r = num5;
			black.g = V;
			black.b = num4;
			break;
		case 2:
			black.r = num4;
			black.g = V;
			black.b = num6;
			break;
		case 3:
			black.r = num4;
			black.g = num5;
			black.b = V;
			break;
		case 4:
			black.r = num6;
			black.g = num4;
			black.b = V;
			break;
		case 5:
			black.r = V;
			black.g = num4;
			black.b = num5;
			break;
		case 6:
			black.r = V;
			black.g = num6;
			black.b = num4;
			break;
		}
		black.r = Mathf.Clamp(black.r, 0f, 1f);
		black.g = Mathf.Clamp(black.g, 0f, 1f);
		black.b = Mathf.Clamp(black.b, 0f, 1f);
		black.a = Mathf.Clamp(A, 0f, 1f);
		return black;
	}

	public static void RGBtoHSV(Color rgbColor, out float H, out float S, out float V)
	{
		if (rgbColor.b > rgbColor.g && rgbColor.b > rgbColor.r)
		{
			RGBtoHSV_Helper(4f, rgbColor.b, rgbColor.r, rgbColor.g, out H, out S, out V);
		}
		else if (rgbColor.g > rgbColor.r)
		{
			RGBtoHSV_Helper(2f, rgbColor.g, rgbColor.b, rgbColor.r, out H, out S, out V);
		}
		else
		{
			RGBtoHSV_Helper(0f, rgbColor.r, rgbColor.g, rgbColor.b, out H, out S, out V);
		}
	}

	private static void RGBtoHSV_Helper(float offset, float dominantcolor, float colorone, float colortwo, out float H, out float S, out float V)
	{
		V = dominantcolor;
		if (V != 0f)
		{
			float num = 0f;
			num = ((!(colorone > colortwo)) ? colorone : colortwo);
			float num2 = V - num;
			if (num2 != 0f)
			{
				S = num2 / V;
				H = offset + (colorone - colortwo) / num2;
			}
			else
			{
				S = 0f;
				H = offset + (colorone - colortwo);
			}
			H /= 6f;
			if (H < 0f)
			{
				H += 1f;
			}
		}
		else
		{
			S = 0f;
			H = 0f;
		}
	}

	public static string RGBtoHex(Color col)
	{
		int num = (int)Mathf.Clamp(col.r * 256f, 0f, 255f);
		int num2 = (int)Mathf.Clamp(col.g * 256f, 0f, 255f);
		int num3 = (int)Mathf.Clamp(col.b * 256f, 0f, 255f);
		int num4 = (int)Mathf.Clamp(col.a * 256f, 0f, 255f);
		return "#" + num.ToString("X2") + num2.ToString("X2") + num3.ToString("X2") + num4.ToString("X2");
	}

	public static bool TryHexToRGB(string hex, ref Color col)
	{
		Color color = new Color(0f, 0f, 0f);
		if (hex != null && (hex.Length == 9 || hex.Length == 7))
		{
			try
			{
				string text = hex.Substring(1, hex.Length - 1);
				color.r = (float)int.Parse(text.Substring(0, 2), NumberStyles.AllowHexSpecifier) / 255f;
				color.g = (float)int.Parse(text.Substring(2, 2), NumberStyles.AllowHexSpecifier) / 255f;
				color.b = (float)int.Parse(text.Substring(4, 2), NumberStyles.AllowHexSpecifier) / 255f;
				if (text.Length == 8)
				{
					color.a = (float)int.Parse(text.Substring(6, 2), NumberStyles.AllowHexSpecifier) / 255f;
				}
				else
				{
					color.a = 1f;
				}
			}
			catch
			{
				return false;
			}
			col = color;
			return true;
		}
		return false;
	}
}


