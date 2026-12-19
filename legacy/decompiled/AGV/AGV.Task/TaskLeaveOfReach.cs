using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using CNvCa3ArEnhwQJJgia9;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Reach, TaskType.MoveTo)]
internal class TaskLeaveOfReach : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, RPS6O8A05jVsRMYT6q3
{
	[CompilerGenerated]
	private Path Yb92e9nmS5;

	[CompilerGenerated]
	private IList<Path> h8t2beKV8D;

	private TaskStepMove Q0T2HHsrtm;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Yb92e9nmS5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Yb92e9nmS5 = yb92e9nmS;
		}
	}

	public bool HeightCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("HeightCheck", _0020: false);
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("WidthCheck", _0020: false);
		}
	}

	public bool DoNotMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DoNotMoveFork", _0020: false);
		}
	}

	public bool DecouplingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DecouplingFork", _0020: false);
		}
	}

	public oODdJQAmG2np1Pp7FaA FunctionOfMove
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (oODdJQAmG2np1Pp7FaA)Y9O2fELnNY().RuXJmHMfE2(typeof(oODdJQAmG2np1Pp7FaA), "FunctionOfMove", oODdJQAmG2np1Pp7FaA.None);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return h8t2beKV8D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void iZY2AEjGTM(IList<Path> P_0)
	{
		h8t2beKV8D = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double UdQVQLcbaCb()
	{
		return Q0T2HHsrtm.XclWcc4tXY();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskLeaveOfReach(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		iZY2AEjGTM(new List<Path> { P_1 });
		if (DoNotMoveFork)
		{
			Q0T2HHsrtm = new TaskStepMove(Path, FunctionOfMove)
			{
				WidthCheck = WidthCheck
			};
			vkF22g9bTi(Q0T2HHsrtm);
		}
		else if (ULL2yZ3Da6().Order == "")
		{
			TaskStepLeaveOfReach taskStepLeaveOfReach = new TaskStepLeaveOfReach(Path, FunctionOfMove, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, Predefine.NH9eMEIqNh().DefaultLiftY, Predefine.NH9eMEIqNh().DefaultLiftZ, 0.0)
			{
				DecouplingFork = DecouplingFork,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck
			};
			Q0T2HHsrtm = taskStepLeaveOfReach.mfC40aI8gs();
			vkF22g9bTi(taskStepLeaveOfReach);
		}
		else
		{
			TaskStepLeaveOfReach taskStepLeaveOfReach2 = new TaskStepLeaveOfReach(Path, FunctionOfMove, ULL2yZ3Da6().Order, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, ULL2yZ3Da6().P)
			{
				DecouplingFork = DecouplingFork,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck
			};
			Q0T2HHsrtm = taskStepLeaveOfReach2.mfC40aI8gs();
			vkF22g9bTi(taskStepLeaveOfReach2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskLeaveOfReach";
	}
}
