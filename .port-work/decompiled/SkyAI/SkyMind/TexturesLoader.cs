using SkyAI.Properties;
using UnityEngine;
using Verse;

namespace SkyMind;

[StaticConstructorOnStartup]
public static class TexturesLoader
{
	public static Texture2D IconTex;

	public static byte[] logo = SkyAI.Properties.Resources.menuLogo;

	public static Texture2D leaderIconTex;

	public static byte[] leaderIcon = SkyAI.Properties.Resources.leader;

	public static Texture2D doctorIconTex;

	public static byte[] doctorIcon = SkyAI.Properties.Resources.doctor;

	public static Texture2D traderIconTex;

	public static byte[] traderIcon = SkyAI.Properties.Resources.trader;

	public static Texture2D raidLeaderIconTex;

	public static byte[] raidLeaderIcon = SkyAI.Properties.Resources.raidleader;

	public static Texture2D agroIconTex;

	public static byte[] agroIcon = SkyAI.Properties.Resources.agro;

	public static Texture2D animalagroIconTex;

	public static byte[] animalagroIcon = SkyAI.Properties.Resources.animalagro;

	public static Texture2D lolIconTex;

	public static byte[] lolIcon = SkyAI.Properties.Resources.lol;

	public static void InitTextures()
	{
		Texture2D texture2D = new Texture2D(1000, 167, TextureFormat.ARGB32, mipChain: false);
		texture2D.LoadImage(logo);
		IconTex = texture2D;
		Texture2D tex = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex.LoadImage(leaderIcon);
		leaderIconTex = tex;
		Texture2D tex2 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex2.LoadImage(doctorIcon);
		doctorIconTex = tex2;
		Texture2D tex3 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex3.LoadImage(traderIcon);
		traderIconTex = tex3;
		Texture2D tex4 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex4.LoadImage(raidLeaderIcon);
		raidLeaderIconTex = tex4;
		Texture2D tex5 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex5.LoadImage(agroIcon);
		agroIconTex = tex5;
		Texture2D tex6 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex6.LoadImage(animalagroIcon);
		animalagroIconTex = tex6;
		Texture2D tex7 = new Texture2D(64, 64, TextureFormat.ARGB32, mipChain: false);
		tex7.LoadImage(lolIcon);
		lolIconTex = tex7;
	}
}

