using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class PathCalculate
{
	public PathFinder JPYw3GxhwJ;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathCalculate(double P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		JPYw3GxhwJ = new PathFinder(P_0, (Radian)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture fyKwjGT4d5(Path P_0, Posture P_1, double P_2)
	{
		Posture result = P_1;
		if (!P_0.Forward)
		{
			P_1 = P_1.Negative();
		}
		ISegment segment = JPYw3GxhwJ.FindPosition(P_1, 0.0, P_0).LastOrDefault();
		if (segment == null)
		{
			ISegment segment2 = P_0.Segments[0];
			if (!(P_1.GetPosition().DistanceFrom(segment2.Start) < 0.1) || !segment2.StartDirection.CloseWith((Radian)P_1.Theata, 0.1))
			{
				return result;
			}
			segment = segment2;
		}
		Posture result2 = STlwBa9ty2(P_0, segment, P_1, P_2);
		if (!P_0.Forward)
		{
			result2 = result2.Negative();
		}
		return result2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture STlwBa9ty2(Path P_0, ISegment P_1, Posture P_2, double P_3)
	{
		double num = Yv9wwkinNP(P_1, P_2);
		if (num < P_3)
		{
			if (P_0.Segments.Last() == P_1)
			{
				return new Posture(P_1.End.X, P_1.End.Y, P_1.EndDirection.Value);
			}
			int index = P_0.Segments.IndexOf(P_1) + 1;
			ISegment segment = P_0.Segments[index];
			return STlwBa9ty2(P_0, segment, P_2, P_3 - num);
		}
		return auhwySuBbU(P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double Yv9wwkinNP(ISegment P_0, Posture P_1)
	{
		if (P_0 is ArcSegment arcSegment)
		{
			Vector vector = P_1.GetPosition() - arcSegment.Center;
			Vector vector2 = new Vector(1.0, P_0.EndDirection);
			double num = Vector.RadianBetween(vector, vector2);
			return Math.Abs(arcSegment.Radius * num);
		}
		return P_1.GetPosition().DistanceFrom(P_0.End);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture auhwySuBbU(ISegment P_0, Posture P_1, double P_2)
	{
		if (P_0 is ArcSegment arcSegment)
		{
			Vector vector = P_1.GetPosition() - arcSegment.Center;
			double num = P_2 / arcSegment.SignedRadius;
			Vector vector2 = new Vector(arcSegment.Radius, vector.Radian + num);
			Point point = arcSegment.Center + vector2;
			return new Posture(point.X, point.Y, (vector2.Radian + Math.PI / 2.0 * (double)Math.Sign(arcSegment.SignedRadius)).Value);
		}
		Point point2 = P_1.GetPosition();
		if (!GeometryMethod.OnSegment(P_0.Start, point2, P_0.End))
		{
			point2 = GeometryMethod.GetFootPoint(P_0 as LineSegment, point2);
		}
		Vector vector3 = new Vector(P_2, P_0.StartDirection);
		Point point3 = point2 + vector3;
		return new Posture(point3.X, point3.Y, (double)P_0.StartDirection);
	}
}
