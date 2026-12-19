using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class TaskClassNameAttribute : Attribute
{
	[CompilerGenerated]
	private string hIWJz4K19l;

	[CompilerGenerated]
	private bool Jor2TabZLl;

	public string TaskClassName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hIWJz4K19l;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hIWJz4K19l = value;
		}
	}

	public bool PathIsRequired
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Jor2TabZLl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Jor2TabZLl = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskClassNameAttribute(string taskClassName)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		TaskClassName = taskClassName;
	}
}
