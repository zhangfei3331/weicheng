using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

public abstract class SegmentBase : ISegment, IEquatable<ISegment>
{
	[CompilerGenerated]
	private Point VdFeA8FXeQ;

	[CompilerGenerated]
	private Point bIjeQGcURo;

	[CompilerGenerated]
	private SegmentKind T1Se44a7Fe;

	public Point Start
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VdFeA8FXeQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			VdFeA8FXeQ = value;
		}
	}

	public Point End
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bIjeQGcURo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			bIjeQGcURo = value;
		}
	}

	public SegmentKind SegmentKind
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return T1Se44a7Fe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			T1Se44a7Fe = value;
		}
	}

	public abstract double Length { get; }

	public abstract Radian EndDirection { get; }

	public abstract Radian StartDirection { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	public SegmentBase(Point pointStart, Point pointEnd)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Start = pointStart;
		End = pointEnd;
	}

	public abstract double DistanceFrom(Point point);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual bool Equals(ISegment other)
	{
		if (Start == other.Start)
		{
			return End == other.End;
		}
		return false;
	}

	public abstract Point SeekPoint(Point pointOnSegment, double length);

	public abstract bool TryGetProjectivePoint(Point point, out Point projectivePoint);

	public abstract Radian GetDirctionOfPoint(Point pointOnSegment);

	public abstract double GetLengthBetween(Point pointOnSegment1, Point pointOnSegment2);

	public abstract ISegment GetEquivalenceSegment(double length);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Point GetSeekPoint(Radian dir, double length, Point position)
	{
		double x = position.X + length * Math.Cos(dir.Value);
		double y = position.Y + length * Math.Sin(dir.Value);
		return new Point(x, y);
	}
}
