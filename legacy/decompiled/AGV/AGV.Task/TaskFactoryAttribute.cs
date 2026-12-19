using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class TaskFactoryAttribute : Attribute
{
	[CompilerGenerated]
	private AGVType Oad9JPu1ml;

	[CompilerGenerated]
	private TaskType SU792o5HtQ;

	[CompilerGenerated]
	private bool gtS9P1Jh6T;

	public AGVType AGVType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Oad9JPu1ml;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Oad9JPu1ml = value;
		}
	}

	public TaskType TaskType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SU792o5HtQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SU792o5HtQ = value;
		}
	}

	public bool PathIsRequired
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gtS9P1Jh6T;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gtS9P1Jh6T = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskFactoryAttribute(AGVType agvType, TaskType taskType)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		AGVType = agvType;
		TaskType = taskType;
		PathIsRequired = true;
	}
}
