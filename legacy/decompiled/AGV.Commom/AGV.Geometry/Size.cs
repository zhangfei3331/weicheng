using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

[DebuggerStepThrough]
public struct Size
{
	private double TdcejKyLJD;

	private double DByeMs0Jtp;

	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TdcejKyLJD;
		}
	}

	public double Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DByeMs0Jtp;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(Size size1, Size size2)
	{
		if (size1.Width == size2.Width)
		{
			return size1.Height == size2.Height;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(Size size1, Size size2)
	{
		return !(size1 == size2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Equals(Size size1, Size size2)
	{
		if (size1.Width.Equals(size2.Width))
		{
			return size1.Height.Equals(size2.Height);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object o)
	{
		if (o == null || !(o is Size size))
		{
			return false;
		}
		return Equals(this, size);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Size value)
	{
		return Equals(this, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return Width.GetHashCode() ^ Height.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Size Parse(string source)
	{
		string[] array = source.Split(new char[1] { ',' });
		return new Size(double.Parse(array[0]), double.Parse(array[1]));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return eKse0Se2YA(null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ToString(string format)
	{
		return eKse0Se2YA(format);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal string eKse0Se2YA(string P_0)
	{
		return string.Format("{0:" + P_0 + "},{1:" + P_0 + "}", new object[2] { Width, Height });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Size(double width, double height)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		if (width < 0.0 || height < 0.0)
		{
			throw new ArgumentException("Width And Height Cannot Be Negative");
		}
		TdcejKyLJD = width;
		DByeMs0Jtp = height;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator Vector(Size size)
	{
		return new Vector(size.Width, size.Height);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static explicit operator Point(Size size)
	{
		return new Point(size.Width, size.Height);
	}
}
