using System;
using System.Runtime.CompilerServices;
using AGV.Pallet;
using W6K9nBUEwR7PaZQQGjo;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepMoveForkUsingDetectRack : TaskStepBase
{
	private TaskStepMoveFork NBQDD8k255;

	private YRW4CDU1LO9a911fvvw QhCD4VYaTR;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMoveForkUsingDetectRack(string P_0, double P_1, double P_2, double P_3, double P_4)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		QhCD4VYaTR = LiftPerceptionFunction.LiftPerception;
		NBQDD8k255 = new TaskStepMoveFork(P_0, P_1, P_2, P_3, P_4);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveForkUsingDetectRack";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		NBQDD8k255.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		QhCD4VYaTR.Reset();
		QhCD4VYaTR.D99VQwalNuf();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (QhCD4VYaTR.i6YVQoRLvTm(out var value) == STATE.FindCrossGirder && Math.Abs(value) < Predefine.KxHeEslDxB().AlarmDistanceToRack)
		{
			NBQDD8k255.cmwVVF4xjk0(_0020: true);
		}
		NBQDD8k255.s1MVV62bqXN();
		if (NBQDD8k255.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}
}
