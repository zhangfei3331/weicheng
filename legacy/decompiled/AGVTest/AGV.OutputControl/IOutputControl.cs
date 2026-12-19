using System.Collections.Generic;
using AGV.Actuator;

namespace AGV.OutputControl;

public interface IOutputControl
{
	int VelocityControl { get; set; }

	int SteeringControl { get; set; }

	int LiftControl { get; }

	int Left { get; }

	int Right { get; }

	int Middle { get; }

	int MoveStill { get; }

	int LiftStill { get; }

	List<OutputCode> GetOutputCode();

	void Reset();
}
