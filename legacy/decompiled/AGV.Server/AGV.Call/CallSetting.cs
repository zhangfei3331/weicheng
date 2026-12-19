using System.Xml;

namespace AGV.Call;

public class CallSetting
{
	public string Name { get; private set; }

	public string Value { get; private set; }

	public CallSetting(string name, string value)
	{
		Name = name;
		Value = value;
	}

	internal XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Setting");
		val.SetAttribute("Name", Name);
		val.SetAttribute("Value", Value);
		return val;
	}

	internal static CallSetting ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("Name");
		string attribute2 = val.GetAttribute("Value");
		return new CallSetting(attribute, attribute2);
	}
}
