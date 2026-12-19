using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class VelocityServo
{
	private double siPbQslrBn;

	private double oxJbnC7MDQ;

	private double B9HbBExEKq;

	private double IMsbCFpZu4;

	private double tvpbpqO8U5;

	private double ltxbaVCHqf;

	private double fhdb2GoqGX;

	private double PJJbRAHsZg;

	private double QC6b6ccG2e;

	private Queue<double> N9vbvJfn7i;

	private Queue<double> JIdbqw0KPa;

	private int cxhbM8jS8j;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocityServo(double kp, double ki, double kd, double acc, double dec, double max_integral)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		N9vbvJfn7i = new Queue<double>();
		JIdbqw0KPa = new Queue<double>();
		cxhbM8jS8j = 10;
		base._002Ector();
		B9HbBExEKq = kp;
		IMsbCFpZu4 = ki;
		tvpbpqO8U5 = kd;
		siPbQslrBn = acc;
		oxJbnC7MDQ = dec;
		ltxbaVCHqf = max_integral;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniVelocityServo(double velocity, double last_cmd)
	{
		double num = ((!(last_cmd * velocity < 0.0)) ? Math.Min(Math.Abs(velocity), Math.Abs(last_cmd)) : 0.0);
		QC6b6ccG2e = (double)Math.Sign(velocity) * num;
		fhdb2GoqGX = 0.0;
		PJJbRAHsZg = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAcceleration(double acc)
	{
		siPbQslrBn = acc;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetValue(double RealVelocity, double SetVelocity)
	{
		if (SetVelocity > 0.0 && SetVelocity > QC6b6ccG2e + siPbQslrBn * MotionConfig.CycleTime)
		{
			QC6b6ccG2e += siPbQslrBn * MotionConfig.CycleTime;
		}
		else if (SetVelocity < 0.0 && SetVelocity < QC6b6ccG2e - siPbQslrBn * MotionConfig.CycleTime)
		{
			QC6b6ccG2e -= siPbQslrBn * MotionConfig.CycleTime;
		}
		else if (SetVelocity > QC6b6ccG2e + oxJbnC7MDQ * MotionConfig.CycleTime && SetVelocity <= 0.0)
		{
			QC6b6ccG2e += oxJbnC7MDQ * MotionConfig.CycleTime;
			QC6b6ccG2e = Math.Min(0.0, QC6b6ccG2e);
		}
		else if (SetVelocity < QC6b6ccG2e - oxJbnC7MDQ * MotionConfig.CycleTime && SetVelocity >= 0.0)
		{
			QC6b6ccG2e -= oxJbnC7MDQ * MotionConfig.CycleTime;
			QC6b6ccG2e = Math.Max(0.0, QC6b6ccG2e);
		}
		else
		{
			QC6b6ccG2e = SetVelocity;
		}
		double num = QC6b6ccG2e - RealVelocity;
		fhdb2GoqGX += num * IMsbCFpZu4;
		if (fhdb2GoqGX > ltxbaVCHqf)
		{
			fhdb2GoqGX = ltxbaVCHqf;
		}
		else if (fhdb2GoqGX < 0.0 - ltxbaVCHqf)
		{
			fhdb2GoqGX = 0.0 - ltxbaVCHqf;
		}
		N9vbvJfn7i.Enqueue(num);
		if (N9vbvJfn7i.Count > cxhbM8jS8j)
		{
			N9vbvJfn7i.Dequeue();
		}
		double num2 = N9vbvJfn7i.Average();
		double item = num2 - PJJbRAHsZg;
		JIdbqw0KPa.Enqueue(item);
		if (JIdbqw0KPa.Count > cxhbM8jS8j)
		{
			JIdbqw0KPa.Dequeue();
		}
		item = JIdbqw0KPa.Average();
		double result = QC6b6ccG2e + B9HbBExEKq * num + fhdb2GoqGX + tvpbpqO8U5 * item;
		PJJbRAHsZg = num2;
		return result;
	}
}
