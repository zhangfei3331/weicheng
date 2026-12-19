using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Geometry;

public class ArcSegment : SegmentBase
{
	[CompilerGenerated]
	private double pQveymTdpB;

	[CompilerGenerated]
	private Point Y5NerXrT4N;

	[CompilerGenerated]
	private bool tgLeeKilnT;

	public double SignedRadius
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pQveymTdpB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			pQveymTdpB = value;
		}
	}

	public Point Center
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Y5NerXrT4N;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Y5NerXrT4N = value;
		}
	}

	public bool Counterclockwise
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tgLeeKilnT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tgLeeKilnT = value;
		}
	}

	public double Radius
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Math.Abs(SignedRadius);
		}
	}

	public override double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			Vector vector = base.Start - Center;
			Vector vector2 = base.End - Center;
			return Vector.RadianBetween(vector, vector2) * Radius;
		}
	}

	public override Radian EndDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (base.End - Center).Radian + Math.PI / 2.0 * (double)(Counterclockwise ? 1 : (-1));
		}
	}

	public override Radian StartDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (base.Start - Center).Radian + Math.PI / 2.0 * (double)(Counterclockwise ? 1 : (-1));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArcSegment(Point start, Point end, double signedRadius)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector(start, end);
		if (signedRadius == 0.0)
		{
			throw new ArgumentException("radius must bigger than 0");
		}
		SignedRadius = signedRadius;
		Counterclockwise = signedRadius > 0.0;
		Center = FindCenter(start, end, signedRadius);
		base.SegmentKind = (Counterclockwise ? SegmentKind.CountClockWise : SegmentKind.Clockwise);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArcSegment(Posture startPosture, Posture endPosture)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(startPosture.GetPosition(), endPosture.GetPosition(), ap8rHfbItj(startPosture, endPosture));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double ap8rHfbItj(Posture P_0, Posture P_1)
	{
		double num = P_1.Theata - P_0.Theata;
		return Math.Abs(P_0.GetPosition().DistanceFrom(P_1.GetPosition()) / 2.0 / Math.Sin(num / 2.0)) * (double)Math.Sign(((Radian)(P_1.Theata - P_0.Theata)).Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point FindCenter(Point first, Point second, double signedRadius)
	{
		Point point = new Point((first.X + second.X) / 2.0, (first.Y + second.Y) / 2.0);
		double num = first.DistanceFrom(point);
		double num2 = Math.Sqrt(signedRadius * signedRadius - num * num);
		double num3 = Math.Atan2(second.Y - first.Y, second.X - first.X);
		num3 = ((!(signedRadius > 0.0)) ? (num3 - Math.PI / 2.0) : (num3 + Math.PI / 2.0));
		double x = point.X + num2 * Math.Cos(num3);
		double y = point.Y + num2 * Math.Sin(num3);
		return new Point(x, y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double DistanceFrom(Point point)
	{
		return Math.Abs(Center.DistanceFrom(point) - Radius);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(ISegment other)
	{
		if (other is ArcSegment arcSegment)
		{
			if (Counterclockwise == arcSegment.Counterclockwise && Radius == arcSegment.Radius)
			{
				return base.Equals(other);
			}
			return false;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Point SeekPoint(Point pointOnSegment, double length)
	{
		Vector vector = pointOnSegment - Center;
		Radian radian = (Radian)(length / Radius * (double)Math.Sign(SignedRadius));
		Vector vector2 = new Vector(Radius, vector.Radian + radian);
		return Center + vector2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryGetProjectivePoint(Point point, out Point projectivePoint)
	{
		if (tRGrBaSwng(point))
		{
			Vector vector = (point - Center).Normalize() * Radius;
			projectivePoint = Center + vector;
			return true;
		}
		projectivePoint = default(Point);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Radian GetDirctionOfPoint(Point pointOnSegment)
	{
		return (pointOnSegment - Center).Radian + Math.PI / 2.0 * (double)Math.Sign(SignedRadius);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double GetLengthBetween(Point pointOnSegment1, Point pointOnSegment2)
	{
		Vector vector = pointOnSegment1 - Center;
		Vector vector2 = pointOnSegment2 - Center;
		double num = Vector.RadianBetween(vector, vector2);
		return Radius * num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool tRGrBaSwng(Point P_0)
	{
		if (Length == 0.0)
		{
			return false;
		}
		Vector vector = base.Start - Center;
		Vector vector2 = base.End - Center;
		Vector vector3 = P_0 - Center;
		double num = Vector.RadianBetween(vector, vector3);
		double num2 = Vector.RadianBetween(vector3, vector2);
		return Math.Abs(Vector.RadianBetween(vector, vector2) - num - num2) < 1E-05;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override ISegment GetEquivalenceSegment(double distanceToDirectionalWheel)
	{
		Point seekPoint = SegmentBase.GetSeekPoint(StartDirection, distanceToDirectionalWheel, base.Start);
		Point seekPoint2 = SegmentBase.GetSeekPoint(EndDirection, distanceToDirectionalWheel, base.End);
		return new ArcSegment(seekPoint, seekPoint2, Center.DistanceFrom(seekPoint) * (double)(Counterclockwise ? 1 : (-1)));
	}
}
