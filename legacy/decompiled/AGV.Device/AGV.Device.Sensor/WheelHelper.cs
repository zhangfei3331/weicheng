using System;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Device.Sensor;

internal class WheelHelper
{
	[CompilerGenerated]
	private double RLsqoG1Obs;

	[CompilerGenerated]
	private int I8vqsHDc2r;

	[CompilerGenerated]
	private int ayIqiuGFgh;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double uckq0VL0ey()
	{
		return RLsqoG1Obs;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void EToqCuf9M8(double P_0)
	{
		RLsqoG1Obs = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int xJuq6ve2Td()
	{
		return I8vqsHDc2r;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void DZ9qOeTTo2(int P_0)
	{
		I8vqsHDc2r = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int Km2qIHoRGF()
	{
		return ayIqiuGFgh;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void DixqlfikLy(int P_0)
	{
		ayIqiuGFgh = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WheelHelper()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double kZ8qbEJk5O(int P_0, int P_1, out double P_2, out double P_3)
	{
		P_2 = (double)HaKqv08sCY(xJuq6ve2Td(), P_0) * uckq0VL0ey();
		P_3 = (double)HaKqv08sCY(Km2qIHoRGF(), P_1) * uckq0VL0ey();
		DZ9qOeTTo2(P_0);
		DixqlfikLy(P_1);
		return (P_2 + P_3) / 2.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int HaKqv08sCY(int P_0, int P_1)
	{
		if (B7wqWlCEAL(P_0, P_1))
		{
			if (P_1 > P_0)
			{
				return P_1 - 65536 - P_0;
			}
			return P_1 + 65536 - P_0;
		}
		return P_1 - P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool B7wqWlCEAL(int P_0, int P_1)
	{
		return Math.Abs(P_1 - P_0) > 32768;
	}
}
