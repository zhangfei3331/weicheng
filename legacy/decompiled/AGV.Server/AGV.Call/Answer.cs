using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace AGV.Call;

public class Answer
{
	public Guid Id { get; set; }

	public string Info { get; set; }

	public AnswerResult Result { get; set; }

	public CallSetting[] Settings { get; set; }

	internal XmlElement CreateXmlElement(XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("Answer");
		val.SetAttribute("Id", Id.ToString());
		val.SetAttribute("Result", Result.ToString());
		if (!string.IsNullOrWhiteSpace(Info))
		{
			val.SetAttribute("Information", Info.ToString());
		}
		if (Settings != null)
		{
			CallSetting[] settings = Settings;
			foreach (CallSetting callSetting in settings)
			{
				XmlElement val2 = callSetting.CreateXmlElement(xmldoc);
				((XmlNode)val).AppendChild((XmlNode)(object)val2);
			}
		}
		return val;
	}

	internal static Answer ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("Id");
		string attribute2 = val.GetAttribute("Information");
		string attribute3 = val.GetAttribute("Result");
		List<CallSetting> list = new List<CallSetting>();
		foreach (XmlElement item in ((IEnumerable)val.GetElementsByTagName("Setting")).OfType<XmlElement>())
		{
			list.Add(CallSetting.ParseXml((XmlNode)(object)item));
		}
		Answer answer = new Answer();
		answer.Id = Guid.Parse(attribute);
		answer.Info = attribute2;
		answer.Result = (AnswerResult)Enum.Parse(typeof(AnswerResult), attribute3);
		answer.Settings = list.ToArray();
		return answer;
	}
}
