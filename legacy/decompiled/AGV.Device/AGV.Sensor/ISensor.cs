using System;
using Newtonsoft.Json;

namespace AGV.Sensor;

public interface ISensor
{
	[JsonIgnore]
	byte[] Data { get; }

	[JsonIgnore]
	int DataLength { get; }

	event EventHandler<DeviceFaultEventArgs> FaultHappened;

	void Config();

	void Close();
}
