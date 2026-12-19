using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Xml;

namespace AGV.Paths;

[DebuggerDisplay("{SourceDistrict}=>{TargetDistrict}")]
[DebuggerStepThrough]
public class Port : IEquatable<Port>
{
	public class PostureAndDirection
	{
		public Posture Posture { get; private set; }

		public bool? Forward { get; private set; }

		public PostureAndDirection(Posture posture, bool? forward)
		{
			Posture = posture;
			Forward = forward;
		}
	}

	public string SourceDistrict { get; private set; }

	public string TargetDistrict { get; private set; }

	public string DeviceId { get; private set; }

	public IList<PostureAndDirection> PostureAndDirectionCollection { get; private set; }

	private Port()
	{
	}

	public static IEnumerable<Port> LoadPorts(string config)
	{
		XmlDocument xmlDoc = new XmlDocument();
		xmlDoc.Load(config);
		if (((XmlNode)xmlDoc.DocumentElement).ChildNodes == null)
		{
			yield break;
		}
		foreach (XmlElement item in ((IEnumerable)((XmlNode)xmlDoc.DocumentElement).ChildNodes).OfType<XmlElement>())
		{
			if (((XmlNode)item).Name == "Port")
			{
				yield return ParseXml(item);
			}
		}
	}

	private static Port ParseXml(XmlElement node)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		List<PostureAndDirection> list = new List<PostureAndDirection>();
		foreach (XmlElement item in node.GetElementsByTagName("PostureAndDirection"))
		{
			XmlElement val = item;
			bool? forward = null;
			if (val.HasAttribute("Forward"))
			{
				string value = ((XmlNode)((XmlNode)val).Attributes["Forward"]).Value;
			}
			Posture posture = Posture.Parse(((XmlNode)val).InnerText);
			list.Add(new PostureAndDirection(posture, forward));
		}
		Port port = new Port();
		port.SourceDistrict = node.GetAttribute("SourceDistrict");
		port.TargetDistrict = node.GetAttribute("TargetDistrict");
		port.DeviceId = node.GetAttribute("DeviceId");
		port.PostureAndDirectionCollection = list.AsReadOnly();
		return port;
	}

	public bool Equals(Port other)
	{
		return SourceDistrict == other.SourceDistrict && TargetDistrict == other.TargetDistrict && DeviceId == other.DeviceId;
	}
}
