using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Paths;

[DebuggerStepThrough]
public struct PathSegment : IEquatable<PathSegment>
{
	private double nItrAegSko;

	private double vbarQDVNUZ;

	private double dqTr4J2PF1;

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return nItrAegSko;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return vbarQDVNUZ;
		}
	}

	public double R
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return dqTr4J2PF1;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathSegment(double x, double y, double r)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		nItrAegSko = x;
		vbarQDVNUZ = y;
		dqTr4J2PF1 = r;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PathSegment Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		double x = double.Parse(array[0]);
		double y = double.Parse(array[1]);
		double r = double.Parse(array[2]);
		return new PathSegment(x, y, r);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return ToString("F3");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ToString(string format)
	{
		return $"{X.ToString(format)},{Y.ToString(format)},{R.ToString(format)}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point GetPoint()
	{
		return new Point(X, Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(PathSegment a, PathSegment b)
	{
		if (Xy7rbYKc2m(a.X, b.X) && Xy7rbYKc2m(a.Y, b.Y))
		{
			return Xy7rbYKc2m(a.R, b.R);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(PathSegment a, PathSegment b)
	{
		return !(a == b);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool Xy7rbYKc2m(double P_0, double P_1)
	{
		return Math.Abs(P_0 - P_1) < 0.001;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(PathSegment other)
	{
		return this == other;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() == GetType())
		{
			return this == (PathSegment)obj;
		}
		return base.Equals(obj);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return nItrAegSko.GetHashCode() | vbarQDVNUZ.GetHashCode() | dqTr4J2PF1.GetHashCode();
	}
}
