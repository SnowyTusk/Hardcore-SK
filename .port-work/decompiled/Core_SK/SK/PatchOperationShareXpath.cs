using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using Verse;

namespace SK;

public class PatchOperationShareXpath : PatchOperationPathed
{
	private List<PatchOperationPathed> operations = new List<PatchOperationPathed>();

	protected override bool ApplyWorker(XmlDocument xml)
	{
		bool result = true;
		if (xml.SelectNodes(xpath).Count == 0)
		{
			return false;
		}
		foreach (PatchOperationPathed operation in operations)
		{
			AccessTools.FieldRefAccess<PatchOperationPathed, string>(operation, "xpath") = xpath;
		}
		for (int i = 0; i < operations.Count; i++)
		{
			if (!operations[i].Apply(xml))
			{
				result = false;
			}
		}
		return result;
	}
}


