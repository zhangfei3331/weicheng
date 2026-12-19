using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class PIDVelocityController
{
	private double fBblfP1bvE;

	private double tL9lO0Dk4b;

	private double UTkl0ynkYq;

	private double zxflgSZIKR;

	private double quclTvlyFG;

	private double HkVlU4pBtK;

	private double SjPlDVnxxZ;

	private Queue<double> TUilso6rC3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniController(double parameterP, double parameterI, double parameterD, double maxIntegral, double stopConditionV, double stopConditionD)
	{
		fBblfP1bvE = 0.0;
		tL9lO0Dk4b = parameterP;
		UTkl0ynkYq = parameterI;
		zxflgSZIKR = parameterD;
		quclTvlyFG = maxIntegral;
		HkVlU4pBtK = stopConditionV;
		SjPlDVnxxZ = stopConditionD;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetValue(double expectedVelocity, double realVelocity, out bool isCompleted)
	{
		double num = expectedVelocity - realVelocity;
		double num2 = ((TUilso6rC3.Count != 0) ? ((num - TUilso6rC3.First()) / 10.0) : 0.0);
		if (TUilso6rC3.Count == 10)
		{
			TUilso6rC3.Dequeue();
		}
		TUilso6rC3.Enqueue(num);
		fBblfP1bvE += UTkl0ynkYq * num;
		if (fBblfP1bvE > quclTvlyFG)
		{
			fBblfP1bvE = quclTvlyFG;
		}
		else if (fBblfP1bvE < 0.0 - quclTvlyFG)
		{
			fBblfP1bvE = 0.0 - quclTvlyFG;
		}
		if (num * TUilso6rC3.First() < 0.0)
		{
			fBblfP1bvE = 0.0;
		}
		if (Math.Abs(num2 * 10.0) > 0.01)
		{
			fBblfP1bvE = 0.0;
		}
		double result = expectedVelocity + tL9lO0Dk4b * num + fBblfP1bvE + zxflgSZIKR * num2;
		if (Math.Abs(num) < SjPlDVnxxZ && Math.Abs(num2 / MotionConfig.CycleTime) < HkVlU4pBtK)
		{
			isCompleted = true;
			TUilso6rC3.Clear();
			return result;
		}
		isCompleted = false;
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PIDVelocityController()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		TUilso6rC3 = new Queue<double>(10);
		base._002Ector();
	}
}
