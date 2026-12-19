using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Sensor;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Carry, TaskType.Unloading)]
internal class TaskPutOfCarry : TaskBase, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path tcJ6UX51ou;

	[CompilerGenerated]
	private IList<Path> n8H6AXjZWR;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tcJ6UX51ou;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tcJ6UX51ou = path;
		}
	}

	public bool UnloadingEarlier
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("UnloadingEarlier", _0020: false);
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("UnloadingCheck", _0020: false);
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfPut);
		}
	}

	public bool CompletedByTimeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("CompletedByTimeout", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return n8H6AXjZWR;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void HNeXnNrNvf(IList<Path> P_0)
	{
		n8H6AXjZWR = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool KT9X7syPU6()
	{
		return Y9O2fELnNY().mcuJgMavr8("Push", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskPutOfCarry(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		HNeXnNrNvf(new List<Path> { P_1 });
		if (KT9X7syPU6())
		{
			vkF22g9bTi(new TaskStepMove(Path.CutLastLineOfBackwardPath(Path, 0.1), (oODdJQAmG2np1Pp7FaA)2)
			{
				CutDistance = CutDistance
			});
			vkF22g9bTi(new TaskStepPutDown
			{
				UnloadingCheck = UnloadingCheck
			});
			vkF22g9bTi(new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2)
			{
				CutDistance = CutDistance
			});
			return;
		}
		TaskStepMove taskStepMove = new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2)
		{
			CutDistance = CutDistance,
			CompletedByTimeout = CompletedByTimeout
		};
		if (UnloadingEarlier)
		{
			taskStepMove.UnloadingEarlier = true;
			taskStepMove.aUHhaEU3Z7(new string[1] { CompletedInformationTags.IeHJK12FSJ });
		}
		vkF22g9bTi(taskStepMove);
		vkF22g9bTi(new TaskStepPutDown
		{
			UnloadingCheck = UnloadingCheck
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskPutOfCarry";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (!switchSencer.ForkAtBottom)
		{
			P_0 = "请将货叉落下完成任务";
			return false;
		}
		if (UnloadingCheck && switchSencer.ForkConstricted == true)
		{
			P_0 = "请将货物放下完成任务";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
