using System;
using System.Xml;

namespace AGV.Call;

public class QueryRequest : RequestBase
{
	public string Question { get; set; }

	public QueryRequest(Guid id, ObjectType objectType, string objectId)
		: base(id, objectType, objectId)
	{
	}

	internal override XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Query");
		SetAttributes(val, xmldoc);
		val.SetAttribute("Question", Question);
		return val;
	}

	internal static QueryRequest ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("Question");
		QueryRequest queryRequest = new QueryRequest(RequestBase.GetId(val), RequestBase.GetObjectType(val), RequestBase.GetObjectId(val));
		queryRequest.Question = attribute;
		queryRequest.Priority = RequestBase.GetPriority(val);
		QueryRequest queryRequest2 = queryRequest;
		queryRequest2.LoadSettings(val);
		return queryRequest2;
	}
}
