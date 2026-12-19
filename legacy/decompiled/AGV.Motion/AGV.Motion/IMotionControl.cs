using AGV.Paths;

namespace AGV.Motion;

public interface IMotionControl
{
	int SetPath(StructMovingParameters movingParameters, Path path, bool is_high_accuracy);

	bool SetCarryForkPosition(bool? ArmButtom);

	bool SetReachForkPosition(ForkChannel channel, double position, double velocityMax);

	int Moving(StructMovingParameters movingParameters, out StructMovingReturn movingReturn);

	double GetDistanceToEnd();

	bool GetHasComplatedPath();

	bool GetHasComplatedFork();
}
