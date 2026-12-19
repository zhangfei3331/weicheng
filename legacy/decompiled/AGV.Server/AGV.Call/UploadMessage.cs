using System;
using System.Collections.Generic;
using System.Xml;

namespace AGV.Call;

public class UploadMessage
{
	public Guid Id { get; private set; }

	public string ClientType { get; private set; }

	public string UserId { get; private set; }

	public string Group { get; private set; }

	public RequestBase[] Requests { get; set; }

	public UploadMessage(Guid id, string clientType, string userId, string group)
	{
		Id = id;
		ClientType = clientType;
		UserId = userId;
		Group = group ?? "";
	}

	public string ToXml()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlElement val2 = val.CreateElement("Upload");
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		val2.SetAttribute("Id", Id.ToString());
		val2.SetAttribute("ClientType", ClientType.ToString());
		val2.SetAttribute("UserId", UserId);
		val2.SetAttribute("Group", Group);
		RequestBase[] requests = Requests;
		foreach (RequestBase requestBase in requests)
		{
			((XmlNode)val2).AppendChild((XmlNode)(object)requestBase.CreateXmlElement(val));
		}
		return ((XmlNode)val).OuterXml;
	}

	public static UploadMessage ParseXml(string xml)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		((XmlNode)val).InnerXml = xml;
		XmlElement documentElement = val.DocumentElement;
		string attribute = documentElement.GetAttribute("Id");
		string attribute2 = documentElement.GetAttribute("UserId");
		string attribute3 = documentElement.GetAttribute("ClientType");
		string attribute4 = documentElement.GetAttribute("Group");
		UploadMessage uploadMessage = new UploadMessage(Guid.Parse(attribute), attribute3, attribute2, attribute4);
		List<RequestBase> list = new List<RequestBase>();
		foreach (XmlNode childNode in ((XmlNode)documentElement).ChildNodes)
		{
			XmlNode val2 = childNode;
			switch (val2.Name)
			{
			case "Change":
				list.Add(ChangeRequest.ParseXml(val2));
				break;
			case "Action":
				list.Add(ActionRequest.ParseXml(val2));
				break;
			case "Query":
				list.Add(QueryRequest.ParseXml(val2));
				break;
			}
		}
		uploadMessage.Requests = list.ToArray();
		return uploadMessage;
	}
}
