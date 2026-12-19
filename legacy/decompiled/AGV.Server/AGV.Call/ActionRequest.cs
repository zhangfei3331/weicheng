using System;
using System.Xml;

namespace AGV.Call;

public class ActionRequest : RequestBase
{
	public string Category { get; set; }

	public string Detail { get; set; }

	public ActionRequest(Guid id, ObjectType objectType, string objectId)
		: base(id, objectType, objectId)
	{
	}

	internal override XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Action");
		SetAttributes(val, xmldoc);
		val.SetAttribute("Category", Category);
		val.SetAttribute("Detail", Detail);
		return val;
	}

	internal static ActionRequest ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("Category");
		string attribute2 = val.GetAttribute("Detail");
		ActionRequest actionRequest = new ActionRequest(RequestBase.GetId(val), RequestBase.GetObjectType(val), RequestBase.GetObjectId(val));
		actionRequest.Category = attribute;
		actionRequest.Detail = attribute2;
		actionRequest.Priority = RequestBase.GetPriority(val);
		ActionRequest actionRequest2 = actionRequest;
		actionRequest2.LoadSettings(val);
		return actionRequest2;
	}
}
