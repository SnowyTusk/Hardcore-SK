using HarmonyLib;
using RimWorld;
using Verse;

namespace SK;

[HarmonyPatch(typeof(ApparelUtility))]
[HarmonyPatch("CanWearTogether")]
internal static class Patch_ApparelUtility_CanWearTogether
{
	private static bool Prefix(ref bool __result, ThingDef A, ThingDef B, BodyDef body)
	{
		__result = CanWearTogether(A, B, body);
		return false;
	}

	public static bool CanWearTogether(ThingDef A, ThingDef B, BodyDef body)
	{
		bool flag = false;
		for (int i = 0; i < A.apparel.layers.Count; i++)
		{
			for (int j = 0; j < B.apparel.layers.Count; j++)
			{
				if (A.apparel.layers[i] == B.apparel.layers[j])
				{
					flag = true;
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		foreach (BodyPartGroupDef bodyPartGroup in A.apparel.bodyPartGroups)
		{
			foreach (BodyPartGroupDef bodyPartGroup2 in B.apparel.bodyPartGroups)
			{
				foreach (BodyPartRecord allPart in body.AllParts)
				{
					if (allPart.groups.Contains(bodyPartGroup) && allPart.groups.Contains(bodyPartGroup2))
					{
						return false;
					}
				}
			}
		}
		return true;
	}
}


