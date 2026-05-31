using System.Linq;
using System.Xml;
using Verse;

namespace SK;

internal class PatchOperationCheckForCaveBiome : PatchOperation
{
	protected override bool ApplyWorker(XmlDocument xml)
	{
		return ModsConfig.ActiveModsInLoadOrder.Any((ModMetaData mod) => mod.Name == "CaveBiome");
	}
}


