using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Paths;
using AGV.Task;
using AGV.Task.TaskStep;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AtLxa8iI9fI8xvuf9Am;

internal class crnIXIidnVXYBAOvCBD : TaskStepBase
{
	[CompilerGenerated]
	private TaskStepMove kU6athPiDf;

	[CompilerGenerated]
	private TaskStepMoveFork JjUaN5VAjj;

	[CompilerGenerated]
	private double GyxaR7EBma;

	[CompilerGenerated]
	private bool phsaeS6p2p;

	private Path Ajlab639hC;

	private bool SyHaHul60E;

	public TaskStepMoveFork TaskStepMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JjUaN5VAjj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			JjUaN5VAjj = jjUaN5VAjj;
		}
	}

	public bool EfficientMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return phsaeS6p2p;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			phsaeS6p2p = flag;
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return uwZfFn8nkg().WidthCheck;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			uwZfFn8nkg().WidthCheck = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMove uwZfFn8nkg()
	{
		return kU6athPiDf;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void mLHfnLtau5(TaskStepMove P_0)
	{
		kU6athPiDf = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double bL5fIha2MA()
	{
		return GyxaR7EBma;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void OAYfz6WJoE(double P_0)
	{
		GyxaR7EBma = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public crnIXIidnVXYBAOvCBD(Path P_0, oODdJQAmG2np1Pp7FaA P_1, string P_2, double P_3, double P_4, double P_5, double P_6, double P_7 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Ajlab639hC = P_0;
		mLHfnLtau5(new TaskStepMove(P_0, P_1));
		TaskStepMoveFork = new TaskStepMoveFork(P_2, P_3, P_4, P_5, P_6, P_7);
		OAYfz6WJoE(Predefine.NH9eMEIqNh().LiftStartDistance);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveForkAfterMove";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		SyHaHul60E = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		TaskStepMoveFork.KeepStill = !cPHfSFCkhu();
		if (cPHfSFCkhu() && !EfficientMode && !SyHaHul60E)
		{
			SyHaHul60E = true;
		}
		uwZfFn8nkg().KeepStill = !TaskStepMoveFork.KeepStill && SyHaHul60E && TaskStepMoveFork.aYeVVnH1LAd() != TaskStatus.Completed;
		uwZfFn8nkg().s1MVV62bqXN();
		TaskStepMoveFork.s1MVV62bqXN();
		if (TaskStepMoveFork.aYeVVnH1LAd() == TaskStatus.Completed && uwZfFn8nkg().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool cPHfSFCkhu()
	{
		if (uwZfFn8nkg().XclWcc4tXY() > bL5fIha2MA() || uwZfFn8nkg().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		uwZfFn8nkg().FePVVrEPgoo();
		TaskStepMoveFork.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return uwZfFn8nkg().cQ0VV717J8W().Union(TaskStepMoveFork.cQ0VV717J8W());
	}
}
