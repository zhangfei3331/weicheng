using System.Runtime.CompilerServices;
using AGV.Pallet;
using GMGXqPUu2A6opyeDrP6;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Task.TaskStep;

internal class TaskStepSetAdaptiveTheta : TaskStepBase
{
	private JiRuQvUCC3pFQaOLq0u PWVxUZ7YiH;

	private double EKCxAiUZpB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepSetAdaptiveTheta(double P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		EKCxAiUZpB = P_0;
		PWVxUZ7YiH = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepSetAdaptiveTheta";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		LogManager.GetLogger("AGV").Debug("set adaptive theta:" + EKCxAiUZpB);
		PWVxUZ7YiH.muTVQ4Aewmt(EKCxAiUZpB);
		UHShoAX75m();
	}
}
