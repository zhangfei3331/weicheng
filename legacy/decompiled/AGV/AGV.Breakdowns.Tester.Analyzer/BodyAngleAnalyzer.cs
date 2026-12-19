using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester.Analyzer;

internal class BodyAngleAnalyzer : AnalyzerBase
{
	private VelocitySensor EgsvcL2tYB;

	private ISteeringCoder KmhvK2tSTJ;

	private Gyroscope Wy1vVsUdER;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BodyAngleAnalyzer()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(0.1);
		EgsvcL2tYB = AGV.Sensor.SencerManager.Manager.Devices.OfType<VelocitySensor>().First();
		KmhvK2tSTJ = AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		Wy1vVsUdER = AGV.Sensor.SencerManager.Manager.Devices.OfType<Gyroscope>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double Dt8VVoDMDTN()
	{
		return Wy1vVsUdER.RadianChanged;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double SJGVV0iDEFR()
	{
		double a = (KmhvK2tSTJ.LastRadian + KmhvK2tSTJ.Radian) / 2.0;
		double num = App.AGV.kpDb49tlZJ().Length / Math.Sin(a);
		return EgsvcL2tYB.Distance / num;
	}
}
