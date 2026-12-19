using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.CounterBalanced, TaskType.Loading)]
internal class TaskGetOfCounterBalanced : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public TaskGetOfCounterBalanced _003C_003E4__this;

		public Path path;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass49_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_1
	{
		public TaskStepDetectPelletPositionWhileLifting detect;

		public _003C_003Ec__DisplayClass49_0 CS_0024_003C_003E8__locals1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass49_1()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal double _003C_002Ector_003Eb__2()
		{
			return detect.yPhrzTlp12() + CS_0024_003C_003E8__locals1._003C_003E4__this.AdaptiveOutZOffset;
		}
	}

	[CompilerGenerated]
	private Path MNQPSc1p6u;

	[CompilerGenerated]
	private IList<Path> b7tPF7AlQg;

	private TaskStepDetectForGet aMDPn8BLvv;

	[CompilerGenerated]
	private bool VK6P7YLP9I;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MNQPSc1p6u;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			MNQPSc1p6u = mNQPSc1p6u;
		}
	}

	public string AdaptiveMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().tFOJo6Q27Z("AdaptiveMask", "XYZT");
		}
	}

	public double VelocityLimitOfZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("VelocityLimitOfZ", 2.0);
		}
	}

	public bool PerceptionWhileLifting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VK6P7YLP9I;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VK6P7YLP9I = vK6P7YLP9I;
		}
	}

	public bool Perception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Perception", AdaptiveMode);
		}
	}

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("ParkWhileMovingFork", _0020: false);
		}
	}

	public float FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("FinishDistance", (float)Predefine.NH9eMEIqNh().LiftReachDistance);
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

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", float.NaN);
		}
	}

	public bool HeightAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("HeightAdaptiveMode", _0020: true);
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

	public double AdaptiveOutZOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("AdaptiveOutZOffset", 0.2);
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

	public double PalletScanStartHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PalletScanStartHeight", double.NaN);
		}
	}

	public double PalletScanEndHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PalletScanEndHeight", double.NaN);
		}
	}

	public float PerceptionTheoriticalDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionTheoriticalDistance", 1.3f);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return b7tPF7AlQg;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void YpAPov3rMw(IList<Path> P_0)
	{
		b7tPF7AlQg = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool y8XPhsipXw()
	{
		return Y9O2fELnNY().mcuJgMavr8("PerceptionWhileLifting", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskGetOfCounterBalanced(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		_003C_003Ec__DisplayClass49_0 CS_0024_003C_003E8__locals47 = new _003C_003Ec__DisplayClass49_0();
		CS_0024_003C_003E8__locals47.path = P_1;
		base._002Ector(P_0, P_2);
		CS_0024_003C_003E8__locals47._003C_003E4__this = this;
		Path path = vPV2hQrLnY(CS_0024_003C_003E8__locals47.path, EndOffsetX, EndOffsetY);
		CS_0024_003C_003E8__locals47.path = TaskBase.M3b2LdPDbX(path, EndOffsetX, EndOffsetY);
		CS_0024_003C_003E8__locals47.path = hSt244Xq06(CS_0024_003C_003E8__locals47.path);
		Path = CS_0024_003C_003E8__locals47.path;
		YpAPov3rMw(new List<Path> { CS_0024_003C_003E8__locals47.path });
		if ((double)ULL2yZ3Da6().OutZ <= (double)ULL2yZ3Da6().Z + 0.05)
		{
			throw new ArgumentException("入叉高度(Z)+0.05m要小于出叉高度(OutZ)");
		}
		CheckPerceptionWhileLifting();
		if (PerceptionWhileLifting)
		{
			PerceptionWhileLiftingFlow();
		}
		else if (AdaptiveMode || Perception)
		{
			double num;
			Path path2 = TaskBase.uKE2XVNGBH(CS_0024_003C_003E8__locals47.path, Predefine.KxHeEslDxB().StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num);
			double num2 = Predefine.NH9eMEIqNh().LiftReachDistance - num;
			vkF22g9bTi(new TaskStepDetectWithMoveAndFork((!float.IsNaN(PerceptionHeight)) ? ((double)PerceptionHeight) : ((double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference), CS_0024_003C_003E8__locals47.path, path2, "Z", 0.0, 0.0, 0.0, double.NaN)
			{
				PalletTypeID = PalletTypeID,
				FinishDistance = num2,
				HeightAdaptiveMode = HeightAdaptiveMode,
				ParkWhileMovingFork = ParkWhileMovingFork
			});
			TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0);
			taskStepMoveFork.blBgKgfSyI(_0020: true);
			vkF22g9bTi(taskStepMoveFork);
			float num3 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			TaskStepMove taskStepMove = new TaskStepMove(CS_0024_003C_003E8__locals47.path, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.dHsYkGjbGv(0f - num3 + (float)Predefine.MoseQkpfFD().LoadingOffset);
			taskStepMove.AdaptiveMode = AdaptiveMode;
			taskStepMove.AdaptiveMask = AdaptiveMask;
			taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			vkF22g9bTi(taskStepMove);
			TaskStepMoveFork taskStepMoveFork2 = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
			taskStepMoveFork2.LoadingCheck = LoadingCheck;
			taskStepMoveFork2.blBgKgfSyI(_0020: true);
			vkF22g9bTi(taskStepMoveFork2);
		}
		else
		{
			if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			}
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(CS_0024_003C_003E8__locals47.path, (oODdJQAmG2np1Pp7FaA)1, "Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0);
			taskStepMoveForkBeforeStop.FinishDistance = FinishDistance;
			taskStepMoveForkBeforeStop.LoadingCheck = LoadingCheck;
			taskStepMoveForkBeforeStop.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop2 = taskStepMoveForkBeforeStop;
			taskStepMoveForkBeforeStop2.n5efQIyIZf().CutDistance = CutDistance;
			vkF22g9bTi(taskStepMoveForkBeforeStop2);
			TaskStepMoveFork taskStepMoveFork3 = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
			taskStepMoveFork3.LoadingCheck = LoadingCheck;
			taskStepMoveFork3.blBgKgfSyI(_0020: true);
			vkF22g9bTi(taskStepMoveFork3);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		void CheckPerceptionWhileLifting()
		{
			CS_0024_003C_003E8__locals47._003C_003E4__this.PerceptionWhileLifting = CS_0024_003C_003E8__locals47._003C_003E4__this.y8XPhsipXw();
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.PerceptionWhileLifting && (double)CS_0024_003C_003E8__locals47._003C_003E4__this.ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().HeightAbovePallet > Predefine.NH9eMEIqNh().MaxLiftZ)
			{
				throw new Exception("边提边扫高度超过货叉最高高度");
			}
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		void PerceptionWhileLiftingFlow()
		{
			_003C_003Ec__DisplayClass49_1 CS_0024_003C_003E8__locals49 = new _003C_003Ec__DisplayClass49_1();
			CS_0024_003C_003E8__locals49.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals47;
			CS_0024_003C_003E8__locals47._003C_003E4__this.pCRP0a3tOm(CS_0024_003C_003E8__locals47.path, out var path3, out var num4, out var num5, out var num6);
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.ParkWhileMovingFork)
			{
				TaskStepMoveForkWithMove taskStepMoveForkWithMove = new TaskStepMoveForkWithMove(path3, oODdJQAmG2np1Pp7FaA.None, "Z", Predefine.NH9eMEIqNh().DefaultLiftX, CS_0024_003C_003E8__locals47._003C_003E4__this.ULL2yZ3Da6().Y, num5, 0.0);
				taskStepMoveForkWithMove.uIJW3FHeeJ(true);
				TaskStepMoveForkWithMove taskStepMoveForkWithMove2 = taskStepMoveForkWithMove;
				CS_0024_003C_003E8__locals47._003C_003E4__this.vkF22g9bTi(taskStepMoveForkWithMove2);
			}
			else
			{
				TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop3 = new TaskStepMoveForkBeforeStop(path3, oODdJQAmG2np1Pp7FaA.None, "ZY", Predefine.NH9eMEIqNh().DefaultLiftX, CS_0024_003C_003E8__locals47._003C_003E4__this.ULL2yZ3Da6().Y, num5, 0.0)
				{
					FinishDistance = num4
				};
				CS_0024_003C_003E8__locals47._003C_003E4__this.vkF22g9bTi(taskStepMoveForkBeforeStop3);
			}
			CS_0024_003C_003E8__locals49.detect = new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(CS_0024_003C_003E8__locals47.path, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0, num6, 0.0);
			CS_0024_003C_003E8__locals49.detect.EwXrIJGGx3(CS_0024_003C_003E8__locals47._003C_003E4__this.VelocityLimitOfZ);
			CS_0024_003C_003E8__locals47._003C_003E4__this.vkF22g9bTi(CS_0024_003C_003E8__locals49.detect);
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.AdaptiveMask.Contains("Z"))
			{
				TaskGetOfCounterBalanced taskGetOfCounterBalanced = CS_0024_003C_003E8__locals47._003C_003E4__this;
				TaskStepMoveFork2 taskStepMoveFork4 = new TaskStepMoveFork2("Z");
				taskStepMoveFork4.wFyDNFjCo5(CS_0024_003C_003E8__locals49.detect.yPhrzTlp12);
				taskGetOfCounterBalanced.vkF22g9bTi(taskStepMoveFork4);
			}
			else
			{
				CS_0024_003C_003E8__locals47._003C_003E4__this.vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, CS_0024_003C_003E8__locals47._003C_003E4__this.ULL2yZ3Da6().Z, 0.0));
			}
			float num7 = (float)((double)CS_0024_003C_003E8__locals47._003C_003E4__this.CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			TaskGetOfCounterBalanced taskGetOfCounterBalanced2 = CS_0024_003C_003E8__locals47._003C_003E4__this;
			TaskStepMove taskStepMove2 = new TaskStepMove(CS_0024_003C_003E8__locals47.path, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove2.dHsYkGjbGv(0f - num7 + (float)Predefine.MoseQkpfFD().LoadingOffset);
			taskStepMove2.AdaptiveMode = true;
			taskStepMove2.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			taskStepMove2.AdaptiveMask = CS_0024_003C_003E8__locals47._003C_003E4__this.AdaptiveMask;
			taskGetOfCounterBalanced2.vkF22g9bTi(taskStepMove2);
			if (CS_0024_003C_003E8__locals47._003C_003E4__this.AdaptiveMask.Contains("Z"))
			{
				TaskGetOfCounterBalanced taskGetOfCounterBalanced3 = CS_0024_003C_003E8__locals47._003C_003E4__this;
				TaskStepMoveFork2 taskStepMoveFork5 = new TaskStepMoveFork2("Z");
				taskStepMoveFork5.wFyDNFjCo5([MethodImpl(MethodImplOptions.NoInlining)] () =>
				{
					return CS_0024_003C_003E8__locals49.detect.yPhrzTlp12() + CS_0024_003C_003E8__locals49.CS_0024_003C_003E8__locals1._003C_003E4__this.AdaptiveOutZOffset;
				});
				taskStepMoveFork5.LoadingCheck = CS_0024_003C_003E8__locals47._003C_003E4__this.LoadingCheck;
				taskGetOfCounterBalanced3.vkF22g9bTi(taskStepMoveFork5);
			}
			else
			{
				CS_0024_003C_003E8__locals47._003C_003E4__this.vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, CS_0024_003C_003E8__locals47._003C_003E4__this.ULL2yZ3Da6().OutZ, 0.0)
				{
					LoadingCheck = CS_0024_003C_003E8__locals47._003C_003E4__this.LoadingCheck
				});
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double XmgPxe0CQv(double P_0, double P_1)
	{
		if (double.IsNaN(P_0))
		{
			return (double)ULL2yZ3Da6().Z + P_1;
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pCRP0a3tOm(Path P_0, out Path P_1, out double P_2, out double P_3, out double P_4)
	{
		P_1 = TaskBase.uKE2XVNGBH(P_0, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out var num);
		P_2 = Predefine.NH9eMEIqNh().LiftReachDistance - num;
		if (P_2 < 0.0)
		{
			P_2 = 0.0;
		}
		if (float.IsNaN(PerceptionHeight))
		{
			if (PerceptionWhileLifting)
			{
				P_3 = XmgPxe0CQv(PalletScanStartHeight, Predefine.KxHeEslDxB().HeightAbovePallet);
			}
			else
			{
				P_3 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference;
			}
		}
		else
		{
			P_3 = PerceptionHeight;
		}
		if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			throw new ArgumentException("Perception height is larger than MaxLiftZ");
		}
		P_4 = XmgPxe0CQv(PalletScanEndHeight, Predefine.KxHeEslDxB().HeightBelowPallet);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void GCMVVc4j3oP()
	{
		if (AdaptiveMode && aMDPn8BLvv != null)
		{
			App.AGV.kpDb49tlZJ().PalletPosture = aMDPn8BLvv.N2PWgW2GIF();
			roP2PdmKad("OnTaskCompleted,LiftPerception," + App.AGV.kpDb49tlZJ().PalletPosture.ToString());
		}
		base.GCMVVc4j3oP();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskGetOfCounterBalanced";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		if (LoadingCheck && !App.AGV.kpDb49tlZJ().TouchGoods)
		{
			P_0 = "未取到货物";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
