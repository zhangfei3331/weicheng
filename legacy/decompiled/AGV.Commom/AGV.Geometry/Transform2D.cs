using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

public class Transform2D
{
	public double x;

	public double y;

	public double theta;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Transform2D(double x, double y, double theta)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		this.x = x;
		this.y = y;
		this.theta = theta;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Transform2D(Posture pos)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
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
	public ISegment Transform(ISegment seg)
	{
		if (seg is LineSegment)
		{
			Point start = Transform(seg.Start);
			Point end = Transform(seg.End);
			return new LineSegment(start, end);
		}
		if (seg is ArcSegment)
		{
			Posture startPosture = Transform(new Posture(seg.Start.X, seg.Start.Y, seg.StartDirection.Value));
			Posture endPosture = Transform(new Posture(seg.End.X, seg.End.Y, seg.EndDirection.Value));
			return new ArcSegment(startPosture, endPosture);
		}
		throw new NotImplementedException("unknown segment for transform");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path Transform(Path path)
	{
		List<ISegment> list = new List<ISegment>();
		foreach (ISegment segment in path.Segments)
		{
			list.Add(Transform(segment));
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
