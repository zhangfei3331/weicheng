namespace AGV.Sensor;

public interface ISteeringCoder
{
	int Change { get; }

	double LastRadian { get; }

	double Magnification { get; }

	double Radian { get; }

	int SteeringZero { get; }

	int Value { get; }
}
