using System.Collections.Generic;
using AGV.RunStatus;
using AGV.Task;

namespace AGV.CCMessage;

public interface ICCUploadMessage : ICCMessage
{
	int MessageIndex { get; set; }

	string AGVId { get; set; }

	Posture Posture { get; set; }

	float Reliability { get; set; }

	string District { get; set; }

	float Velocity { get; set; }

	float Battery { get; set; }

	bool IsLowBattery { get; set; }

	bool IsCharging { get; set; }

	RunStatusType RunStatusType { get; set; }

	IList<int> ControlRegionIds { get; }

	IList<int> ErrorCodes { get; }

	IList<int> CtrlPathNo { get; }

	EventReport EventReport { get; set; }

	StateOfStop StateOfStop { get; set; }

	long CurrentTaskId { get; set; }

	float LiftX { get; set; }

	float LiftY { get; set; }

	float LiftZ { get; set; }

	float LiftT { get; set; }

	TaskReport TaskReport { get; set; }

	int MarkerMessageIndex { get; set; }

	IList<int> DetectedMarkerIds { get; }

	IList<int> LostMarkerIds { get; }
}
