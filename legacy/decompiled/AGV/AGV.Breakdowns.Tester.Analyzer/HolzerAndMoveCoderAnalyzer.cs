using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester.Analyzer;

internal class HolzerAndMoveCoderAnalyzer : AnalyzerBase
{
	private VelocitySensor RM0vSvuSc2;

	private WheelCoder PGJvF2oKxS;

	private double GIfvn5FuXr;

	private double seGv757B9S;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HolzerAndMoveCoderAnalyzer()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(0.005);
		RM0vSvuSc2 = AGV.Sensor.SencerManager.Manager.Devices.OfType<VelocitySensor>().First();
		PGJvF2oKxS = AGV.Sensor.SencerManager.Manager.Devices.OfType<WheelCoder>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double Dt8VVoDMDTN()
	{
		return GIfvn5FuXr = Math.Abs(RM0vSvuSc2.Distance);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double SJGVV0iDEFR()
	{
		return seGv757B9S = Math.Abs(PGJvF2oKxS.LeftDistance * 0.4827 + PGJvF2oKxS.RightDistance * 0.5173);
	}
}
