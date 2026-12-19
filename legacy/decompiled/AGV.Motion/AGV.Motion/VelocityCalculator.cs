using System.Runtime.CompilerServices;
using AGV.Motion.Filter;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class VelocityCalculator
{
	private AverageFilter R0L3LCNY1Y;

	private double Mwj3zaDq0F;

	private bool e1jJXZqekl;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void X6M3ZYdd62(int P_0)
	{
		R0L3LCNY1Y.filter_count_ = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocityCalculator()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		R0L3LCNY1Y = new AverageFilter();
		base._002Ector();
		R0L3LCNY1Y.Enable(enable: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gex3VGTTdG()
	{
		e1jJXZqekl = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double Calculate(double position)
	{
		double value = 0.0;
		if (!e1jJXZqekl)
		{
			e1jJXZqekl = true;
		}
		else
		{
			value = (position - Mwj3zaDq0F) / MotionConfig.CycleTime;
			R0L3LCNY1Y.Process(ref value);
		}
		Mwj3zaDq0F = position;
		return value;
	}
}
