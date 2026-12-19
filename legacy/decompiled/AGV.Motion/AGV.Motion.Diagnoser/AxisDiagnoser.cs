using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Diagnoser;

public abstract class AxisDiagnoser
{
	protected MotionAxis axis_;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AxisDiagnoser(MotionAxis axis)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
		axis_ = axis;
	}

	public abstract int Diagnose(StructMovingParameters movingParameters, StructMovingReturn movingReturn);
}
