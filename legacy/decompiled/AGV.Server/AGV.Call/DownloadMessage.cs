using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace AGV.Call;

public class DownloadMessage
{
	private List<ICallObjectState> _states = new List<ICallObjectState>();

	private List<CallSetting> _settings = new List<CallSetting>();

	public Guid Id { get; set; }

	public string Information { get; set; }

	public List<Answer> Answers { get; set; }

	public IEnumerable<CallSetting> Settings => _settings;

	public IEnumerable<ICallObjectState> States => _states;

	public DownloadMessage()
	{
		Answers = new List<Answer>();
	}

	public void AddStates(IEnumerable<ICallObjectState> states)
	{
		_states.AddRange(states);
	}

	public void AddSettings(IEnumerable<CallSetting> settings)
	{
		foreach (CallSetting setting in settings)
		{
			AddSetting(setting);
		}
	}

	public void AddSetting(CallSetting setting)
	{
		if (_settings.All((CallSetting item) => item.Name != setting.Name))
		{
			_settings.Add(setting);
		}
	}

	public string ToXml()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlElement val2 = val.CreateElement("Download");
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		val2.SetAttribute("Id", Id.ToString());
		if (!string.IsNullOrWhiteSpace(Information))
		{
			XmlElement val3 = val.CreateElement("Information");
			((XmlNode)val3).Value = Information;
			((XmlNode)val2).AppendChild((XmlNode)(object)val3);
		}
		foreach (Answer answer in Answers)
		{
			((XmlNode)val2).AppendChild((XmlNode)(object)answer.CreateXmlElement(val));
		}
		if (_states.Count > 0)
		{
			XmlElement val4 = val.CreateElement("States");
			((XmlNode)val2).AppendChild((XmlNode)(object)val4);
			foreach (ICallObjectState state in _states)
			{
				((XmlNode)val4).AppendChild((XmlNode)(object)state.CreateXmlElement(val));
			}
		}
		if (_settings.Count > 0)
		{
			foreach (CallSetting setting in _settings)
			{
				((XmlNode)val2).AppendChild((XmlNode)(object)setting.CreateXmlElement(val));
			}
		}
		return ((XmlNode)val).InnerXml;
	}

	public static DownloadMessage ParseXml(string xml)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		((XmlNode)val).InnerXml = xml;
		return GetMessageFromDoc(val);
	}

	public static DownloadMessage Prase(byte[] data, int offset, int length)
	{
		using MemoryStream inStream = new MemoryStream(data, offset, length);
		return Prase(inStream);
	}

	public static DownloadMessage Prase(Stream inStream)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		val.Load(inStream);
		return GetMessageFromDoc(val);
	}

	private static DownloadMessage GetMessageFromDoc(XmlDocument doc)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		XmlElement documentElement = doc.DocumentElement;
		string attribute = documentElement.GetAttribute("Id");
		DownloadMessage downloadMessage = new DownloadMessage();
		downloadMessage.Id = Guid.Parse(attribute);
		DownloadMessage downloadMessage2 = downloadMessage;
		foreach (XmlNode childNode in ((XmlNode)documentElement).ChildNodes)
		{
			XmlNode val = childNode;
			switch (val.Name)
			{
			case "Information":
				downloadMessage2.Information = val.Value;
				break;
			case "Settings":
				foreach (XmlNode childNode2 in val.ChildNodes)
				{
					XmlNode node2 = childNode2;
					downloadMessage2._settings.Add(CallSetting.ParseXml(node2));
				}
				break;
			case "Answer":
				downloadMessage2.Answers.Add(Answer.ParseXml(val));
				break;
			case "States":
				foreach (XmlNode childNode3 in val.ChildNodes)
				{
					XmlNode node = childNode3;
					downloadMessage2._states.Add(CallObjectState.ParseXml(node));
				}
				break;
			}
		}
		return downloadMessage2;
	}
}
