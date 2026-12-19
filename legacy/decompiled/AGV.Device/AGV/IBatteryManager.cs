namespace AGV;

public interface IBatteryManager
{
	float BatteryPercentage { get; }

	bool IsFull { get; }

	bool IsAlmostFull { get; }

	bool IsLow { get; }

	bool IsRatherLow { get; }

	bool Charging { get; set; }
}
