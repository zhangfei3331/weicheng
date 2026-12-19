namespace AGV.Sensor;

public interface IDistanceSensor
{
	string Function { get; }

	Priority Priority { get; }

	double Distance { get; }

	int Value { get; }
}
