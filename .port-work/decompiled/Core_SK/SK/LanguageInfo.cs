using System;
using System.IO;

namespace SK;

public static class LanguageInfo
{
	public static string LoadText()
	{
		try
		{
			return File.ReadAllText(Path.Combine(Controller.Instance.Content.RootDir, "Resources", "LanguageInfo.txt"));
		}
		catch (Exception arg)
		{
			return $"LanguageInfo.txt not found. Error: {arg}";
		}
	}
}


