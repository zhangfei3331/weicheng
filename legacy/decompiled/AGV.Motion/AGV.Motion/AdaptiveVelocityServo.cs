using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class AdaptiveVelocityServo
{
	private double JIX23cdER;

	private double O9rRFwXVe;

	private double Nwi6jtAc8;

	private double j8hv9UU5y;

	private double KvUqoZ7k8;

	private double J7lMXwjyt;

	private double SqRye5hZx;

	private double EwpNhUBjL;

	private double bjAIutZ1Y;

	private Queue<double> rcFoPdOJI;

	private Queue<double> qfarLhSB1;

	private int bPZ5jjBUW;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AdaptiveVelocityServo(double kp, double ki, double kd, double acc, double dec, double max_integral)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		rcFoPdOJI = new Queue<double>();
		qfarLhSB1 = new Queue<double>();
		bPZ5jjBUW = 10;
		base._002Ector();
		Nwi6jtAc8 = kp;
		j8hv9UU5y = ki;
		KvUqoZ7k8 = kd;
		JIX23cdER = acc;
		O9rRFwXVe = dec;
		J7lMXwjyt = max_integral;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniVelocityServo(double velocity)
	{
		bjAIutZ1Y = velocity;
		SqRye5hZx = 0.0;
		EwpNhUBjL = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAcceleration(double acc)
	{
		JIX23cdER = acc;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetValue(double RealVelocity, double SetVelocity, bool integration_set_zero)
	{
		double num = SetVelocity - RealVelocity;
		SqRye5hZx += num * j8hv9UU5y;
		if (integration_set_zero)
		{
			SqRye5hZx = 0.0;
		}
		rcFoPdOJI.Enqueue(num);
		if (rcFoPdOJI.Count > bPZ5jjBUW)
		{
			rcFoPdOJI.Dequeue();
		}
		double num2 = rcFoPdOJI.Average();
		double item = num2 - EwpNhUBjL;
		qfarLhSB1.Enqueue(item);
		if (qfarLhSB1.Count > bPZ5jjBUW)
		{
			qfarLhSB1.Dequeue();
		}
		item = qfarLhSB1.Average();
		double result = Nwi6jtAc8 * num + SqRye5hZx + KvUqoZ7k8 * item;
		EwpNhUBjL = num2;
		return result;
	}
}
