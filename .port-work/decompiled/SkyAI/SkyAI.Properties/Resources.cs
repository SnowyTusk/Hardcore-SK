using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SkyAI.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("SkyAI.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static byte[] agro => (byte[])ResourceManager.GetObject("agro", resourceCulture);

	internal static byte[] animalagro => (byte[])ResourceManager.GetObject("animalagro", resourceCulture);

	internal static byte[] doctor => (byte[])ResourceManager.GetObject("doctor", resourceCulture);

	internal static byte[] leader => (byte[])ResourceManager.GetObject("leader", resourceCulture);

	internal static byte[] lol => (byte[])ResourceManager.GetObject("lol", resourceCulture);

	internal static byte[] menuLogo => (byte[])ResourceManager.GetObject("menuLogo", resourceCulture);

	internal static byte[] raidleader => (byte[])ResourceManager.GetObject("raidleader", resourceCulture);

	internal static byte[] trader => (byte[])ResourceManager.GetObject("trader", resourceCulture);

	internal Resources()
	{
	}
}

