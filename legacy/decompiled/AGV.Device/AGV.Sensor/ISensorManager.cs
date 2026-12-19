using System;
using System.Collections.Generic;
using AGV.Messages;

namespace AGV.Sensor;

public interface ISensorManager
{
	TimeSpan DataSpan { get; }

	DateTime LastDataTime { get; }

	byte[] LastData { get; }

	int FrameLength { get; }

	IList<SensorBase> Devices { get; }

	int Timeout { get; }

	string DataAdapter { get; }

	int Frequency { get; }

	event EventHandler DataRefreshed;

	void Initialize();

	void Refresh(Message message);

	void Close();
}
