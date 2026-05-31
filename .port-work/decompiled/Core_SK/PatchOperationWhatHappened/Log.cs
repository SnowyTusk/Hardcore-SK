using System;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Verse;

namespace PatchOperationWhatHappened;

public class Log : PatchOperationPathed
{
	protected override bool ApplyWorker(XmlDocument xml)
	{
		try
		{
			foreach (object item in xml.SelectNodes(xpath))
			{
				XElement xElement = XElement.Parse((item as XmlNode).OuterXml);
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter writer = XmlWriter.Create(stringBuilder, new XmlWriterSettings
				{
					OmitXmlDeclaration = true,
					Indent = true
				}))
				{
					xElement.Save(writer);
				}
				stringBuilder.Insert(0, xpath + "\n\n");
				Verse.Log.Message(stringBuilder.ToString());
			}
		}
		catch (Exception arg)
		{
			Verse.Log.Message($" FAIL: {xpath} + {arg}");
		}
		return true;
	}
}


