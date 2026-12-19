namespace AGV.Actuator;

public interface IMoveDevice
{
	int MinControl { get; set; }

	int MaxControl { get; set; }

	int Still { get; }

	MoveFunction Function { get; set; }
}
