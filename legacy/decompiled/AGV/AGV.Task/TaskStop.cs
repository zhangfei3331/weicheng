using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

[TaskFactory(AGVType.Reach, TaskType.Stop, PathIsRequired = false)]
[TaskFactory(AGVType.CounterBalanced, TaskType.Stop, PathIsRequired = false)]
[TaskFactory(AGVType.Trailer, TaskType.Stop, PathIsRequired = false)]
[TaskFactory(AGVType.Carry, TaskType.Stop, PathIsRequired = false)]
internal class TaskStop : TaskBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	protected float zxi99Oo6nq()
	{
		return Y9O2fELnNY().u6sJDNnd5F("Senconds", -1f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStop(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		TaskStepWait taskStepWait = new TaskStepWait();
		taskStepWait.QClhXJhh7x(zxi99Oo6nq());
		taskStepWait.aUHhaEU3Z7(CompletedInformationTags.nLIJItbKwD);
		vkF22g9bTi(taskStepWait);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskStop";
	}
}
