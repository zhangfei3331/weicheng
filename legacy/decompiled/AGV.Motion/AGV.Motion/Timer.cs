using System;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class Timer
{
	private DateTime X8039GwJ2V;

	private DateTime el734SfdZx;

	private TimeSpan lup3mYWdo3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Timer()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
		tic();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tic()
	{
		X8039GwJ2V = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void toc()
	{
		el734SfdZx = DateTime.Now;
		lup3mYWdo3 = el734SfdZx - X8039GwJ2V;
		X8039GwJ2V = el734SfdZx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double getMS()
	{
		return lup3mYWdo3.Minutes * 60000 + lup3mYWdo3.Seconds * 1000 + lup3mYWdo3.Milliseconds;
	}
}
