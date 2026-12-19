using System;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Diagnoser;

public class SimpleOdometer
{
	private double p8tbGPI2H2;

	private double LTkbu2RD9a;

	private double LmNbKRAspQ;

	private Point KJ3b8YcIRf;

	private Point zLabhhFpNp;

	private double JdIbe6uBEI;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		p8tbGPI2H2 = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double AccumulateOdom(Posture steering_posture)
	{
		Point position = steering_posture.GetPosition();
		double num = position.DistanceFrom(KJ3b8YcIRf);
		double num2 = LTkbu2RD9a * MotionConfig.CycleTime;
		if (num > num2)
		{
			num = num2;
			p8tbGPI2H2 += num;
			zLabhhFpNp = position;
		}
		else
		{
			num = position.DistanceFrom(zLabhhFpNp);
			if (num > LmNbKRAspQ)
			{
				p8tbGPI2H2 += num;
				zLabhhFpNp = position;
			}
		}
		KJ3b8YcIRf = position;
		return p8tbGPI2H2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double AccumulateOdom(double current_pos)
	{
		double value = current_pos - JdIbe6uBEI;
		if (Math.Abs(value) > LmNbKRAspQ)
		{
			p8tbGPI2H2 += Math.Abs(value);
			JdIbe6uBEI = current_pos;
		}
		return p8tbGPI2H2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SimpleOdometer()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		LTkbu2RD9a = 3.0;
		LmNbKRAspQ = 0.01;
		KJ3b8YcIRf = new Point(0.0, 0.0);
		zLabhhFpNp = new Point(0.0, 0.0);
		base._002Ector();
	}
}
