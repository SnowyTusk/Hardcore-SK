using UnityEngine;
using Verse;

namespace SkyMind;

[StaticConstructorOnStartup]
internal static class Materials
{
	public static readonly Material leaderIconMat = MaterialPool.MatFrom(TexturesLoader.leaderIconTex);

	public static readonly Material doctorIconMat = MaterialPool.MatFrom(TexturesLoader.doctorIconTex);

	public static readonly Material traderIconMat = MaterialPool.MatFrom(TexturesLoader.traderIconTex);

	public static readonly Material raidLeaderIconMat = MaterialPool.MatFrom(TexturesLoader.raidLeaderIconTex);

	public static readonly Material agroIconMat = MaterialPool.MatFrom(TexturesLoader.agroIconTex);

	public static readonly Material animalagroIconMat = MaterialPool.MatFrom(TexturesLoader.animalagroIconTex);

	public static readonly Material lolIconMat = MaterialPool.MatFrom(TexturesLoader.lolIconTex);
}

