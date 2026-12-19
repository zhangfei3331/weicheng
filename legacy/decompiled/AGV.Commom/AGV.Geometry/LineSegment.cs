using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

public class LineSegment : SegmentBase
{
	public override Radian EndDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (base.End - base.Start).Radian;
		}
	}

	public override Radian StartDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (base.End - base.Start).Radian;
		}
	}

	public override double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.Start.DistanceFrom(base.End);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineSegment(Point start, Point end)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector(start, end);
		base.SegmentKind = SegmentKind.Line;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double DistanceFrom(Point point)
	{
		if (point == base.Start || point == base.End)
		{
			return 0.0;
		}
		Vector vector = base.End - base.Start;
		Vector vector2 = point - base.Start;
		return Math.Abs(vector2.Length * Math.Sin(Vector.RadianBetween(vector, vector2)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(ISegment other)
	{
		if (other is LineSegment)
		{
			return base.Equals(other);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Point SeekPoint(Point pointOnSegment, double length)
	{
		Vector vector = new Vector(length, StartDirection);
		return pointOnSegment + vector;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryGetProjectivePoint(Point point, out Point projectivePoint)
	{
		if (zDeeN5veP0(point))
		{
			if (point.DistanceFrom(base.Start) < 0.01)
			{
				projectivePoint = base.Start;
				return true;
			}
			Vector vector = point - base.Start;
			Vector vector2 = base.End - base.Start;
			double d = Vector.RadianBetween(vector, vector2);
			double num = point.DistanceFrom(base.Start);
			Vector vector3 = new Vector(num * Math.Cos(d), StartDirection);
			projectivePoint = base.Start + vector3;
			return true;
		}
		projectivePoint = default(Point);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Radian GetDirctionOfPoint(Point pointOnSegment)
	{
		return StartDirection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double GetLengthBetween(Point pointOnSegment1, Point pointOnSegment2)
	{
		return pointOnSegment1.DistanceFrom(pointOnSegment2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool zDeeN5veP0(Point P_0)
	{
		if (Length == 0.0)
		{
			return false;
		}
		if ((P_0 - base.Start) * (base.End - base.Start) >= 0.0)
		{
			return (P_0 - base.End) * (base.Start - base.End) >= 0.0;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override ISegment GetEquivalenceSegment(double distanceToDirectionalWheel)
	{
		return new LineSegment(SegmentBase.GetSeekPoint(StartDirection, distanceToDirectionalWheel, base.Start), SegmentBase.GetSeekPoint(EndDirection, distanceToDirectionalWheel, base.End));
	}
}
