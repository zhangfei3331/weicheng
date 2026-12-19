using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using AGV.Breakdowns;
using AGV.Data;
using AGV.ErrorCode;
using AGV.Pallet;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV;

internal class RearLaserSetting
{
	private class LaserChannel : RunStatusCondition
	{
		[CompilerGenerated]
		private int ju5vzHotUP;

		private string jtsMTPnHKQ;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public int SRtvZUZTD6()
		{
			return ju5vzHotUP;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void hbLvdxGQIE(int P_0)
		{
			ju5vzHotUP = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			hbLvdxGQIE(this.GetIntegerFromSubElement(P_0, "后激光通道"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override string ToString()
		{
			if (jtsMTPnHKQ == null)
			{
				jtsMTPnHKQ = string.Concat(SRtvZUZTD6().ToString());
			}
			return jtsMTPnHKQ;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LaserChannel()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private FileChangeWatch i1Jt6GVWgY;

	private PostureRegionConfigs<LaserChannel> CxXtLD0ag0;

	private LaserChannel c3NtxMlVsq;

	private static int RiQt0yVWOO;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RearLaserSetting()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		uMDtlBRM5s();
		i1Jt6GVWgY = new FileChangeWatch("Config\\LaserScanerStop.config", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			uMDtlBRM5s();
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uMDtlBRM5s()
	{
		PostureRegionConfigs<LaserChannel> value = new PostureRegionConfigs<LaserChannel>("Config\\LaserScanerStop.config");
		Interlocked.Exchange(ref CxXtLD0ag0, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string Wc0t5vrXZR()
	{
		if (c3NtxMlVsq == null)
		{
			return "";
		}
		return c3NtxMlVsq.SRtvZUZTD6().ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static int lm9tPgP0I2()
	{
		return RiQt0yVWOO;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static void bqAt90RDdO(int P_0)
	{
		RiQt0yVWOO = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void jkBtJyxllm()
	{
		if (!CxXtLD0ag0.GhwejCucwC(out var first))
		{
			first = CxXtLD0ag0.First;
		}
		if (first != null)
		{
			if (c3NtxMlVsq == null || c3NtxMlVsq.SRtvZUZTD6() != first.SRtvZUZTD6())
			{
				LogManager.GetLogger("Safety").Debug($"change rear laser channel:{first.SRtvZUZTD6()}");
			}
			RiQt0yVWOO = ForkingPerceptionMethod.WDEyCkKS8v(Convert.ToInt32(first.SRtvZUZTD6()));
			if (RiQt0yVWOO == 0)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.RearLaser, Emergency.Alarm));
			}
		}
		else
		{
			RiQt0yVWOO = 3;
		}
		c3NtxMlVsq = first;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RearLaserSetting()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		RiQt0yVWOO = 3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void ahtt2yXo7r()
	{
		uMDtlBRM5s();
	}
}
