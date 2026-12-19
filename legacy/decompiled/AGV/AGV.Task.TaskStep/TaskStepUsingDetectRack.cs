using System;
using System.Runtime.CompilerServices;
using AGV.Pallet;
using W6K9nBUEwR7PaZQQGjo;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepUsingDetectRack : TaskStepBase
{
	private TaskStepMoveFork kNyDx6a6rY;

	private TaskStepMoveForkWithMove BR1D0HURrp;

	private YRW4CDU1LO9a911fvvw i5jDrYPEim;

	private bool yykDo1FCsP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepUsingDetectRack(TaskStepMoveFork P_0, TaskStepMoveForkWithMove P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		kNyDx6a6rY = P_0;
		BR1D0HURrp = P_1;
		i5jDrYPEim = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepUsingDetectRack";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		BR1D0HURrp.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		i5jDrYPEim.Reset();
		i5jDrYPEim.D99VQwalNuf();
		yykDo1FCsP = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		double value;
		switch (i5jDrYPEim.i6YVQoRLvTm(out value))
		{
		case STATE.FindCrossGirder:
			if (Math.Abs(value) < Predefine.KxHeEslDxB().AlarmDistanceToRack)
			{
				BR1D0HURrp.cmwVVF4xjk0(_0020: true);
			}
			yykDo1FCsP = true;
			break;
		case STATE.NoCrossDetected:
			yykDo1FCsP = true;
			break;
		}
		if (yykDo1FCsP)
		{
			if (kNyDx6a6rY != null && kNyDx6a6rY.aYeVVnH1LAd() != TaskStatus.Completed)
			{
				kNyDx6a6rY.s1MVV62bqXN();
			}
			else
			{
				BR1D0HURrp.s1MVV62bqXN();
			}
		}
		if (BR1D0HURrp.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}
}
