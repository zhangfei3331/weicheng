using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

[DebuggerStepThrough]
public struct Radian
{
	private double OXfeYHyAlM;

	public double Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OXfeYHyAlM;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Radian(double value)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		OXfeYHyAlM = Utils.RoundToPI(value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngle()
	{
		return OXfeYHyAlM * 180.0 / Math.PI;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Radian FromAngle(double angle)
	{
		return new Radian(angle / 180.0 * Math.PI);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator double(Radian radian)
	{
		return radian.Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator Radian(double radian)
	{
		return new Radian(radian);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Radian operator +(Radian a, Radian b)
	{
		return new Radian(a.Value + b.Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Radian operator -(Radian a, Radian b)
	{
		return new Radian(a.Value - b.Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Radian operator -(Radian a, double b)
	{
		return new Radian(a.Value - b);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Radian operator +(Radian a, double b)
	{
		return new Radian(a.Value + b);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return Value.ToString("F6");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ToString(string format)
	{
		return Value.ToString(format);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseWith(Radian radian, double diff)
	{
		return Math.Abs((this - radian).Value) < diff;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsClosed(double radian1, double radian2, double diff)
	{
		return ((Radian)radian1).CloseWith((Radian)radian2, diff);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsClosed(Radian radian1, Radian radian2, double diff)
	{
		return radian1.CloseWith(radian2, diff);
	}
}
