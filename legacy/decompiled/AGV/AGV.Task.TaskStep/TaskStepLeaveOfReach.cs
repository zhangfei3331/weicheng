using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Geometry;
using AGV.Paths;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepLeaveOfReach : TaskStepBase
{
	[CompilerGenerated]
	private TaskStepMove gKM4sMD6aw;

	[CompilerGenerated]
	private TaskStepMoveFork hcv41xXcYr;

	[CompilerGenerated]
	private TaskStepMoveFork fBt4EVsaR7;

	private Path ugp4Cgt1MW;

	[CompilerGenerated]
	private double XEY4u80gbT;

	[CompilerGenerated]
	private bool iL94cdSEf8;

	private bool M244KaBVnx;

	private int Heu4VQMBEP;

	public TaskStepMoveFork TaskStepMoveFork2
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fBt4EVsaR7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			fBt4EVsaR7 = taskStepMoveFork;
		}
	}

	public bool DecouplingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iL94cdSEf8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iL94cdSEf8 = flag;
		}
	}

	public bool HeightCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TaskStepMoveFork2.HeightCheck;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			TaskStepMoveFork2.HeightCheck = flag;
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mfC40aI8gs().WidthCheck;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			mfC40aI8gs().WidthCheck = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMove mfC40aI8gs()
	{
		return gKM4sMD6aw;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void zKi4r1ME0c(TaskStepMove P_0)
	{
		gKM4sMD6aw = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMoveFork X5l4DLVM9b()
	{
		return hcv41xXcYr;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void dPP445O9e5(TaskStepMoveFork P_0)
	{
		hcv41xXcYr = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double Q6o4gfuIYh()
	{
		return XEY4u80gbT;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void B1J4fsZb03(double P_0)
	{
		XEY4u80gbT = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepLeaveOfReach(Path P_0, oODdJQAmG2np1Pp7FaA P_1, string P_2, double P_3, double P_4, double P_5, double P_6)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		ugp4Cgt1MW = P_0;
		zKi4r1ME0c(new TaskStepMove(P_0, P_1));
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("X", Predefine.NH9eMEIqNh().DefaultLiftX, 0.0, 0.0, 0.0);
		taskStepMoveFork.YyshQW7bWH("1");
		dPP445O9e5(taskStepMoveFork);
		TaskStepMoveFork taskStepMoveFork2 = new TaskStepMoveFork(P_2, P_3, P_4, P_5, P_6);
		taskStepMoveFork2.YyshQW7bWH("2");
		TaskStepMoveFork2 = taskStepMoveFork2;
		B1J4fsZb03(Predefine.NH9eMEIqNh().LiftStartDistance);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepLeaveOfReach";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qfsVVXRdiXv()
	{
		base.qfsVVXRdiXv();
		M244KaBVnx = TaskStepMove.vpdYIfpudv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		if (X5l4DLVM9b().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			X5l4DLVM9b().s1MVV62bqXN();
		}
		else
		{
			TaskStepMoveFork2.KeepStill = !mNs4L0n3Qd();
			TaskStepMoveFork2.s1MVV62bqXN();
		}
		mfC40aI8gs().KeepStill = !hn54xK6YKN();
		mfC40aI8gs().s1MVV62bqXN();
		lSy46KW1NC();
		if (X5l4DLVM9b().aYeVVnH1LAd() == TaskStatus.Completed && mfC40aI8gs().aYeVVnH1LAd() == TaskStatus.Completed && TaskStepMoveFork2.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void lSy46KW1NC()
	{
		if (!M244KaBVnx || !(mfC40aI8gs().XclWcc4tXY() < Q6o4gfuIYh()))
		{
			return;
		}
		DisplacementSencer displacementSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<DisplacementSencer>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (DisplacementSencer item) =>
		{
			return item.Function == "P";
		});
		if (displacementSencer != null && displacementSencer.Distance > 0.014)
		{
			Heu4VQMBEP++;
		}
		else
		{
			Heu4VQMBEP = 0;
		}
		if (Heu4VQMBEP > 5)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748752, Emergency.Unrecoverable));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool mNs4L0n3Qd()
	{
		if (mfC40aI8gs().XclWcc4tXY() > Q6o4gfuIYh() || mfC40aI8gs().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool hn54xK6YKN()
	{
		if (DecouplingFork)
		{
			return true;
		}
		if (X5l4DLVM9b().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			return true;
		}
		if (ugp4Cgt1MW.Segments[0] is LineSegment lineSegment && App.AGV.PostureAnalyser.ArmPosture.GetPosition().DistanceFrom(lineSegment.Start) < lineSegment.Length)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		mfC40aI8gs().FePVVrEPgoo();
		if (X5l4DLVM9b().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			X5l4DLVM9b().FePVVrEPgoo();
		}
		TaskStepMoveFork2.FePVVrEPgoo();
	}
}
