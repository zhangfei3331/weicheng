using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class PIDPositionController
{
	private double ekuluDVTlc;

	private double a14lKyM2Ca;

	private double C1Ll8SP1RI;

	private double xeGlhhu3IV;

	private double DlXleQ7Asd;

	private double tJ0ljXAtxS;

	private double oEVlHOsia1;

	private int DWHlSqkZ4V;

	private Queue<double> vEclkZZQ6w;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniController(double parameterP, double parameterI, double parameterD, double maxIntegral, double stopConditionV, double stopConditionD)
	{
		ekuluDVTlc = 0.0;
		a14lKyM2Ca = parameterP;
		C1Ll8SP1RI = parameterI;
		xeGlhhu3IV = parameterD;
		DlXleQ7Asd = maxIntegral;
		tJ0ljXAtxS = stopConditionV;
		oEVlHOsia1 = stopConditionD;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetPd(double Pd)
	{
		xeGlhhu3IV = Pd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetFilterTime(int filter_time)
	{
		if (filter_time > 1)
		{
			DWHlSqkZ4V = filter_time;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetValue(double expectedPosition, double realPosition, out bool isCompleted, double max_deviationchangerate = 100.0, double clear_velocity = 0.1, double deadzone = 0.0)
	{
		double num = expectedPosition - realPosition;
		double num2 = ((vEclkZZQ6w.Count != 0) ? ((num - vEclkZZQ6w.First()) / (double)DWHlSqkZ4V) : 10000.0);
		while (vEclkZZQ6w.Count >= DWHlSqkZ4V)
		{
			vEclkZZQ6w.Dequeue();
		}
		vEclkZZQ6w.Enqueue(num);
		ekuluDVTlc += C1Ll8SP1RI * num;
		if (ekuluDVTlc > DlXleQ7Asd)
		{
			ekuluDVTlc = DlXleQ7Asd;
		}
		else if (ekuluDVTlc < 0.0 - DlXleQ7Asd)
		{
			ekuluDVTlc = 0.0 - DlXleQ7Asd;
		}
		if (num * vEclkZZQ6w.First() < 0.0)
		{
			ekuluDVTlc = 0.0;
		}
		if (Math.Abs(num) < deadzone)
		{
			ekuluDVTlc = 0.0;
		}
		if (Math.Abs(num2 * 100.0) > clear_velocity)
		{
			ekuluDVTlc = 0.0;
		}
		if (Math.Abs(num2) > max_deviationchangerate)
		{
			num2 = (double)Math.Sign(num2) * max_deviationchangerate;
		}
		double result = a14lKyM2Ca * num + ekuluDVTlc + xeGlhhu3IV * num2;
		if (Math.Abs(num) < oEVlHOsia1 && Math.Abs(num2 / MotionConfig.CycleTime) < tJ0ljXAtxS)
		{
			isCompleted = true;
			vEclkZZQ6w.Clear();
			return result;
		}
		isCompleted = false;
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PIDPositionController()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		DWHlSqkZ4V = 10;
		vEclkZZQ6w = new Queue<double>();
		base._002Ector();
	}
}
