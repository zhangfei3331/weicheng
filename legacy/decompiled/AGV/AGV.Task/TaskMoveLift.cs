using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

[TaskFactory(AGVType.Clamped, TaskType.MoveLift, PathIsRequired = false)]
[TaskFactory(AGVType.Reach, TaskType.MoveLift, PathIsRequired = false)]
[TaskFactory(AGVType.CounterBalanced, TaskType.MoveLift, PathIsRequired = false)]
internal class TaskMoveLift : TaskWithForkParameter
{
	public double PressureThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PressureThreshold", Predefine.NH9eMEIqNh().PressureThreshold);
		}
	}

	public bool CompletedByOverPressure
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("CompletedByOverPressure", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskMoveLift(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		string text = "";
		if (CompletedByOverPressure)
		{
			text = "XYZCP";
		}
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork(ULL2yZ3Da6().Order, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, ULL2yZ3Da6().P, ULL2yZ3Da6().C);
		taskStepMoveFork.CtpgMKnNwZ(text);
		taskStepMoveFork.PressureThreshold = PressureThreshold;
		vkF22g9bTi(taskStepMoveFork);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskMoveLift";
	}
}
