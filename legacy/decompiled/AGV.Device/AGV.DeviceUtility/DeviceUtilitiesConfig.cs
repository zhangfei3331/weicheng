using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class DeviceUtilitiesConfig
{
	[CompilerGenerated]
	private List<DeviceUtilityBase> lGwPX3WZZ7;

	[CompilerGenerated]
	private int IFMPkn3I0v;

	public List<DeviceUtilityBase> All
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lGwPX3WZZ7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			lGwPX3WZZ7 = value;
		}
	}

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return IFMPkn3I0v;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			IFMPkn3I0v = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DeviceUtilitiesConfig LoadFile(string xmlFile)
	{
		return (DeviceUtilitiesConfig)j2YP7TZ9ae().VMQhTDuqx(xmlFile);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static XmlSerializer j2YP7TZ9ae()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		XmlAttributes val = new XmlAttributes();
		Type[] types = typeof(DeviceUtilitiesConfig).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (!type.IsAbstract && type.IsSubclassOf(typeof(DeviceUtilityBase)))
			{
				val.XmlElements.Add(new XmlElementAttribute
				{
					IsNullable = true,
					ElementName = type.Name,
					Type = type
				});
			}
		}
		XmlAttributeOverrides val2 = new XmlAttributeOverrides();
		val2.Add(typeof(DeviceUtilitiesConfig), "All", val);
		return new XmlSerializer(typeof(DeviceUtilitiesConfig), val2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeviceUtilitiesConfig()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
