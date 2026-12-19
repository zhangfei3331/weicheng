using System;
using System.Xml;

namespace AGV.Call;

public class ChangeRequest : RequestBase
{
	public string Property { get; set; }

	public string Source { get; set; }

	public string Target { get; set; }

	public ChangeRequest(Guid id, ObjectType objectType, string objectId)
		: base(id, objectType, objectId)
	{
	}

	internal override XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Change");
		SetAttributes(val, xmldoc);
		val.SetAttribute("Property", Property);
		val.SetAttribute("Source", Source);
		val.SetAttribute("Target", Target);
		return val;
	}

	internal static ChangeRequest ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("Property");
		string attribute2 = val.GetAttribute("Source");
		string attribute3 = val.GetAttribute("Target");
		ChangeRequest changeRequest = new ChangeRequest(RequestBase.GetId(val), RequestBase.GetObjectType(val), RequestBase.GetObjectId(val));
		changeRequest.Property = attribute;
		changeRequest.Source = attribute2;
		changeRequest.Target = attribute3;
		changeRequest.Priority = RequestBase.GetPriority(val);
		ChangeRequest changeRequest2 = changeRequest;
		changeRequest2.LoadSettings(val);
		return changeRequest2;
	}
}
