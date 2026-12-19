using System;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Pallet;
using W6K9nBUEwR7PaZQQGjo;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepCheckRackDistance : TaskStepBase
{
	private YRW4CDU1LO9a911fvvw ChZ0xniKMA;

	private DateTime USk000phco;

	[CompilerGenerated]
	private bool ImJ0rgUOfJ;

	public bool Breakdown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ImJ0rgUOfJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ImJ0rgUOfJ = imJ0rgUOfJ;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepCheckRackDistance()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		ChZ0xniKMA = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepCheckRackDistance";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		ChZ0xniKMA.Reset();
		ChZ0xniKMA.D99VQwalNuf();
		USk000phco = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (ChZ0xniKMA.i6YVQoRLvTm(out var num) == STATE.FindCrossGirder)
		{
			if (Math.Abs(num - Predefine.KxHeEslDxB().AlarmDistanceToRack) > 0.065)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748772, Emergency.Unrecoverable));
			}
			else
			{
				UHShoAX75m();
			}
		}
		if ((DateTime.Now - USk000phco).TotalSeconds > 5.0)
		{
			if (Breakdown)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748782, Emergency.Unrecoverable));
			}
			else
			{
				UHShoAX75m();
			}
		}
	}
}
