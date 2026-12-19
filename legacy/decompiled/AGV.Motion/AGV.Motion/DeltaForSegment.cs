using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal abstract class DeltaForSegment
{
	private static ICorrectMethod hp33ixm2WJ;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DeltaForSegment()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		hp33ixm2WJ = new LinearCorrectMethod();
	}

	public abstract double GetDistance(ISegment segment, Posture posture);

	public abstract Radian GetDirectionDiff(ISegment segment, Posture posture);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetDelta(double length, Posture posture, ISegment segment)
	{
		double distance = GetDistance(segment, posture);
		Radian directionDiff = GetDirectionDiff(segment, posture);
		return hp33ixm2WJ.GetAngle(distance, directionDiff);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected DeltaForSegment()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
