using System;

namespace AGV.Task;

public interface ITaskInfo : IComparable<ITaskInfo>
{
	int[] Path { get; }

	long TaskId { get; }

	TaskType TaskType { get; }
}
