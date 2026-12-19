using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AGV.Geometry;

public static class Utils
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	public static double RoundToPI(double rad)
	{
		while (rad > Math.PI)
		{
			rad -= Math.PI * 2.0;
		}
		while (rad <= -Math.PI)
		{
			rad += Math.PI * 2.0;
		}
		return rad;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IntersectTest(IList<Point> pointsA, IList<Point> pointsB)
	{
		for (int i = 0; i < pointsA.Count; i++)
		{
			Point point = pointsA[i];
			Point point2 = pointsA[(i + 1) % pointsA.Count];
			for (int j = 0; j < pointsB.Count; j++)
			{
				if (XWWe6qyZhO(point, point2, pointsB[j], pointsB[(j + 1) % pointsB.Count]))
				{
					return true;
				}
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool JLTe3BgbCv(Point P_0, Point P_1, Point P_2)
	{
		if (P_1.X <= Math.Max(P_0.X, P_2.X) && P_1.X >= Math.Min(P_0.X, P_2.X) && P_1.Y <= Math.Max(P_0.Y, P_2.Y) && P_1.Y >= Math.Min(P_0.Y, P_2.Y))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int pSNeUGdKWk(Point P_0, Point P_1, Point P_2)
	{
		double num = (P_1.Y - P_0.Y) * (P_2.X - P_1.X) - (P_1.X - P_0.X) * (P_2.Y - P_1.Y);
		if (num == 0.0)
		{
			return 0;
		}
		if (!(num > 0.0))
		{
			return 2;
		}
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool XWWe6qyZhO(Point P_0, Point P_1, Point P_2, Point P_3)
	{
		int num = pSNeUGdKWk(P_0, P_1, P_2);
		int num2 = pSNeUGdKWk(P_0, P_1, P_3);
		int num3 = pSNeUGdKWk(P_2, P_3, P_0);
		int num4 = pSNeUGdKWk(P_2, P_3, P_1);
		if (num != num2 && num3 != num4)
		{
			return true;
		}
		if (num == 0 && JLTe3BgbCv(P_0, P_2, P_1))
		{
			return true;
		}
		if (num2 == 0 && JLTe3BgbCv(P_0, P_3, P_1))
		{
			return true;
		}
		if (num3 == 0 && JLTe3BgbCv(P_2, P_0, P_3))
		{
			return true;
		}
		if (num4 == 0 && JLTe3BgbCv(P_2, P_1, P_3))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ContainTest(IList<Point> polygon, Point p)
	{
		if (polygon.Count < 3)
		{
			return false;
		}
		Point point = new Point(double.MaxValue, p.Y);
		int num = 0;
		int num2 = 0;
		do
		{
			int num3 = (num2 + 1) % polygon.Count;
			if (XWWe6qyZhO(polygon[num2], polygon[num3], p, point))
			{
				if (pSNeUGdKWk(polygon[num2], p, polygon[num3]) == 0)
				{
					return JLTe3BgbCv(polygon[num2], p, polygon[num3]);
				}
				num++;
			}
			num2 = num3;
		}
		while (num2 != 0);
		return (num & 1) == 1;
	}
}
