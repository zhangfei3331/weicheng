using System;
using System.Collections.Generic;
using AGV.Task;

namespace AGV.CCMessage;

public interface ICCDownloadMessage : ICCMessage
{
	int ReplyMessageIndex { get; set; }

	DateTime ServerTime { get; set; }

	float MaxVelocity { get; set; }

	IList<int> ControlRegionIds { get; }

	IList<int> CtrlPathNo { get; }

	TaskReport ConfirmedTaskReport { get; set; }

	EventReport ConfirmedEventReport { get; set; }

	string ReplyEventId { get; set; }

	IList<TaskOperate> Tasks { get; }
}
