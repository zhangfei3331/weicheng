using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace AGV.Geometry;

public static class GeometryMethod
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool DoIntersect(Point start1, Point end1, Point start2, Point end2)
	{
		Orientation orientation = Orientation(start1, end1, start2);
		Orientation orientation2 = Orientation(start1, end1, end2);
		Orientation orientation3 = Orientation(start2, end2, start1);
		Orientation orientation4 = Orientation(start2, end2, end1);
		if (orientation != orientation2 && orientation3 != orientation4)
		{
			return true;
		}
		if (orientation == AGV.Geometry.Orientation.Colinear && OnSegment(start1, start2, end1))
		{
			return true;
		}
		if (orientation2 == AGV.Geometry.Orientation.Colinear && OnSegment(start1, end2, end1))
		{
			return true;
		}
		if (orientation3 == AGV.Geometry.Orientation.Colinear && OnSegment(start2, start1, end2))
		{
			return true;
		}
		if (orientation4 == AGV.Geometry.Orientation.Colinear && OnSegment(start2, end1, end2))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool OnSegment(Point p, Point q, Point r)
	{
		if (q.X <= Math.Max(p.X, r.X) && q.X >= Math.Min(p.X, r.X) && q.Y <= Math.Max(p.Y, r.Y) && q.Y >= Math.Min(p.Y, r.Y))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Orientation Orientation(Point p, Point q, Point r)
	{
		double num = (q.Y - p.Y) * (r.X - q.X) - (q.X - p.X) * (r.Y - q.Y);
		if (num == 0.0)
		{
			return AGV.Geometry.Orientation.Colinear;
		}
		if (!(num > 0.0))
		{
			return AGV.Geometry.Orientation.Counterclockwise;
		}
		return AGV.Geometry.Orientation.Clockwise;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsInside(IList<Point> polygon, Point p)
	{
		if (polygon == null || polygon.Count < 3)
		{
			return false;
		}
		Point end = new Point(100000000.0, p.Y);
		int num = 0;
		int num2 = 0;
		do
		{
			int num3 = (num2 + 1) % polygon.Count;
			if (DoIntersect(polygon[num2], polygon[num3], p, end))
			{
				if (Orientation(polygon[num2], p, polygon[num3]) == AGV.Geometry.Orientation.Colinear)
				{
					return OnSegment(polygon[num2], p, polygon[num3]);
				}
				num++;
			}
			num2 = num3;
		}
		while (num2 != 0);
		return (num & 1) == 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point GetFootPoint(LineSegment line, Point point)
	{
		Point start = line.Start;
		Point end = line.End;
		if (start.X == end.X)
		{
			return new Point(start.X, point.Y);
		}
		if (start.Y == end.Y)
		{
			return new Point(point.X, end.Y);
		}
		double num = start.X - end.X;
		double num2 = start.Y - end.Y;
		double num3 = num2 / num;
		double num4 = (start.X * end.Y - end.X * start.Y) / num;
		double num5 = (point.X * num + (point.Y - num4) * num2) / (num + num3 * num2);
		double y = num3 * num5 + num4;
		return new Point(num5, y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point GetCross(LineSegment line1, LineSegment line2)
	{
		Point start = line1.Start;
		Point end = line1.End;
		Point start2 = line2.Start;
		Point end2 = line2.End;
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		if (start.X != end.X)
		{
			num = (end.Y - start.Y) / (end.X - start.X);
			num3 |= 1;
		}
		if (start2.X != end2.X)
		{
			num2 = (end2.Y - start2.Y) / (end2.X - start2.X);
			num3 |= 2;
		}
		switch (num3)
		{
		case 0:
			_ = start.X;
			_ = start2.X;
			return new Point(0.0, 0.0);
		case 1:
		{
			double x = start2.X;
			double y2 = (start.X - x) * (0.0 - num) + start.Y;
			return new Point(x, y2);
		}
		case 2:
		{
			double x2 = start.X;
			double y3 = (start2.X - x2) * (0.0 - num2) + start2.Y;
			return new Point(x2, y3);
		}
		case 3:
		{
			if (num == num2)
			{
				return new Point(0.0, 0.0);
			}
			double num4 = (num * start.X - num2 * start2.X - start.Y + start2.Y) / (num - num2);
			double y = num * num4 - num * start.X + start.Y;
			return new Point(num4, y);
		}
		default:
			return new Point(0.0, 0.0);
		}
	}
}
