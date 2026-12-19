using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester.Analyzer;

internal abstract class AnalyzerBase
{
	[CompilerGenerated]
	private double wfovuS16Zx;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected double fdKv1UxrSQ()
	{
		return wfovuS16Zx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void KvKvE9RciZ(double P_0)
	{
		wfovuS16Zx = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected AnalyzerBase(double P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		KvKvE9RciZ(P_0);
	}

	protected abstract double Dt8VVoDMDTN();

	protected abstract double SJGVV0iDEFR();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual bool ELxVVM6P87K()
	{
		double num = Dt8VVoDMDTN();
		double num2 = SJGVV0iDEFR();
		return MBWvMKHlXC(num, num2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool MBWvMKHlXC(double P_0, double P_1)
	{
		return cTcvsw4d91(P_0, P_1, fdKv1UxrSQ());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static bool cTcvsw4d91(double P_0, double P_1, double P_2)
	{
		return Math.Abs(P_0 - P_1) < P_2;
	}
}
