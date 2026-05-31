using HarmonyLib;
using Verse;

namespace SK;

[HarmonyPatch(typeof(CameraDriver), "Update")]
public static class Patch_CameraDriver_Update
{
	private static CellRect curViewRect;

	private static void Postfix(CameraDriver __instance)
	{
		curViewRect = __instance.CurrentViewRect;
	}

	public static bool IsVisible(ref IntVec3 cell)
	{
		if (cell.x >= curViewRect.minX && cell.x <= curViewRect.maxX && cell.z >= curViewRect.minZ)
		{
			return cell.z <= curViewRect.maxZ;
		}
		return false;
	}
}


