using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace AGV.Task;

public static class TaskInfoExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static long GetTaskGroupId(this ITaskInfo taskInfo)
	{
		return taskInfo.TaskId >> 8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetPathString(this ITaskInfo taskInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int[] path = taskInfo.Path;
		foreach (int num in path)
		{
			stringBuilder.Append(num.ToString());
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static long GetTaskGroupIdByTaskId(long taskId)
	{
		return taskId >> 8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int[] GetPath(string pathString)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(pathString))
		{
			foreach (string item in pathString.Split(new char[1] { ',' }).Where([MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
			{
				return !string.IsNullOrEmpty(item);
			}))
			{
				list.Add(int.Parse(item));
			}
		}
		return list.ToArray();
	}
}
