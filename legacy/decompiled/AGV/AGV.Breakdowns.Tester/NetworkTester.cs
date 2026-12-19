using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class NetworkTester : BreakdownTester
{
	[CompilerGenerated]
	private double Tf5G5NPlSV;

	[CompilerGenerated]
	private double b8uGJntomo;

	[CompilerGenerated]
	private string z95G22PaHp;

	private DateTime LxvGPsvxdH;

	private int aiyG9m4kdL;

	[XmlAttribute]
	public double WarningSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Tf5G5NPlSV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Tf5G5NPlSV = value;
		}
	}

	[XmlAttribute]
	public double BreakdownSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return b8uGJntomo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			b8uGJntomo = value;
		}
	}

	[XmlAttribute]
	public string IP
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return z95G22PaHp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			z95G22PaHp = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NetworkTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		IP = "192.168.1.1";
		LxvGPsvxdH = DateTime.Now;
		WarningSeconds = 20.0;
		BreakdownSeconds = 60.0;
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Refresh()
	{
		ThreadPool.QueueUserWorkItem(cRDGlwpV21, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cRDGlwpV21(object P_0)
	{
		try
		{
			IPAddress address = IPAddress.Parse(IP);
			int num = (int)P_0;
			if (new Ping().Send(address, 1000).Status == IPStatus.Success)
			{
				LxvGPsvxdH = DateTime.Now;
			}
			else if (num < 3)
			{
				ThreadPool.QueueUserWorkItem(cRDGlwpV21, num + 1);
			}
		}
		catch (PingException)
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (++aiyG9m4kdL > 1000)
		{
			Refresh();
			aiyG9m4kdL = 0;
		}
		if (LxvGPsvxdH.Add(TimeSpan.FromSeconds(WarningSeconds)) < DateTime.Now)
		{
			return new Breakdown(36700195, Emergency.Alarm);
		}
		if (LxvGPsvxdH.Add(TimeSpan.FromSeconds(BreakdownSeconds)) < DateTime.Now)
		{
			return new Breakdown(35651846, Emergency.Warning);
		}
		return null;
	}
}
