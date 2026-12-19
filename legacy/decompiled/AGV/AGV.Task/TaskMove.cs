using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using CNvCa3ArEnhwQJJgia9;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Trailer, TaskType.MoveTo)]
[TaskFactory(AGVType.Carry, TaskType.MoveTo)]
internal class TaskMove : TaskBase, OJ7UTQAdFESyZ2y2uSi, RPS6O8A05jVsRMYT6q3
{
	[CompilerGenerated]
	private Path aU3XK8jVp3;

	[CompilerGenerated]
	private IList<Path> VCdXV7oAx8;

	private TaskStepMove b63XSBgkbU;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aU3XK8jVp3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			aU3XK8jVp3 = path;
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
		return VCdXV7oAx8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void Df5X1VgTo7(IList<Path> P_0)
	{
		VCdXV7oAx8 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public float vKDXEuCBXA()
	{
		return Y9O2fELnNY().u6sJDNnd5F("Senconds", 0f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double UdQVQLcbaCb()
	{
		return b63XSBgkbU.XclWcc4tXY();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskMove(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		Df5X1VgTo7(new List<Path> { P_1 });
		b63XSBgkbU = new TaskStepMove(Path, FunctionOfMove)
		{
			PreciseMode = PreciseMode
		};
		if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)1)
		{
			b63XSBgkbU.aUHhaEU3Z7(CompletedInformationTags.PItJ7OQdZ5);
		}
		vkF22g9bTi(b63XSBgkbU);
		if (vKDXEuCBXA() > 0f)
		{
			TaskStepWait taskStepWait = new TaskStepWait();
			taskStepWait.QClhXJhh7x(vKDXEuCBXA());
			vkF22g9bTi(taskStepWait);
		}
		else if (vKDXEuCBXA() < 0f)
		{
			vkF22g9bTi(new TaskStepWait());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskMove";
	}
}
