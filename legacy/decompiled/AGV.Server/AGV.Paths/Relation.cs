using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml;

namespace AGV.Paths;

[DebuggerDisplay("{PathNo}=>{ParkId}")]
[DebuggerStepThrough]
public class Relation
{
	public string ParkId { get; set; }

	public string PathNo { get; set; }

	public string Function { get; set; }

	public static IEnumerable<Relation> FromXml(string config)
	{
		XmlDocument xmldoc = new XmlDocument();
		xmldoc.Load(config);
		int levelCount = 1;
		int levelScope = 1000;
		if (xmldoc.DocumentElement.HasAttribute("LevelCount"))
		{
			levelCount = int.Parse(((XmlNode)((XmlNode)xmldoc.DocumentElement).Attributes["LevelCount"]).Value);
			if (xmldoc.DocumentElement.HasAttribute("LevelScope"))
			{
				levelScope = int.Parse(((XmlNode)((XmlNode)xmldoc.DocumentElement).Attributes["LevelScope"]).Value);
			}
		}
		if (((XmlNode)xmldoc.DocumentElement).ChildNodes == null)
		{
			yield break;
		}
		foreach (XmlElement item in ((IEnumerable)((XmlNode)xmldoc.DocumentElement).ChildNodes).OfType<XmlElement>())
		{
			Relation relation = ParseXml(item);
			for (int i = 0; i < levelCount; i++)
			{
				yield return relation.Create(i, levelScope);
			}
		}
	}

	private static Relation ParseXml(XmlElement node)
	{
		Relation relation = new Relation();
		relation.ParkId = node.GetAttribute("ParkId");
		relation.PathNo = node.GetAttribute("PathNo");
		relation.Function = node.GetAttribute("Function");
		return relation;
	}

	private Relation Create(int level, int levelScope)
	{
		Relation relation = new Relation();
		relation.ParkId = (int.Parse(ParkId) + levelScope * level).ToString();
		relation.PathNo = PathNo;
		relation.Function = Function;
		return relation;
	}
}
