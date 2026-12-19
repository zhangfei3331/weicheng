using System.Collections.Generic;

namespace AGV.Sensor;

public interface ICodeScaner
{
	IEnumerable<string> Codes { get; }

	bool Started { get; }

	bool ScannedCompleted { get; }

	void StartScan();

	void Reset();

	void StopScan();
}
