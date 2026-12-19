using System;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class DeltaForArcSegment : DeltaForSegment
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Radian GetDirectionDiff(ISegment segment, Posture posture)
	{
		Point point = new Point(posture.X, posture.Y);
		ArcSegment arcSegment = segment as ArcSegment;
		return (point - arcSegment.Center).Radian + Math.PI / 2.0 * (double)(arcSegment.Counterclockwise ? 1 : (-1)) - posture.Theata;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double GetDistance(ISegment segment, Posture posture)
	{
		Point point = new Point(posture.X, posture.Y);
		ArcSegment arcSegment = segment as ArcSegment;
		return (arcSegment.Center.DistanceFrom(point) - arcSegment.Radius) * (double)(arcSegment.Counterclockwise ? 1 : (-1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeltaForArcSegment()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
