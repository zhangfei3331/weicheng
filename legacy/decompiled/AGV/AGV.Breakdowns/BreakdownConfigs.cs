using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns;

public class BreakdownConfigs
{
	[CompilerGenerated]
	private BreakdownTester[] XnxQaueh7F;

	[CompilerGenerated]
	private int hvHQp10MJr;

	public BreakdownTester[] All
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XnxQaueh7F;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XnxQaueh7F = value;
		}
	}

	[XmlAttribute]
	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hvHQp10MJr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hvHQp10MJr = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BreakdownConfigs()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static BreakdownConfigs UmTQgIJ1nH(string P_0)
	{
		return jJOQfCtrxw().MSxHEX1eKj(P_0) as BreakdownConfigs;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static XmlSerializer jJOQfCtrxw()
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
		Type[] types = typeof(BreakdownConfigs).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsSubclassOf(typeof(BreakdownTester)) && !type.IsAbstract)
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
		val2.Add(typeof(BreakdownConfigs), "All", val);
		return new XmlSerializer(typeof(BreakdownConfigs), val2);
	}
}
