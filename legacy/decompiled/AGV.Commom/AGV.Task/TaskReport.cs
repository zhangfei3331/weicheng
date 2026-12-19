using System.Collections.Generic;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Task;

public struct TaskReport
{
	private long L6oCHIpsH;

	private TaskStatus lAfnx0UWj;

	[CompilerGenerated]
	private Dictionary<string, string> lmQI0FEkF;

	public long TaskId
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return L6oCHIpsH;
		}
	}

	public TaskStatus TaskStatus
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return lAfnx0UWj;
		}
	}

	public long TaskGroup
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TaskInfoExtensions.GetTaskGroupIdByTaskId(TaskId);
		}
	}

	public Dictionary<string, string> Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lmQI0FEkF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			lmQI0FEkF = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskReport(long taskId, TaskStatus taskOperateType)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		L6oCHIpsH = taskId;
		lAfnx0UWj = taskOperateType;
		Information = new Dictionary<string, string>();
	}
}
