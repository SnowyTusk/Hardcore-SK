using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;
using Verse;

namespace SK;

public class PatchOperationReplaceExtended : PatchOperationPathed
{
	public XmlContainer value;

	private static readonly HashSet<string> metaAttributes = new HashSet<string> { "Replace", "DeepReplace", "Merge", "Debug" };

	private static readonly Dictionary<string, string[]> matchKeysByParent = new Dictionary<string, string[]>
	{
		{
			"diseases",
			new string[1] { "diseaseInc" }
		},
		{
			"thresholds",
			new string[1] { "terrain" }
		},
		{
			"li",
			new string[1] { "Class" }
		}
	};

	[XmlAttribute("Debug")]
	public bool Debug { get; set; }

	protected override bool ApplyWorker(XmlDocument xml)
	{
		bool flag = false;
		try
		{
			List<XmlNode> list = xml.SelectNodes(xpath)?.Cast<XmlNode>()?.ToList();
			if (list == null || list.Count == 0)
			{
				if (Debug)
				{
					Log.Warning("[ReplaceExtended] No nodes found for xpath: " + xpath + ". Attempting to create path.");
				}
				XmlNode xmlNode = CreateMissingPath(xml, xpath);
				if (xmlNode == null)
				{
					if (Debug)
					{
						Log.Error("[ReplaceExtended] Failed to create node path for xpath: " + xpath);
					}
					return false;
				}
				list = new List<XmlNode> { xmlNode };
			}
			foreach (XmlNode item in list)
			{
				XmlNode node = value.node;
				bool num = node.Attributes?["Replace"]?.Value == "true";
				bool inheritedMerge = node.Attributes?["Merge"]?.Value == "true";
				if (num)
				{
					XmlNode xmlNode2 = item.OwnerDocument.ImportNode(node, deep: true);
					RemoveMetaAttributes(xmlNode2);
					item.ParentNode.ReplaceChild(xmlNode2, item);
					if (Debug)
					{
						Log.Message("[ReplaceExtended] Replaced entire node at " + xpath);
					}
					flag = true;
				}
				else
				{
					flag |= MergeOrReplace(item, node, inheritedMerge);
				}
			}
			return flag;
		}
		catch (Exception arg)
		{
			Log.Error($"[ReplaceExtended] Exception at xpath '{xpath}': {arg}");
			throw;
		}
	}

