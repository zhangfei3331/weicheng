using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class Transform2D
{
	public double x;

	public double y;

	public double theta;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Transform2D(double x, double y, double theta)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
		this.x = x;
		this.y = y;
		this.theta = theta;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Transform2D(Posture pos)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
		x = pos.X;
		y = pos.Y;
		theta = pos.Theata;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double Angle()
	{
		return ((Radian)theta).Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Transform2D operator *(Transform2D left, Transform2D right)
	{
		double num = right.x * Math.Cos(left.theta) - right.y * Math.Sin(left.theta) + left.x;
		double num2 = right.y * Math.Cos(left.theta) + right.x * Math.Sin(left.theta) + left.y;
		double value = left.theta + right.theta;
		return new Transform2D(num, num2, new Radian(value).Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Transform2D Inverse()
	{
		double num = (0.0 - x) * Math.Cos(theta) - y * Math.Sin(theta);
		double num2 = x * Math.Sin(theta) - y * Math.Cos(theta);
		double value = 0.0 - theta;
		return new Transform2D(num, num2, new Radian(value).Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture ToPosture()
	{
		return new Posture(x, y, theta);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point Transform(Point pos)
	{
		double num = pos.X * Math.Cos(theta) - pos.Y * Math.Sin(theta) + x;
		double num2 = pos.Y * Math.Cos(theta) + pos.X * Math.Sin(theta) + y;
		return new Point(num, num2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture Transform(Posture pos)
	{
		Transform2D transform2D = new Transform2D(pos.X, pos.Y, pos.Theata);
		return (this * transform2D).ToPosture();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ISegment Transform(ISegment segment)
	{
		if (segment is ArcSegment)
		{
			ArcSegment arcSegment = segment as ArcSegment;
			Point start = Transform(arcSegment.Start);
			Point end = Transform(arcSegment.End);
			return new ArcSegment(start, end, arcSegment.SignedRadius);
		}
		if (segment is LineSegment)
		{
			LineSegment lineSegment = segment as LineSegment;
			Point start2 = Transform(lineSegment.Start);
			Point end2 = Transform(lineSegment.End);
			return new LineSegment(start2, end2);
		}
		if (segment is SplineSegment)
		{
			SplineSegment splineSegment = segment as SplineSegment;
			Posture start_pos = Transform(new Posture(splineSegment.Start.X, splineSegment.Start.Y, splineSegment.StartDirection.Value));
			Posture end_pos = Transform(new Posture(splineSegment.End.X, splineSegment.End.Y, splineSegment.EndDirection.Value));
			return new SplineSegment(start_pos, end_pos, splineSegment._equivalence_signed_radius);
		}
		Logger.LogAGVInformation("错误，未知路径类型");
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path Transform(Path path)
	{
		IList<ISegment> segments = path.GetSegments();
		IList<ISegment> list = new List<ISegment>();
		for (int i = 0; i < segments.Count; i++)
		{
			ISegment segment = Transform(segments[i]);
			if (segment == null)
			{
				return null;
			}
			list.Insert(i, segment);
		}
		return new Path(path.Forward, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ShiftLength()
	{
		return Math.Sqrt(x * x + y * y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return "(" + x + "," + y + "," + theta + ")";
	}
}
