using System;
using System.Runtime.CompilerServices;
using System.Xml;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

public class ControlCenterSetting
{
	[CompilerGenerated]
	private string tQymfQPogl;

	[CompilerGenerated]
	private string n87ma3Gtmv;

	[CompilerGenerated]
	private TimeSpan rPRmpK2Vs9;

	public string Server
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tQymfQPogl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tQymfQPogl = value;
		}
	}

	public string Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return n87ma3Gtmv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			n87ma3Gtmv = value;
		}
	}

	public TimeSpan CommunicateInterval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rPRmpK2Vs9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			rPRmpK2Vs9 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ControlCenterSetting()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ControlCenterSetting GetSettingFromFile(string xmlFile)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ControlCenterSetting controlCenterSetting = new ControlCenterSetting();
		XmlDocument val = new XmlDocument();
		val.Load(xmlFile);
		XmlElement documentElement = val.DocumentElement;
		if (((XmlNode)documentElement).Name != "ControlCenterSetting")
		{
			throw new NotSupportedException();
		}
		XmlNodeList elementsByTagName = documentElement.GetElementsByTagName("Server");
		if (elementsByTagName == null || elementsByTagName.Count != 1)
		{
			throw new NotSupportedException();
		}
		controlCenterSetting.Server = elementsByTagName[0].InnerText;
		XmlNodeList elementsByTagName2 = documentElement.GetElementsByTagName("Id");
		if (elementsByTagName2 == null || elementsByTagName2.Count != 1)
		{
			throw new NotSupportedException();
		}
		controlCenterSetting.Id = elementsByTagName2[0].InnerText;
		XmlNodeList elementsByTagName3 = documentElement.GetElementsByTagName("CommunicateInterval");
		if (elementsByTagName3 == null || elementsByTagName3.Count != 1)
		{
			throw new NotSupportedException();
		}
		controlCenterSetting.CommunicateInterval = TimeSpan.Parse(elementsByTagName3[0].InnerText);
		return controlCenterSetting;
	}
}
