using System;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal abstract class CorrectMethod : ICorrectMethod
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngle(double distance, Radian rad)
	{
		double angleCore = GetAngleCore(distance, rad);
		if (angleCore > Math.PI / 2.0)
		{
			return Math.PI / 2.0;
		}
		if (angleCore < -Math.PI / 2.0)
		{
			return -Math.PI / 2.0;
		}
		return angleCore;
	}

	protected abstract double GetAngleCore(double distance, Radian rad);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected CorrectMethod()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
