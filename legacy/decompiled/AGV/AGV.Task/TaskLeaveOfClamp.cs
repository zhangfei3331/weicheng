using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using AtLxa8iI9fI8xvuf9Am;
using CNvCa3ArEnhwQJJgia9;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Clamped, TaskType.MoveTo)]
internal class TaskLeaveOfClamp : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO, RPS6O8A05jVsRMYT6q3
{
	[CompilerGenerated]
	private Path YtX5ewGA8G;

	[CompilerGenerated]
	private IList<Path> kGE5b1lHdY;

	private TaskStepMove qki5HmRJvl;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YtX5ewGA8G;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			YtX5ewGA8G = ytX5ewGA8G;
		}
	}

	public bool Charging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Charging", _0020: false);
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

	public bool DoNotMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DoNotMoveFork", _0020: false);
		}
	}

	public bool EfficientMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("EfficientMode", Predefine.MoseQkpfFD().EfficientModeWhenLeaving);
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

	public float EndOffsetX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("EndOffsetX", 0f);
		}
	}

	public float EndOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("EndOffsetY", 0f);
		}
	}

	public float StartOffsetX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StartOffsetX", 0f);
		}
	}

	public float StartOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StartOffsetY", 0f);
		}
	}

	public bool PreciseMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("PreciseMode", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return kGE5b1lHdY;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void fyPlduccBQ(IList<Path> P_0)
	{
		kGE5b1lHdY = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double UdQVQLcbaCb()
	{
		return qki5HmRJvl.XclWcc4tXY();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskLeaveOfClamp(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		P_1 = TaskBase.M3b2LdPDbX(P_1, EndOffsetX, EndOffsetY);
		P_1 = TaskBase.ov02xAKaRX(P_1, StartOffsetX, StartOffsetY);
		Path = hSt244Xq06(P_1);
		fyPlduccBQ(new List<Path> { Path });
		if (Charging)
		{
			TaskStepMove taskStepMove = new TaskStepMove(P_1, oODdJQAmG2np1Pp7FaA.None);
			taskStepMove.fVyYWRxQ6a(Charging);
			taskStepMove.ChargingPile = 0;
			TaskStepMove taskStepMove2 = taskStepMove;
			qki5HmRJvl = taskStepMove;
			vkF22g9bTi(taskStepMove2);
		}
		else if (DoNotMoveFork)
		{
			TaskStepMove obj = new TaskStepMove(Path, FunctionOfMove)
			{
				PreciseMode = PreciseMode
			};
			TaskStepMove taskStepMove2 = obj;
			qki5HmRJvl = obj;
			vkF22g9bTi(taskStepMove2);
		}
		else if (ULL2yZ3Da6().Order == "")
		{
			crnIXIidnVXYBAOvCBD crnIXIidnVXYBAOvCBD = new crnIXIidnVXYBAOvCBD(Path, FunctionOfMove, "ZY", 0.0, Predefine.NH9eMEIqNh().DefaultLiftY, Predefine.NH9eMEIqNh().DefaultLiftZ, 0.0)
			{
				EfficientMode = EfficientMode
			};
			crnIXIidnVXYBAOvCBD.TaskStepMoveFork.HeightCheck = HeightCheck;
			crnIXIidnVXYBAOvCBD.uwZfFn8nkg().PreciseMode = PreciseMode;
			qki5HmRJvl = crnIXIidnVXYBAOvCBD.uwZfFn8nkg();
			vkF22g9bTi(crnIXIidnVXYBAOvCBD);
		}
		else
		{
			crnIXIidnVXYBAOvCBD crnIXIidnVXYBAOvCBD2 = new crnIXIidnVXYBAOvCBD(Path, FunctionOfMove, ULL2yZ3Da6().Order, 0.0, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0, ULL2yZ3Da6().C)
			{
				EfficientMode = EfficientMode
			};
			crnIXIidnVXYBAOvCBD2.TaskStepMoveFork.HeightCheck = HeightCheck;
			crnIXIidnVXYBAOvCBD2.uwZfFn8nkg().PreciseMode = PreciseMode;
			qki5HmRJvl = crnIXIidnVXYBAOvCBD2.uwZfFn8nkg();
			vkF22g9bTi(crnIXIidnVXYBAOvCBD2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskLeaveOfClamp";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		return LOV2JSumtu(out P_0);
	}
}
