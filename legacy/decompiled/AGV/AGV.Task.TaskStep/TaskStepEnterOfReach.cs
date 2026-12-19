using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns.Tester;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepEnterOfReach : TaskStepBase
{
	[CompilerGenerated]
	private TaskStepMove FTXDKY9Q9P;

	[CompilerGenerated]
	private TaskStepMoveFork sqYDVeuhMY;

	[CompilerGenerated]
	private TaskStepMoveFork taSDSQh1Vn;

	private Path WwdDFrkXy0;

	[CompilerGenerated]
	private double T75DnttsaT;

	[CompilerGenerated]
	private double kGbD7mWHI6;

	[CompilerGenerated]
	private bool P0qDZb0rge;

	public TaskStepMoveFork TaskStepMoveFork2
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return taSDSQh1Vn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			taSDSQh1Vn = taskStepMoveFork;
		}
	}

	public double FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return T75DnttsaT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			T75DnttsaT = t75DnttsaT;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return P0qDZb0rge;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			P0qDZb0rge = p0qDZb0rge;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMove fRKDg9L5n8()
	{
		return FTXDKY9Q9P;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void zJ7Df5Zv79(TaskStepMove P_0)
	{
		FTXDKY9Q9P = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMoveFork SSbDpQ0jU3()
	{
		return sqYDVeuhMY;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void l7TDm4Ymh7(TaskStepMoveFork P_0)
	{
		sqYDVeuhMY = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double HgUD1Wcaqj()
	{
		return kGbD7mWHI6;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void JV7DEwuUQY(double P_0)
	{
		kGbD7mWHI6 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepEnterOfReach(Path P_0, oODdJQAmG2np1Pp7FaA P_1, double P_2, double P_3, double P_4, double P_5)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		WwdDFrkXy0 = P_0;
		zJ7Df5Zv79(new TaskStepMove(P_0, P_1));
		if (P_1 == (oODdJQAmG2np1Pp7FaA)2 || P_1 == (oODdJQAmG2np1Pp7FaA)1)
		{
			fRKDg9L5n8().PreciseMode = true;
		}
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, P_3, P_4, P_5);
		taskStepMoveFork.YyshQW7bWH("1");
		l7TDm4Ymh7(taskStepMoveFork);
		TaskStepMoveFork taskStepMoveFork2 = new TaskStepMoveFork("X", P_2, 0.0, 0.0, 0.0);
		taskStepMoveFork2.YyshQW7bWH("2");
		TaskStepMoveFork2 = taskStepMoveFork2;
		JV7DEwuUQY(Predefine.NH9eMEIqNh().LiftXStartDistance);
		FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance;
		if (P_1 == (oODdJQAmG2np1Pp7FaA)1)
		{
			TaskStepMoveFork2.kPWgQV59dg(_0020: true);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepEnterOfReach";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		fRKDg9L5n8().KeepStill = !PQKDWUCobB();
		fRKDg9L5n8().s1MVV62bqXN();
		if (SSbDpQ0jU3().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			SSbDpQ0jU3().s1MVV62bqXN();
		}
		else
		{
			TaskStepMoveFork2.KeepStill = !aZLDYqXbQE();
			TaskStepMoveFork2.s1MVV62bqXN();
		}
		if (SSbDpQ0jU3().aYeVVnH1LAd() == TaskStatus.Completed && fRKDg9L5n8().aYeVVnH1LAd() == TaskStatus.Completed && TaskStepMoveFork2.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (LoadingCheck)
		{
			if (LoadingNoneBreakdownTester.RuntimeTest())
			{
				return false;
			}
			if (LoadingCheckHorizontalTester.RuntimeTest())
			{
				return false;
			}
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double ST4DhfP516()
	{
		return App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(WwdDFrkXy0.PathSegments.Last().GetPoint());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool PQKDWUCobB()
	{
		if (ST4DhfP516() < FinishDistance && SSbDpQ0jU3().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool aZLDYqXbQE()
	{
		if (fRKDg9L5n8().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			return true;
		}
		if (ST4DhfP516() < HgUD1Wcaqj())
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		fRKDg9L5n8().FePVVrEPgoo();
		if (SSbDpQ0jU3().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			SSbDpQ0jU3().FePVVrEPgoo();
		}
		TaskStepMoveFork2.FePVVrEPgoo();
	}
}
