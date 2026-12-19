using System;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Data;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class MockDataAdapter : DataAdapterBase
{
	[CompilerGenerated]
	private byte[] QD1BCKaIrx;

	[CompilerGenerated]
	private TimeSpan YjfBuobwu0;

	[CompilerGenerated]
	private MockConfigurable gevBcBFOhr;

	private int zvuBKOWtMH;

	public override bool IsOpened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public byte[] BP7BpwNLXX()
	{
		return QD1BCKaIrx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void vtGBmAYIAw(byte[] P_0)
	{
		QD1BCKaIrx = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TimeSpan e8fBGfVRZL()
	{
		return YjfBuobwu0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void LVWBvKX0b1(TimeSpan P_0)
	{
		YjfBuobwu0 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MockConfigurable cl3Bs5PSrI()
	{
		return gevBcBFOhr;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void bkRB1FjvA6(MockConfigurable P_0)
	{
		gevBcBFOhr = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Read(byte[] P_0, int P_1, int P_2)
	{
		if (zvuBKOWtMH > 0)
		{
			zvuBKOWtMH--;
		}
		else
		{
			SpinWait.SpinUntil([MethodImpl(MethodImplOptions.NoInlining)] () =>
			{
				return false;
			}, e8fBGfVRZL());
			zvuBKOWtMH = cl3Bs5PSrI().FrequencyMutiplier - 1;
		}
		Array.Copy(BP7BpwNLXX(), 0, P_0, P_1, BP7BpwNLXX().Length);
		return BP7BpwNLXX().Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override bool WriteCore(byte[] P_0, int P_1, int P_2)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockDataAdapter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
