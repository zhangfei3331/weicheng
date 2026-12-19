using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

[DebuggerStepThrough]
public struct Vector
{
	private double YN7eLfNb2e;

	private double WDVeXeAe5S;

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return YN7eLfNb2e;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return WDVeXeAe5S;
		}
	}

	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Math.Sqrt(X * X + Y * Y);
		}
	}

	public Radian Radian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (Radian)Math.Atan2(Y, X);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(Vector vector1, Vector vector2)
	{
		if (vector1.X == vector2.X)
		{
			return vector1.Y == vector2.Y;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(Vector vector1, Vector vector2)
	{
		return !(vector1 == vector2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Equals(Vector vector1, Vector vector2)
	{
		if (vector1.X.Equals(vector2.X))
		{
			return vector1.Y.Equals(vector2.Y);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object o)
	{
		if (o == null || !(o is Vector vector))
		{
			return false;
		}
		return Equals(this, vector);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Vector value)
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
	public Vector(double x, double y)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this = default(Vector);
		YN7eLfNb2e = x;
		WDVeXeAe5S = y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Vector(double length, Radian radian)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this = new Vector(length * Math.Cos(radian.Value), length * Math.Sin(radian.Value));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double RadianBetween(Vector vector1, Vector vector2)
	{
		double num = vector1 * vector2 / vector1.Length / vector2.Length;
		if (num > 1.0)
		{
			num = 1.0;
		}
		if (num < -1.0)
		{
			num = -1.0;
		}
		return Math.Acos(num);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator -(Vector vector)
	{
		return new Vector(0.0 - vector.X, 0.0 - vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator +(Vector vector1, Vector vector2)
	{
		return new Vector(vector1.X + vector2.X, vector1.Y + vector2.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator -(Vector vector1, Vector vector2)
	{
		return new Vector(vector1.X - vector2.X, vector1.Y - vector2.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point operator +(Vector vector, Point point)
	{
		return new Point(point.X + vector.X, point.Y + vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator *(Vector vector, double scalar)
	{
		return new Vector(vector.X * scalar, vector.Y * scalar);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator *(double scalar, Vector vector)
	{
		return new Vector(vector.X * scalar, vector.Y * scalar);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Vector operator /(Vector vector, double scalar)
	{
		return vector * (1.0 / scalar);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double operator *(Vector vector1, Vector vector2)
	{
		return vector1.X * vector2.X + vector1.Y * vector2.Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator Point(Vector vector)
	{
		return new Point(vector.X, vector.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Vector Normalize()
	{
		return new Vector(X / Length, Y / Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryParse(string value, out Vector vector)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string[] array = value.Split(new char[1] { ',' });
			if (array != null && array.Length == 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				vector = new Vector(result, result2);
				return true;
			}
		}
		vector = default(Vector);
		return false;
	}
}
