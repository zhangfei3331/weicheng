using System;

namespace AGV;

public interface IPostureAnalyserLogger
{
	bool AllFrame { get; set; }

	void Log(DateTime time, int loop, Posture posture, Posture odometer, bool logImageData, double length, ImageDataAndTimeStamp down, ImageDataAndTimeStamp up);
}
