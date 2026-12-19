using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using System.Xml.Serialization;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ControlRegionExistsTester : BreakdownTester
{
	[CompilerGenerated]
	private int Bj0GwrHBxf;

	private DispatcherTimer u8UGyJqNiC;

	private IBreakdown L2VG3lUj5M;

	[XmlAttribute]
	public int Interval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Bj0GwrHBxf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Bj0GwrHBxf = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ControlRegionExistsTester()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		u8UGyJqNiC = new DispatcherTimer();
		base._002Ector();
		Interval = 1000;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	~ControlRegionExistsTester()
	{
		try
		{
			u8UGyJqNiC.Stop();
		}
		finally
		{
			base.Finalize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		u8UGyJqNiC.Interval = TimeSpan.FromMilliseconds(Interval);
		u8UGyJqNiC.Tick += pwpGBbnivT;
		u8UGyJqNiC.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pwpGBbnivT(object P_0, EventArgs P_1)
	{
		if (!File.Exists("config\\ControlRegions.config"))
		{
			L2VG3lUj5M = ErrorCodeDictionary.Dictionary.LookUp(37749261);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		return Interlocked.Exchange(ref L2VG3lUj5M, null);
	}
}
