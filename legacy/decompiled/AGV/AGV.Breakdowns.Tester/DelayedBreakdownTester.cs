using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class DelayedBreakdownTester : BreakdownTester
{
	private DateTime IY5GEP0eiP;

	[CompilerGenerated]
	private int N0LGC5fGNW;

	[XmlAttribute]
	public int Tolerance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return N0LGC5fGNW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			N0LGC5fGNW = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DelayedBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Tolerance = 500;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (IY5GEP0eiP == DateTime.MinValue)
		{
			IY5GEP0eiP = DateTime.Now;
		}
		TimeSpan timeSpan = DateTime.Now - IY5GEP0eiP;
		IY5GEP0eiP = DateTime.Now;
		if (timeSpan.TotalMilliseconds > (double)Tolerance)
		{
			return bjPG1cI9c5();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Breakdown bjPG1cI9c5()
	{
		return new Breakdown(37748762, Emergency.Unrecoverable);
	}
}
