using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

[Serializable]
[DebuggerStepThrough]
public struct Posture : IEquatable<Posture>
{
	private double LvjUnQJkA;

	private double S9Z6FTCW4;

	private double n4RLA6ZUn;

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LvjUnQJkA;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return S9Z6FTCW4;
		}
	}

	public double Theata
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return n4RLA6ZUn;
		}
	}

	public bool IsEmpty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (X == 0.0 && Y == 0.0)
			{
				return Theata == 0.0;
			}
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture(double x, double y, double theata)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		LvjUnQJkA = x;
		S9Z6FTCW4 = y;
		n4RLA6ZUn = Utils.RoundToPI(theata);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return $"{X:f3},{Y:f3},{Theata:f4}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		if (array.Length != 3)
		{
			throw new FormatException("Invalid Posture string");
		}
		return new Posture(double.Parse(array[0]), double.Parse(array[1]), double.Parse(array[2]));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryParse(string value, out Posture posture)
	{
		string[] array = value.Split(new char[1] { ',' });
		if (array.Length == 3 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2) && double.TryParse(array[2], out var result3))
		{
			posture = new Posture(result, result2, result3);
			return true;
		}
		posture = default(Posture);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Posture other)
	{
		if (W0I3piVMf(LvjUnQJkA, other.LvjUnQJkA) && W0I3piVMf(S9Z6FTCW4, other.S9Z6FTCW4))
		{
			return W0I3piVMf(n4RLA6ZUn, other.n4RLA6ZUn);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool W0I3piVMf(double P_0, double P_1)
	{
		return Math.Abs(P_0 - P_1) < 0.001;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point GetPosition()
	{
		return new Point(X, Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture Negative()
	{
		return new Posture(X, Y, Theata + Math.PI);
	}
}
