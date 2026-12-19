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

[TaskFactory(AGVType.Carry, TaskType.Loading)]
internal class TaskGetOfCarry : TaskBase, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path xVR6wWJslm;

	[CompilerGenerated]
	private IList<Path> eM26y40K7e;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xVR6wWJslm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			xVR6wWJslm = path;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("LoadingCheck", _0020: false);
		}
	}

	public bool AdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdaptiveMode", _0020: false);
		}
	}

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("PalletTypeID", -1);
		}
	}

	public double StopLengthForGet
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForGet", (float)Predefine.KxHeEslDxB().StopLengthForGet);
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfGet);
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
		return eM26y40K7e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void Bd56ikWDbP(IList<Path> P_0)
	{
		eM26y40K7e = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool ve16tuNFWW()
	{
		return Y9O2fELnNY().mcuJgMavr8("LoadingEarlier", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskGetOfCarry(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		Bd56ikWDbP(new List<Path> { P_1 });
		if (AdaptiveMode)
		{
			double num;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num);
			vkF22g9bTi(new TaskStepDetectForGetWithMove(P_1, path)
			{
				PalletTypeID = PalletTypeID
			});
			float num2 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			TaskStepMove taskStepMove = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.dHsYkGjbGv(0f - num2 + (float)Predefine.MoseQkpfFD().LoadingOffset);
			taskStepMove.AdaptiveMode = true;
			taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			taskStepMove.aUHhaEU3Z7(new string[1] { CompletedInformationTags.TARJcbcFA6 });
			taskStepMove.CompletedByTimeout = CompletedByTimeout;
			vkF22g9bTi(taskStepMove);
		}
		else
		{
			TaskStepMove taskStepMove = new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.J8EYBATV9d(ve16tuNFWW());
			taskStepMove.aUHhaEU3Z7(new string[1] { CompletedInformationTags.TARJcbcFA6 });
			taskStepMove.CutDistance = CutDistance;
			taskStepMove.CompletedByTimeout = CompletedByTimeout;
			vkF22g9bTi(taskStepMove);
		}
		vkF22g9bTi(new TaskStepPutUp
		{
			LoadingCheck = LoadingCheck
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskGetOfCarry";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (!switchSencer.ForkAtTop)
		{
			P_0 = "请将货叉抬起完成取货任务";
			return false;
		}
		if (LoadingCheck && !switchSencer.TouchGoods)
		{
			P_0 = "请将货物放置在货叉根部";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
