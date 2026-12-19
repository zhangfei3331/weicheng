using System;
using System.Collections.Generic;

namespace AGV;

public interface IPostureAnalyser
{
	double Reliability { get; }

	Posture Posture { get; }

	Posture ArmPosture { get; }

	Posture Odometer { get; }

	string District { get; }

	IPostureAnalyserLogger Logger { get; set; }

	void Refresh(DateTime dateTime, IAGVParameter agv);

	void Reset();

	void Stop();

	void Config(IDictionary<string, string> parameters);
}