	private XmlNode CreateMissingPath(XmlDocument xml, string fullPath)
	{
		int num = fullPath.LastIndexOf('/');
		if (num == -1)
		{
			return null;
		}
		string text = fullPath.Substring(0, num);
		string text2 = fullPath.Substring(num + 1).Split(new char[1] { '[' })[0];
		XmlNode xmlNode = xml.SelectSingleNode(text);
		if (xmlNode == null)
		{
			if (Debug)
			{
				Log.Warning("[ReplaceExtended] Parent node not found for xpath: " + text);
			}
			return null;
		}
		if (xmlNode.Name == "Defs")
		{
			return null;
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(text2);
		if (xmlNode2 != null)
		{
			return xmlNode2;
		}
		XmlNode xmlNode3 = xml.CreateElement(text2);
		xmlNode.AppendChild(xmlNode3);
		if (Debug)
		{
			Log.Message("[ReplaceExtended] Created missing child node <" + text2 + "> under path: " + text);
		}
		return xmlNode3;
	}

	private bool MergeOrReplace(XmlNode target, XmlNode patch, bool inheritedMerge)
	{
		bool flag = false;
		foreach (XmlNode childNode in patch.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			bool flag2 = childNode.Attributes?["DeepReplace"]?.Value == "true";
			bool flag3 = childNode.Attributes?["Merge"]?.Value == "true";
			bool flag4 = !(childNode.Attributes?["Merge"]?.Value == "false") && (flag3 || inheritedMerge);
			XmlNode xmlNode2 = target.SelectSingleNode(childNode.Name);
			if (xmlNode2 == null)
			{
				XmlNode xmlNode3 = target.OwnerDocument.ImportNode(childNode, deep: true);
				RemoveMetaAttributes(xmlNode3);
				target.AppendChild(xmlNode3);
				if (Debug)
				{
					Log.Message("[ReplaceExtended] Appended new node <" + childNode.Name + ">");
				}
				flag = true;
			}
			else if (flag2)
			{
				XmlNode xmlNode4 = target.OwnerDocument.ImportNode(childNode, deep: true);
				RemoveMetaAttributes(xmlNode4);
				target.ReplaceChild(xmlNode4, xmlNode2);
				if (Debug)
				{
					Log.Message("[ReplaceExtended] Deep replaced <" + childNode.Name + ">");
				}
				flag = true;
			}
			else if (flag4)
			{
				flag |= MergeListOrNode(xmlNode2, childNode);
			}
			else
			{
				XmlNode xmlNode5 = target.OwnerDocument.ImportNode(childNode, deep: true);
				RemoveMetaAttributes(xmlNode5);
				target.ReplaceChild(xmlNode5, xmlNode2);
				if (Debug)
				{
					Log.Message("[ReplaceExtended] Shallow replaced <" + childNode.Name + ">");
				}
				flag = true;
			}
		}
		return flag;
	}

	private bool MergeListOrNode(XmlNode existing, XmlNode patch)
	{
		bool flag = false;
		List<XmlNode> existingChildren = (from XmlNode n in existing.ChildNodes
			where n.NodeType == XmlNodeType.Element
			select n).ToList();
		List<XmlNode> patchChildren = (from XmlNode n in patch.ChildNodes
			where n.NodeType == XmlNodeType.Element
			select n).ToList();
		int num;
		if (existingChildren.All((XmlNode n) => n.Name == "li"))
		{
			num = (patchChildren.All((XmlNode n) => n.Name == "li") ? 1 : 0);
			if (num != 0)
			{
				goto IL_0178;
			}
		}
		else
		{
			num = 0;
		}
		if (!existingChildren.All((XmlNode n) => existingChildren.Count((XmlNode e) => e.Name == n.Name) == 1) || !patchChildren.All((XmlNode n) => patchChildren.Count((XmlNode e) => e.Name == n.Name) == 1) || !existingChildren.All((XmlNode n) => n.ChildNodes.Count == 1))
		{
			goto IL_0178;
		}
		int num2 = (patchChildren.All((XmlNode n) => n.ChildNodes.Count == 1) ? 1 : 0);
		goto IL_0179;
		IL_0179:
		bool flag2 = (byte)num2 != 0;
		if (num != 0)
		{
			foreach (XmlNode patchItem in patchChildren)
			{
				string matchKey = "";
				string matchValue = "";
				XmlNode xmlNode = existingChildren.FirstOrDefault((XmlNode e) => NodesMatchByAttributesOrKeys(e, patchItem, existing.Name, out matchKey, out matchValue));
				if (xmlNode != null)
				{
					existing.ReplaceChild(existing.OwnerDocument.ImportNode(patchItem, deep: true), xmlNode);
					if (Debug)
					{
						Log.Message("[ReplaceExtended] Replaced <li> by match key '" + matchKey + "' = '" + matchValue + "'");
					}
					flag = true;
				}
				else
				{
					XmlNode xmlNode2 = existing.OwnerDocument.ImportNode(patchItem, deep: true);
					RemoveMetaAttributes(xmlNode2);
					existing.AppendChild(xmlNode2);
					if (Debug)
					{
						Log.Message("[ReplaceExtended] Appended new <li>");
					}
					flag = true;
				}
			}
		}
		else if (flag2)
		{
			foreach (XmlNode item in patchChildren)
			{
				XmlNode xmlNode3 = existing.SelectSingleNode(item.Name);
				if (xmlNode3 != null)
				{
					if (xmlNode3.InnerText != item.InnerText || !AttributesEqual(xmlNode3, item))
					{
						XmlNode xmlNode4 = existing.OwnerDocument.ImportNode(item, deep: true);
						RemoveMetaAttributes(xmlNode4);
						existing.ReplaceChild(xmlNode4, xmlNode3);
						if (Debug)
						{
							Log.Message("[ReplaceExtended] Replaced <" + item.Name + "> in dictionary-style node.");
						}
						flag = true;
					}
				}
				else
				{
					XmlNode xmlNode5 = existing.OwnerDocument.ImportNode(item, deep: true);
					RemoveMetaAttributes(xmlNode5);
					existing.AppendChild(xmlNode5);
					if (Debug)
					{
						Log.Message("[ReplaceExtended] Appended new <" + item.Name + "> to dictionary-style node.");
					}
					flag = true;
				}
			}
		}
		else
		{
			flag |= MergeOrReplace(existing, patch, inheritedMerge: true);
		}
		return flag;
		IL_0178:
		num2 = 0;
		goto IL_0179;
	}

	private bool AttributesEqual(XmlNode a, XmlNode b)
	{
		if (a.Attributes?.Count != b.Attributes?.Count)
		{
			return false;
		}
		if (a.Attributes == null || b.Attributes == null)
		{
			return a.Attributes == b.Attributes;
		}
		foreach (XmlAttribute attribute in a.Attributes)
		{
			if (b.Attributes[attribute.Name]?.Value != attribute.Value)
			{
				return false;
			}
		}
		return true;
	}

	private bool NodesMatchByAttributesOrKeys(XmlNode a, XmlNode b, string parentName, out string matchedKey, out string matchedValue)
	{
		matchedKey = null;
		matchedValue = null;
		string[] array2;
		string[] array = (matchKeysByParent.TryGetValue(parentName, out array2) ? array2 : new string[6] { "Class", "defName", "label", "thingDef", "key", "name" });
		foreach (string text in array)
		{
			string text2 = a.Attributes?[text]?.Value;
			string text3 = b.Attributes?[text]?.Value;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && text2 == text3)
			{
				matchedKey = text;
				matchedValue = text2;
				return true;
			}
			XmlNode xmlNode = a.SelectSingleNode(text);
			XmlNode xmlNode2 = b.SelectSingleNode(text);
			if (xmlNode != null && xmlNode2 != null && xmlNode.InnerText == xmlNode2.InnerText)
			{
				matchedKey = text;
				matchedValue = xmlNode.InnerText;
				return true;
			}
		}
		if (a.Name == "li" && b.Name == "li" && a.InnerText == b.InnerText)
		{
			matchedKey = "InnerText";
			matchedValue = a.InnerText;
			return true;
		}
		return false;
	}

	private void RemoveMetaAttributes(XmlNode node)
	{
		if (node.Attributes == null)
		{
			return;
		}
		foreach (string metaAttribute in metaAttributes)
		{
			if (node.Attributes[metaAttribute] != null)
			{
				node.Attributes.RemoveNamedItem(metaAttribute);
			}
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			RemoveMetaAttributes(childNode);
		}
	}
}


