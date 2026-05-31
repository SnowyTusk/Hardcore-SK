using System;
using UnityEngine;
using Verse;

namespace SK;

public class PawnGraphic : Graphic_Multi
{
	public PawnGraphic(Graphic graphic)
	{
		path = graphic.path;
		drawSize = graphic.drawSize;
		data = graphic.data;
		color = graphic.color;
		colorTwo = graphic.colorTwo;
	}

	public PawnGraphic()
	{
	}

	public static int ModTextureCount(string path)
	{
		int num = 0;
		UnityEngine.Object obj = ContentFinder<Texture2D>.Get(path + (num + 1) + "_north", reportFailure: false);
		while (obj != null)
		{
			num++;
			obj = ContentFinder<Texture2D>.Get(path + (num + 1) + "_north", reportFailure: false);
		}
		return num;
	}

	private string RandomPath(int thingid)
	{
		string text = PathBase(path);
		if (path != text)
		{
			return path;
		}
		int num = ModTextureCount(path);
		return text + (thingid % num + 1);
	}

	internal static string PathBase(string req)
	{
		try
		{
			while (true)
			{
				int.Parse(req.Substring(req.Length - 1));
				req = req.Substring(0, req.Length - 1);
			}
		}
		catch (FormatException)
		{
			return req;
		}
	}

	public Graphic GetColoredVersion(Shader newShader, Color newColor, string textureIndex)
	{
		path = PathBase(path);
		path += textureIndex;
		return GraphicDatabase.Get<Graphic_Multi>(path, newShader, drawSize, newColor, Color.white, data);
	}
}


