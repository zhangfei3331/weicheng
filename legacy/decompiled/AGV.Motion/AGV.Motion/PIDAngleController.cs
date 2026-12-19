using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.RunStatus;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class PIDAngleController
{
	private double WbGlqBye8p;

	private double gI9lM2wAUr;

	private double xKjly5A3tX;

	private double m9olN6FAsr;

	private double yaHlITWLsf;

	private double VilloY1l4u;

	private double xPjlriJTL9;

	private RunStatusType JaRl5JkAgK;

	private RunStatusType THJlAmxXdd;

	private Queue<double> ByjlGPsU1V;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetIntegralSumToZero()
	{
		WbGlqBye8p = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniController(double parameterP, double parameterI, double parameterD, double maxIntegral, double stopConditionV, double stopConditionD)
	{
		WbGlqBye8p = 0.0;
		gI9lM2wAUr = parameterP;
		xKjly5A3tX = parameterI;
		m9olN6FAsr = parameterD;
		yaHlITWLsf = maxIntegral;
		VilloY1l4u = stopConditionV;
		xPjlriJTL9 = stopConditionD;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetPd(double Pd)
	{
		m9olN6FAsr = Pd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetValue(double expectedAngle, double realAngle, StructMovingParameters movingParameters, EnumAutoState _AutoState, double max_deviationchangerate = 1000000.0, double clear_angle = 0.1, double deadzone = 0.0)
	{
		double num = expectedAngle - realAngle;
		double num2 = ((ByjlGPsU1V.Count != 0) ? ((num - ByjlGPsU1V.First()) / 10.0) : 0.0);
		if (ByjlGPsU1V.Count == 10)
		{
			ByjlGPsU1V.Dequeue();
		}
		ByjlGPsU1V.Enqueue(num);
		JaRl5JkAgK = THJlAmxXdd;
		THJlAmxXdd = movingParameters.RunStatus;
		if (THJlAmxXdd != JaRl5JkAgK || _AutoState == EnumAutoState.Completed)
		{
			WbGlqBye8p = 0.0;
			ByjlGPsU1V.Clear();
		}
		if (WbGlqBye8p > yaHlITWLsf && xKjly5A3tX * num > 0.0)
		{
			WbGlqBye8p = yaHlITWLsf;
		}
		else if (WbGlqBye8p < 0.0 - yaHlITWLsf && xKjly5A3tX * num < 0.0)
		{
			WbGlqBye8p = 0.0 - yaHlITWLsf;
		}
		else
		{
			WbGlqBye8p += xKjly5A3tX * num;
		}
		if (Math.Abs(num2) > 1000000.0)
		{
			num2 = Math.Sign(num2) * 1000000;
		}
		double num3 = gI9lM2wAUr * num + WbGlqBye8p + m9olN6FAsr * num2;
		Logger.LogAGVInformation("运动控制,AnglePID", expectedAngle, realAngle, num, WbGlqBye8p, num2, num3);
		if (num3 > MotionConfig.max_steering_angle - 0.001)
		{
			num3 = MotionConfig.max_steering_angle - 0.001;
		}
		else if (num3 < 0.0 - MotionConfig.max_steering_angle + 0.001)
		{
			num3 = 0.0 - MotionConfig.max_steering_angle + 0.001;
		}
		return num3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PIDAngleController()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		ByjlGPsU1V = new Queue<double>(10);
		base._002Ector();
	}
}
