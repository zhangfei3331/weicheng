using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class WarningMonitor : BreakdownTester
{
	[XmlIgnore]
	private Queue<DateTime> xsmv3Si13J;

	[XmlIgnore]
	private bool SwDvOuhRxt;

	[XmlAttribute]
	public string ErrorCode;

	[XmlAttribute]
	public double Seconds;

	[XmlAttribute]
	public int Threshold;

	[XmlIgnore]
	public int Code
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Convert.ToInt32(ErrorCode, 16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private WarningMonitor()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		xsmv3Si13J = new Queue<DateTime>();
		base._002Ector();
		Seconds = 600.0;
		Threshold = 3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		bool flag = BreakdownManager.LalQzPqFBI().cx3GAKdZaV().Any([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown P_0) =>
		{
			return P_0.EventCode == Code;
		});
		if (!SwDvOuhRxt && flag)
		{
			DateTime now = DateTime.Now;
			xsmv3Si13J.Enqueue(now);
			while (xsmv3Si13J.Count != 0)
			{
				DateTime dateTime = xsmv3Si13J.First();
				if (!((now - dateTime).TotalSeconds > Seconds) && xsmv3Si13J.Count <= Threshold + 1)
				{
					break;
				}
				xsmv3Si13J.Dequeue();
			}
			if (xsmv3Si13J.Count > Threshold)
			{
				int num = (Code & -15728641) | 0x400000;
				SwDvOuhRxt = flag;
				xsmv3Si13J.Clear();
				return new Breakdown(num, Emergency.Unrecoverable);
			}
		}
		SwDvOuhRxt = flag;
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool hF2vyaSDHM(IBreakdown P_0)
	{
		return P_0.EventCode == Code;
	}
}
