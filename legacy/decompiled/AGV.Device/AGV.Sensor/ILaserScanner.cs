using System;

namespace AGV.Sensor;

public interface ILaserScanner : ISensor
{
	LaserPositionType Position { get; }

	event EventHandler<LaserScannerEventArgs> DataRefreshed;

	event EventHandler<LaserScannerEventArgs> CirclePointsReceived;
}
