using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

[DebuggerStepThrough]
public struct Point
{
	[CompilerGenerated]
	private double MpYegw5S53;

	[CompilerGenerated]
	private double q84ex2a80M;

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MpYegw5S53;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			MpYegw5S53 = value;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return q84ex2a80M;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			q84ex2a80M = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(Point point1, Point point2)
	{
		if (point1.X == point2.X)
		{
			return point1.Y == point2.Y;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(Point point1, Point point2)
	{
		return !(point1 == point2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Equals(Point point1, Point point2)
	{
		if (point1.X.Equals(point2.X))
		{
			return point1.Y.Equals(point2.Y);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object o)
	{
		if (o == null || !(o is Point point))
		{
			return false;
		}
		return Equals(this, point);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Point value)
	{
		return Equals(this, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return X.GetHashCode() ^ Y.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return ToString(null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ToString(string format)
	{
		return string.Format("{0:" + format + "},{1:" + format + "}", new object[2] { X, Y });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point(double x, double y)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this = default(Point);
		X = x;
		Y = y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point operator +(Point point, Vector vector)
	{
		return new Point(point.X + vector.X, point.Y + vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point Add(Point point, Vector vector)
	{
		return new Point(point.X + vector.X, point.Y + vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point operator -(Point point, Vector vector)
	{
		return new Point(point.X - vector.X, point.Y - vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point Subtract(Point point, Vector vector)
	{
		return new Point(point.X - vector.X, point.Y - vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator -(Point point1, Point point2)
	{
		return new Vector(point1.X - point2.X, point1.Y - point2.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector Subtract(Point point1, Point point2)
	{
		return new Vector(point1.X - point2.X, point1.Y - point2.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator Vector(Point point)
	{
		return new Vector(point.X, point.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double DistanceFrom(Point point)
	{
		return (this - point).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point FromPole(double length, Radian radian)
	{
		if (length < 0.0)
		{
			throw new ArgumentException("length must bigger than 0");
		}
		return new Point(length * Math.Cos(radian.Value), length * Math.Sin(radian.Value));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		if (array == null || array.Length != 2)
		{
			throw new ArgumentException("value");
		}
		return new Point(double.Parse(array[0]), double.Parse(array[1]));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point Rotate(Point center, Radian radian)
	{
		double num = DistanceFrom(center);
		Radian radian2 = (this - center).Radian + radian;
		return new Point(center.X + num * Math.Cos(radian2.Value), center.Y + num * Math.Sin(radian2.Value));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryParse(string value, out Point point)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string[] array = value.Split(new char[1] { ',' });
			if (array != null && array.Length == 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				point = new Point(result, result2);
				return true;
			}
		}
		point = default(Point);
		return false;
	}
}
