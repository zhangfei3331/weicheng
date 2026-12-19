using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class DeltaForLineSegment : DeltaForSegment
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double GetDistance(ISegment segment, Posture posture)
	{
		Point point = new Point(posture.X, posture.Y);
		LineSegment lineSegment = segment as LineSegment;
		double num = lineSegment.DistanceFrom(point);
		switch (GeometryMethod.Orientation(lineSegment.Start, point, lineSegment.End))
		{
		case Orientation.Clockwise:
			num = -1.0 * num;
			break;
		case Orientation.Colinear:
			num = 0.0;
			break;
		case Orientation.Counterclockwise:
			num = 1.0 * num;
			break;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Radian GetDirectionDiff(ISegment segment, Posture posture)
	{
		return (segment as LineSegment).EndDirection - posture.Theata;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeltaForLineSegment()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
