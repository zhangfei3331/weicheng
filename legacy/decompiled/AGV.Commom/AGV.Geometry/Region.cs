using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

[DebuggerStepThrough]
public struct Region : IEquatable<Region>
{
	public static readonly Region Empty;

	private IList<Point> SDQrdQf2xQ;

	private double lQVrD2KBJy;

	private double tZOrlfiER4;

	private double IV3r1okEqc;

	private double Pm4rTmghd7;

	public IEnumerable<Point> Points
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return SDQrdQf2xQ;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Region(IEnumerable<Point> points)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		if (points.Count() < 3)
		{
			throw new ArgumentException();
		}
		SDQrdQf2xQ = new List<Point>(points).AsReadOnly();
		lQVrD2KBJy = SDQrdQf2xQ.Max([MethodImpl(MethodImplOptions.NoInlining)] (Point item) =>
		{
			return item.X;
		});
		tZOrlfiER4 = SDQrdQf2xQ.Min([MethodImpl(MethodImplOptions.NoInlining)] (Point item) =>
		{
			return item.X;
		});
		IV3r1okEqc = SDQrdQf2xQ.Max([MethodImpl(MethodImplOptions.NoInlining)] (Point item) =>
		{
			return item.Y;
		});
		Pm4rTmghd7 = SDQrdQf2xQ.Min([MethodImpl(MethodImplOptions.NoInlining)] (Point item) =>
		{
			return item.Y;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Contains(Point point)
	{
		if (point.X < tZOrlfiER4 || point.X > lQVrD2KBJy || point.Y < Pm4rTmghd7 || point.Y > IV3r1okEqc)
		{
			return false;
		}
		return GeometryMethod.IsInside(SDQrdQf2xQ, point);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Contains(Region other)
	{
		foreach (Point item in other.SDQrdQf2xQ)
		{
			if (!Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool IntersectWith(Region other)
	{
		if (CcxrvtCibS(lQVrD2KBJy, tZOrlfiER4, other.lQVrD2KBJy, other.tZOrlfiER4) || CcxrvtCibS(IV3r1okEqc, Pm4rTmghd7, other.IV3r1okEqc, other.Pm4rTmghd7))
		{
			return false;
		}
		if (!Utils.IntersectTest(SDQrdQf2xQ, other.SDQrdQf2xQ) && !other.Contains(Points.First()))
		{
			return Contains(other.Points.First());
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool CcxrvtCibS(double P_0, double P_1, double P_2, double P_3)
	{
		if (!(P_1 > P_2))
		{
			return P_3 > P_0;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(Region other)
	{
		if (SDQrdQf2xQ.Count != other.SDQrdQf2xQ.Count)
		{
			return false;
		}
		for (int i = 0; i < SDQrdQf2xQ.Count; i++)
		{
			bool flag = true;
			int num = 0;
			while (num < other.SDQrdQf2xQ.Count)
			{
				if (!s5srGZQ3mZ(SDQrdQf2xQ[(i + num) % SDQrdQf2xQ.Count], other.SDQrdQf2xQ[num]))
				{
					flag = false;
					break;
				}
				i++;
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool s5srGZQ3mZ(Point P_0, Point P_1)
	{
		if (Math.Abs(P_0.X - P_1.X) < 0.001)
		{
			return Math.Abs(P_0.Y - P_1.Y) < 0.001;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Region Parse(string value)
	{
		string[] array = value.TrimEnd(new char[1] { ';' }).Split(new char[1] { ';' });
		List<Point> list = new List<Point>();
		string[] array2 = array;
		foreach (string value2 in array2)
		{
			list.Add(Point.Parse(value2));
		}
		return new Region(list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryParse(string value, out Region region)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string[] array = value.TrimEnd(new char[1] { ';' }).Split(new char[1] { ';' });
			if (array.Length >= 3)
			{
				List<Point> list = new List<Point>();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (Point.TryParse(array2[i], out var point))
					{
						list.Add(point);
						continue;
					}
					region = default(Region);
					return false;
				}
				region = new Region(list);
				return true;
			}
		}
		region = Empty;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return ToString("F3");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ToString(string format)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Point item in SDQrdQf2xQ)
		{
			stringBuilder.Append(item.ToString(format));
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString().TrimEnd(new char[1] { ';' });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Region()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		Empty = new Region(new Point[3]);
	}
}
