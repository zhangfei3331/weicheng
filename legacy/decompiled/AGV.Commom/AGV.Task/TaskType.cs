using System;

namespace AGV.Task;

public enum TaskType
{
	Unknown = 0,
	[Obsolete]
	Brake = 1,
	Stop = 2,
	MoveTo = 3,
	Loading = 4,
	Unloading = 5,
	[Obsolete]
	RaiseLift = 6,
	[Obsolete]
	Leave = 7,
	[Obsolete]
	PutIn = 8,
	[Obsolete]
	PutOut = 9,
	[Obsolete]
	PutDownWithPush = 10,
	[Obsolete]
	PutDownWithMoveOut = 11,
	[Obsolete]
	PutUpWithMoveOut = 12,
	MoveLift = 13,
	[Obsolete]
	ReachGet = 14,
	[Obsolete]
	ReachPut = 15,
	[Obsolete]
	ReachLeave = 16,
	DetectPallet = 17,
	[Obsolete]
	RaisePut = 18,
	[Obsolete]
	RaiseGet = 19,
	[Obsolete]
	RaiseLeave = 20,
	ScanCode = 21,
	TaskClassNameSpecific = 255
}
