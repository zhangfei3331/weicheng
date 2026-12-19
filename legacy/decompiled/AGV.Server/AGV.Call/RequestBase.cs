using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace AGV.Call;

public abstract class RequestBase : ICallObject
{
	public Guid Id { get; private set; }

	public ObjectType ObjectType { get; private set; }

	public string ObjectId { get; private set; }

	public int Priority { get; set; }

	public List<CallSetting> Settings { get; private set; }

	public List<Validation> Validations { get; private set; }

	public RequestBase(Guid id, ObjectType objectType, string objectId)
	{
		Id = id;
		ObjectType = objectType;
		ObjectId = objectId;
		Settings = new List<CallSetting>();
		Validations = new List<Validation>();
	}

	internal abstract XmlElement CreateXmlElement(XmlDocument xmldoc);

	internal void SetAttributes(XmlElement element, XmlDocument xmldoc)
	{
		element.SetAttribute("Id", Id.ToString());
		element.SetAttribute("ObjectType", ObjectType.ToString());
		element.SetAttribute("ObjectId", ObjectId);
		if (Priority > 0)
		{
			element.SetAttribute("Priority", Priority.ToString());
		}
		if (Settings.Count > 0)
		{
			foreach (CallSetting setting in Settings)
			{
				XmlElement val = setting.CreateXmlElement(xmldoc);
				((XmlNode)element).AppendChild((XmlNode)(object)val);
			}
		}
		if (Validations.Count <= 0)
		{
			return;
		}
		foreach (Validation validation in Validations)
		{
			XmlElement val2 = validation.CreateXmlElement(xmldoc);
			((XmlNode)element).AppendChild((XmlNode)(object)val2);
		}
	}

	internal static int GetPriority(XmlElement element)
	{
		string attribute = element.GetAttribute("Priority");
		if (int.TryParse(attribute, out var result))
		{
			return result;
		}
		return 0;
	}

	internal static Guid GetId(XmlElement element)
	{
		string attribute = element.GetAttribute("Id");
		return Guid.Parse(attribute);
	}

	internal static ObjectType GetObjectType(XmlElement element)
	{
		string attribute = element.GetAttribute("ObjectType");
		return EnumHelper.ParseObjectType(attribute);
	}

	internal static string GetObjectId(XmlElement element)
	{
		return element.GetAttribute("ObjectId");
	}

	protected void LoadSettings(XmlElement element)
	{
		foreach (XmlElement item in ((IEnumerable)element.GetElementsByTagName("Setting")).OfType<XmlElement>())
		{
			Settings.Add(CallSetting.ParseXml((XmlNode)(object)item));
		}
		foreach (XmlElement item2 in ((IEnumerable)element.GetElementsByTagName("Validation")).OfType<XmlElement>())
		{
			Validations.Add(Validation.Load((XmlNode)(object)item2));
		}
	}
}
