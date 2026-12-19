using System.Runtime.CompilerServices;
using AGV.Pallet;
using AGV.Paths;
using W6K9nBUEwR7PaZQQGjo;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectRackWhileTravel : TaskStepBase
{
	private YRW4CDU1LO9a911fvvw cqroxILdDr;

	private TaskStepMove TDvo0noy8d;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectRackWhileTravel(Path P_0, oODdJQAmG2np1Pp7FaA P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		cqroxILdDr = LiftPerceptionFunction.LiftPerception;
		TDvo0noy8d = new TaskStepMove(P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectRackWhileTravel";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		TDvo0noy8d.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		cqroxILdDr.i6YVQoRLvTm(out var _);
		TDvo0noy8d.s1MVV62bqXN();
		if (TDvo0noy8d.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		cqroxILdDr.Reset();
		cqroxILdDr.D99VQwalNuf();
	}
}
