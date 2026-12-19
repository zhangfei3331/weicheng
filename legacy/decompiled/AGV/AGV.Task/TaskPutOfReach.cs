using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using AGV.Sensor;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Reach, TaskType.Unloading)]
internal class TaskPutOfReach : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path puj6QQZ8ut;

	[CompilerGenerated]
	private IList<Path> tbI6GsSlgG;

	[CompilerGenerated]
	private bool cmP6vOZLNJ;

	[CompilerGenerated]
	private bool jfw6MfmP4O;

	private bool oAO6sydTbE;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return puj6QQZ8ut;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			puj6QQZ8ut = path;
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

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("ParkWhileMovingFork", _0020: false);
		}
	}

	public bool DoNotRecoverFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DoNotRecoverFork", _0020: false);
		}
	}

	public bool PerceptionWhileLifting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cmP6vOZLNJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cmP6vOZLNJ = flag;
		}
	}

	public string AdjustMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().tFOJo6Q27Z("AdjustMask", "XYZP");
		}
	}

	public bool Perception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jfw6MfmP4O;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jfw6MfmP4O = flag;
		}
	}

	public bool PerceptionForRack
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("PerceptionForRack", _0020: false);
		}
	}

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("PalletTypeID", 0);
		}
	}

	public float PerceptionPitch
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionPitch", float.NaN);
		}
	}

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", -1f);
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

	public double StopLengthForRack
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForRack", (float)Predefine.KxHeEslDxB().StopLengthForRack);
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return tbI6GsSlgG;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void GrT62ZZt73(IList<Path> P_0)
	{
		tbI6GsSlgG = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool Dni66fxWV5()
	{
		return Y9O2fELnNY().mcuJgMavr8("PerceptionWhileLifting", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool SZr6oISpvi()
	{
		return Y9O2fELnNY().mcuJgMavr8("Perception", Dni66fxWV5());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void NBN6k2j0Zl(Path P_0, out Path P_1, out double P_2, out double P_3, out double P_4, out double P_5, out double P_6)
	{
		P_1 = TaskBase.uKE2XVNGBH(P_0, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out P_6);
		P_2 = Predefine.NH9eMEIqNh().LiftReachDistance - P_6;
		if (P_2 < 0.0)
		{
			P_2 = 0.0;
		}
		if (PerceptionHeight < 0f)
		{
			P_3 = (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().GoodsHeightDifference;
		}
		else
		{
			P_3 = PerceptionHeight;
		}
		if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			if (double.IsNaN(Predefine.NH9eMEIqNh().MaxLiftP) || Predefine.NH9eMEIqNh().MaxLiftP <= 0.0)
			{
				throw new ArgumentException("Perception height is larger than MaxLiftZ");
			}
			if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ + Predefine.NH9eMEIqNh().MaxLiftP * (double)PerceptionTheoriticalDistance + 0.03)
			{
				throw new ArgumentException("Perception height is much larger than MaxLiftZ");
			}
		}
		P_4 = ULL2yZ3Da6().OutZ;
		if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			P_5 = Predefine.NH9eMEIqNh().MaxLiftP;
			ULL2yZ3Da6().P = (float)Predefine.NH9eMEIqNh().MaxLiftP;
		}
		else if (!float.IsNaN(PerceptionPitch))
		{
			P_5 = PerceptionPitch;
		}
		else
		{
			P_5 = 0.0;
		}
		P_3 -= Math.Sin(P_5) * (double)PerceptionTheoriticalDistance;
		P_4 -= Math.Sin(P_5) * (double)PerceptionTheoriticalDistance;
		if (P_3 < Predefine.NH9eMEIqNh().DefaultLiftZ && !oAO6sydTbE)
		{
			P_3 = Predefine.NH9eMEIqNh().DefaultLiftZ;
		}
		if (PerceptionWhileLifting && P_4 < Predefine.NH9eMEIqNh().DefaultLiftZ && !oAO6sydTbE)
		{
			P_4 = Predefine.NH9eMEIqNh().DefaultLiftZ;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JPY6qAPJEG()
	{
		if (!double.IsNaN(ULL2yZ3Da6().OutP) && ULL2yZ3Da6().OutP != 0f)
		{
			throw new ArgumentException("出叉倾角(OutP)必须为0");
		}
		if ((double)ULL2yZ3Da6().OutZ > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			throw new ArgumentException("出叉高度(OutZ)大于货叉最大高度(LiftMaxZ)");
		}
		if ((double)ULL2yZ3Da6().OutZ + 0.05 >= (double)ULL2yZ3Da6().Z)
		{
			throw new ArgumentException("出叉高度(OutZ)+0.05要小于入叉高度(Z)");
		}
		if (Path.Forward)
		{
			throw new ArgumentException("放货路径暂不支持前进路径");
		}
		oAO6sydTbE = false;
		bool flag = false;
		if (Path.GetSegments().Count() != 0)
		{
			ISegment segment = Path.GetSegments().Last();
			Posture posture = new Posture(segment.End.X, segment.End.Y, segment.EndDirection.Value + (Path.Forward ? 0.0 : Math.PI));
			foreach (RackStorageRegionConfig value in TaskWithForkParameter.onI2kTjuTR.GetValues(posture))
			{
				if (value.ITBJrCFaVW)
				{
					flag = true;
				}
			}
		}
		if (flag && (double)ULL2yZ3Da6().Z < Predefine.NH9eMEIqNh().DefaultLiftZ)
		{
			oAO6sydTbE = true;
		}
		else if ((double)ULL2yZ3Da6().Z < Predefine.NH9eMEIqNh().DefaultLiftZ)
		{
			ULL2yZ3Da6().Z = (float)Predefine.NH9eMEIqNh().DefaultLiftZ;
		}
		ULL2yZ3Da6().OutP = 0f;
		if (double.IsNaN(ULL2yZ3Da6().P))
		{
			ULL2yZ3Da6().P = 0f;
		}
		PerceptionWhileLifting = Dni66fxWV5();
		Perception = SZr6oISpvi();
		if ((double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().GoodsHeightDifference > Predefine.NH9eMEIqNh().MaxLiftZ && PerceptionWhileLifting)
		{
			Perception = true;
			PerceptionWhileLifting = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskPutOfReach(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		P_1 = nCT2BF69Mf(P_1);
		GrT62ZZt73(new List<Path> { P_1 });
		psY2wvFcLQ();
		JPY6qAPJEG();
		if (oAO6sydTbE)
		{
			u3M65iKrWu(P_1, P_2);
		}
		else if (PerceptionWhileLifting || Perception)
		{
			XnD6l1grMb(P_1, P_2);
		}
		else
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0));
				vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
				{
					CutDistance = CutDistance
				});
				vkF22g9bTi(new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
			}
			else if (PerceptionForRack && (double)ULL2yZ3Da6().OutZ > 0.2 && ULL2yZ3Da6().P == 0f)
			{
				TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(P_1, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0)
				{
					FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance
				};
				taskStepMoveForkBeforeStop.n5efQIyIZf().CutDistance = CutDistance;
				vkF22g9bTi(taskStepMoveForkBeforeStop);
				vkF22g9bTi(new TaskStepMoveForkUsingDetectRack("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
			}
			else
			{
				TaskStepEnterOfReach taskStepEnterOfReach = new TaskStepEnterOfReach(Path, (oODdJQAmG2np1Pp7FaA)2, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0);
				taskStepEnterOfReach.fRKDg9L5n8().CutDistance = CutDistance;
				vkF22g9bTi(taskStepEnterOfReach);
			}
		}
		if (ULL2yZ3Da6().OutP != ULL2yZ3Da6().P)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().OutP));
		}
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
		taskStepMoveFork.UnloadingCheck = UnloadingCheck;
		taskStepMoveFork.blBgKgfSyI(_0020: true);
		vkF22g9bTi(taskStepMoveFork);
		if (!DoNotRecoverFork)
		{
			vkF22g9bTi(new TaskStepMoveFork("X", Predefine.NH9eMEIqNh().DefaultLiftX, 0.0, 0.0, 0.0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void XnD6l1grMb(Path P_0, IDictionary<string, string> P_1)
	{
		NBN6k2j0Zl(P_0, out var path, out var num, out var num2, out var num3, out var num4, out var _);
		if (ParkWhileMovingFork)
		{
			TaskStepMoveForkWithMove taskStepMoveForkWithMove = new TaskStepMoveForkWithMove(path, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num2, 0.0);
			taskStepMoveForkWithMove.uIJW3FHeeJ(true);
			vkF22g9bTi(taskStepMoveForkWithMove);
		}
		else
		{
			vkF22g9bTi(new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num2, 0.0)
			{
				FinishDistance = num
			});
		}
		vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, num4));
		if (Perception)
		{
			TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0.0)
			{
				Breakdown = true,
				PalletTypeID = PalletTypeID
			};
			vkF22g9bTi(taskStepDetectForPut);
			if (AdjustMask.Contains("Y"))
			{
				TaskStepMoveFork2 taskStepMoveFork = new TaskStepMoveFork2("Y");
				taskStepMoveFork.wFyDNFjCo5(taskStepDetectForPut.OthW9I6ilg);
				vkF22g9bTi(taskStepMoveFork);
			}
		}
		if (PerceptionWhileLifting)
		{
			float num6 = (float)Math.Sin(num4) * PerceptionTheoriticalDistance;
			TaskStepDetectRackWhileLifting taskStepDetectRackWhileLifting = new TaskStepDetectRackWhileLifting(num3, num6, ULL2yZ3Da6().Z);
			vkF22g9bTi(taskStepDetectRackWhileLifting);
			if (AdjustMask.Contains("Z"))
			{
				TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
				taskStepMoveFork2.wFyDNFjCo5(taskStepDetectRackWhileLifting.ONLorOpbTX);
				vkF22g9bTi(taskStepMoveFork2);
			}
			else
			{
				vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			}
		}
		else
		{
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		}
		if ((double)ULL2yZ3Da6().P != num4)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
		}
		if (PerceptionForRack && (double)ULL2yZ3Da6().OutZ > 0.2)
		{
			vkF22g9bTi(new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2)
			{
				CutDistance = CutDistance
			});
			vkF22g9bTi(new TaskStepMoveForkUsingDetectRack("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
		}
		else
		{
			vkF22g9bTi(new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2)
			{
				CutDistance = CutDistance
			});
			vkF22g9bTi(new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void u3M65iKrWu(Path P_0, IDictionary<string, string> P_1)
	{
		List<ISegment> list = P_0.GetSegments().Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		})
			.ToList();
		double num = list.Sum([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item.Length;
		});
		Path path = P_0;
		if (Predefine.MoseQkpfFD().StartDistanceForPushing > num)
		{
			double num2;
			Path path2 = TaskBase.uKE2XVNGBH(P_0, num, 0.0, out num2);
			vkF22g9bTi(new TaskStepMove(path2, oODdJQAmG2np1Pp7FaA.None));
			double length = Predefine.MoseQkpfFD().StartDistanceForPushing - num;
			Point end = path2.GetSegments().Last().End;
			Radian radian = path2.GetSegments().Last().EndDirection + (Path.Forward ? 0.0 : Math.PI);
			Point point = end + new Vector(length, radian);
			List<ISegment> list2 = new List<ISegment>();
			list2.Add(new LineSegment(end, point));
			Path path3 = new Path(forward: true, list2);
			list.Add(new LineSegment(point, end));
			list.Reverse();
			path = new Path(forward: false, list);
			XNPVQTDWy54().Add(path3);
			vkF22g9bTi(new TaskStepMove(path3, oODdJQAmG2np1Pp7FaA.None));
			vkF22g9bTi(new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
		}
		else
		{
			double num3;
			Path path4 = TaskBase.uKE2XVNGBH(P_0, Predefine.MoseQkpfFD().StartDistanceForPushing, 0.0, out num3);
			vkF22g9bTi(new TaskStepEnterOfReach(path4, oODdJQAmG2np1Pp7FaA.None, ULL2yZ3Da6().X, 0.0, Predefine.NH9eMEIqNh().DefaultLiftZ, 0.0));
		}
		if (PerceptionWhileLifting || Perception)
		{
			NBN6k2j0Zl(P_0, out var _, out var _, out var num5, out var num6, out var num7, out var _);
			vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, ULL2yZ3Da6().Y, num5, 0.0));
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, num7));
			if (Perception)
			{
				TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0.0)
				{
					Breakdown = true,
					PalletTypeID = PalletTypeID
				};
				vkF22g9bTi(taskStepDetectForPut);
				if (AdjustMask.Contains("Y"))
				{
					TaskStepMoveFork2 taskStepMoveFork = new TaskStepMoveFork2("Y");
					taskStepMoveFork.wFyDNFjCo5(taskStepDetectForPut.OthW9I6ilg);
					vkF22g9bTi(taskStepMoveFork);
				}
			}
			if (PerceptionWhileLifting)
			{
				float num9 = (float)Math.Sin(num7) * PerceptionTheoriticalDistance;
				TaskStepDetectRackWhileLifting taskStepDetectRackWhileLifting = new TaskStepDetectRackWhileLifting(num6, num9, ULL2yZ3Da6().Z);
				vkF22g9bTi(taskStepDetectRackWhileLifting);
				if (AdjustMask.Contains("Z"))
				{
					TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
					taskStepMoveFork2.wFyDNFjCo5(taskStepDetectRackWhileLifting.ONLorOpbTX);
					vkF22g9bTi(taskStepMoveFork2);
				}
				else
				{
					vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
				}
			}
			else
			{
				vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			}
			if ((double)ULL2yZ3Da6().P != num7)
			{
				vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			}
		}
		else
		{
			vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0));
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
		}
		vkF22g9bTi(new TaskStepMove(path, (oODdJQAmG2np1Pp7FaA)2)
		{
			CutDistance = CutDistance
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskPutOfReach";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (UnloadingCheck && switchSencer.ForkConstricted == true)
		{
			P_0 = "请将货物放下完成任务";
			return false;
		}
		if (App.AGV.kpDb49tlZJ().LiftHeight < Predefine.NH9eMEIqNh().DefaultLiftZ)
		{
			P_0 = $"请将货叉高度调整到{Predefine.NH9eMEIqNh().DefaultLiftZ}米以上";
			return false;
		}
		if (App.AGV.kpDb49tlZJ().LiftHeight > Predefine.NH9eMEIqNh().DefaultLiftZ + 0.3)
		{
			P_0 = $"请将货叉高度调整到{Predefine.NH9eMEIqNh().DefaultLiftZ + 0.3}米以下";
			return false;
		}
		if (Math.Abs(App.AGV.kpDb49tlZJ().LiftX) > 0.2)
		{
			P_0 = "请将货叉回收至内部";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
