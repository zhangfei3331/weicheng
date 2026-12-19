using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class LinearCorrectMethod : CorrectMethod
{
	private double x1yJNdr5LX;

	private double UjNJIXMWOj;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinearCorrectMethod()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double GetAngleCore(double distance, Radian rad)
	{
		return distance * x1yJNdr5LX + rad.Value * UjNJIXMWOj;
	}
}
