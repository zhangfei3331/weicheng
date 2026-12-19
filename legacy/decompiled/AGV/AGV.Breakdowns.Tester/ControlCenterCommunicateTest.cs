using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ControlCenterCommunicateTest : BreakdownTester
{
	[CompilerGenerated]
	private double aJXv9gnHbU;

	[CompilerGenerated]
	private double rmrvXO49OJ;

	[XmlAttribute]
	public double WarningSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aJXv9gnHbU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aJXv9gnHbU = value;
		}
	}

	[XmlAttribute]
	public double BreakdownSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rmrvXO49OJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rmrvXO49OJ = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (App.AGV.ygfbPDXtbV().abbQwjG9VQ().AddSeconds(WarningSeconds) < DateTime.Now)
		{
			return new Breakdown(35651845, Emergency.Warning);
		}
		if (App.AGV.ygfbPDXtbV().abbQwjG9VQ().AddSeconds(BreakdownSeconds) < DateTime.Now)
		{
			return new Breakdown(36700192, Emergency.Alarm);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ControlCenterCommunicateTest()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
