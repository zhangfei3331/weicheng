using System;
using System.Xml;

namespace AGV.Call;

public class Validation
{
	public string ObjectId { get; set; }

	public ObjectType ObjectType { get; set; }

	public string Property { get; set; }

	public StringMatchType StringMatchType { get; set; }

	public string Value { get; set; }

	internal XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Validation");
		val.SetAttribute("ObjectId", ObjectId);
		val.SetAttribute("ObjectType", ObjectType.ToString());
		val.SetAttribute("Property", Property);
		if (StringMatchType != StringMatchType.Equals)
		{
			val.SetAttribute("StringMatchType", StringMatchType.ToString());
		}
		val.SetAttribute("Value", Value);
		return val;
	}

	internal static Validation Load(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		StringMatchType stringMatchType = StringMatchType.Equals;
		if (val.HasAttribute("StringMatchType"))
		{
			stringMatchType = (StringMatchType)Enum.Parse(typeof(StringMatchType), val.GetAttribute("StringMatchType"));
		}
		Validation validation = new Validation();
		validation.ObjectId = val.GetAttribute("ObjectId");
		validation.ObjectType = EnumHelper.ParseObjectType(val.GetAttribute("ObjectType"));
		validation.Property = val.GetAttribute("Property");
		validation.StringMatchType = stringMatchType;
		validation.Value = val.GetAttribute("Value");
		return validation;
	}
}
