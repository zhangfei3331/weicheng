using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Geometry;
using AGV.Paths;
using AGV.Sensor;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Reach, TaskType.Loading)]
internal class TaskGetOfReach : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path kJLXYiK2rA;

	[CompilerGenerated]
	private IList<Path> xrdXg83aRO;

	private TaskStepDetectForGet XSQXfSUDGs;

	private TaskStepAdjustFork iO0XaL7QLv;

	[CompilerGenerated]
	private bool I58XpkJQqO;

	[CompilerGenerated]
	private bool rc7XmGEa1U;

	private bool QbpXQ03cNq;

	private bool aRVXGlQXuk;

	private Posture cA9XvL39js;

	private Posture m8IXM0gEDG;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return kJLXYiK2rA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			kJLXYiK2rA = path;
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

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("ParkWhileMovingFork", _0020: false);
		}
	}

	public bool EfficientMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("EfficientMode", _0020: false);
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

	public bool Perception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Perception", _0020: false);
		}
	}

	public bool PerceptionWhileLifting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return I58XpkJQqO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			I58XpkJQqO = i58XpkJQqO;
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

	public bool AdjustFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rc7XmGEa1U;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rc7XmGEa1U = flag;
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

	public double StopLengthForGet
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForGet", (float)Predefine.KxHeEslDxB().StopLengthForGet);
		}
	}

	public bool SkipPerception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("SkipPerception", _0020: false);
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

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfGet);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return xrdXg83aRO;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void zHoXwp8Fk1(IList<Path> P_0)
	{
		xrdXg83aRO = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool SyfXlXk12e()
	{
		return Y9O2fELnNY().mcuJgMavr8("PerceptionWhileLifting", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public bool kGrX98hUMd()
	{
		return Y9O2fELnNY().mcuJgMavr8("AdjustFork", _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void qNZXNfDbM2(Path P_0, out Path P_1, out double P_2, out double P_3, out double P_4, out double P_5)
	{
		P_1 = TaskBase.uKE2XVNGBH(P_0, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out var num);
		P_2 = Predefine.NH9eMEIqNh().LiftReachDistance - num;
		if (P_2 < 0.0)
		{
			P_2 = 0.0;
		}
		if (PerceptionHeight < 0f)
		{
			if (PerceptionWhileLifting)
			{
				P_3 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().HeightAbovePallet;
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
			if (double.IsNaN(Predefine.NH9eMEIqNh().MaxLiftP) || Predefine.NH9eMEIqNh().MaxLiftP <= 0.0)
			{
				throw new ArgumentException("Perception height is larger than MaxLiftZ");
			}
			if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ + Predefine.NH9eMEIqNh().MaxLiftP * (double)PerceptionTheoriticalDistance + 0.03)
			{
				throw new ArgumentException("Perception height is much larger than MaxLiftZ, the perception height is" + ULL2yZ3Da6().Z + "+" + (PerceptionWhileLifting ? Predefine.KxHeEslDxB().HeightAbovePallet : Predefine.KxHeEslDxB().PalletHeightDifference) + "=" + P_3);
			}
		}
		P_5 = 0.0;
		P_4 = ULL2yZ3Da6().Z;
		if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			P_5 = Predefine.NH9eMEIqNh().MaxLiftP;
			QbpXQ03cNq = true;
		}
		else if (!float.IsNaN(PerceptionPitch))
		{
			P_5 = PerceptionPitch;
		}
		P_3 -= Math.Sin(P_5) * (double)PerceptionTheoriticalDistance;
		P_4 -= Math.Sin(P_5) * (double)PerceptionTheoriticalDistance;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zM8XROAaBo()
	{
		if ((double)ULL2yZ3Da6().OutZ <= (double)ULL2yZ3Da6().Z + 0.05)
		{
			throw new ArgumentException("入叉高度(Z)+0.05m要小于出叉高度(OutZ)");
		}
		if (!float.IsNaN(ULL2yZ3Da6().P) && ULL2yZ3Da6().P != 0f)
		{
			throw new ArgumentException("P should be NaN or 0");
		}
		if ((double)ULL2yZ3Da6().Z > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			throw new ArgumentException("Z is larger than MaxLiftZ");
		}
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
		if (flag && (double)ULL2yZ3Da6().OutZ < Predefine.NH9eMEIqNh().DefaultLiftZ)
		{
			aRVXGlQXuk = true;
		}
		else if ((double)ULL2yZ3Da6().OutZ < Predefine.NH9eMEIqNh().DefaultLiftZ)
		{
			ULL2yZ3Da6().OutZ = (float)Predefine.NH9eMEIqNh().DefaultLiftZ;
		}
		ULL2yZ3Da6().P = 0f;
		if (float.IsNaN(ULL2yZ3Da6().OutP))
		{
			ULL2yZ3Da6().OutP = 0f;
		}
		PerceptionWhileLifting = SyfXlXk12e();
		AdjustFork = kGrX98hUMd();
		if (PerceptionWhileLifting && (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().HeightAbovePallet > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			PerceptionWhileLifting = false;
			AdjustFork = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskGetOfReach(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		zHoXwp8Fk1(new List<Path> { P_1 });
		P_1 = nCT2BF69Mf(P_1);
		psY2wvFcLQ();
		zM8XROAaBo();
		if (PerceptionWhileLifting)
		{
			qNZXNfDbM2(P_1, out var path, out var num, out var num2, out var num3, out var num4);
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, num4));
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
			TaskStepDetectPelletPositionWhileLifting taskStepDetectPelletPositionWhileLifting = new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0, num3, num4);
			vkF22g9bTi(taskStepDetectPelletPositionWhileLifting);
			if (AdjustMask.Contains("Y"))
			{
				TaskStepMoveFork2 taskStepMoveFork = new TaskStepMoveFork2("Y");
				taskStepMoveFork.wFyDNFjCo5(taskStepDetectPelletPositionWhileLifting.NcGoTv2MB1);
				vkF22g9bTi(taskStepMoveFork);
			}
			if (AdjustMask.Contains("Z"))
			{
				TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
				taskStepMoveFork2.wFyDNFjCo5(taskStepDetectPelletPositionWhileLifting.yPhrzTlp12);
				vkF22g9bTi(taskStepMoveFork2);
			}
			else
			{
				vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			}
			if (num4 != (double)ULL2yZ3Da6().P)
			{
				vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			}
			fZtXjh75sB(P_1);
		}
		else if (AdaptiveMode)
		{
			if (!SkipPerception)
			{
				qNZXNfDbM2(P_1, out var path2, out var num5, out var num6, out var _, out var num8);
				vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, num8));
				if (ParkWhileMovingFork)
				{
					TaskStepMoveForkWithMove taskStepMoveForkWithMove2 = new TaskStepMoveForkWithMove(path2, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num6, 0.0);
					taskStepMoveForkWithMove2.uIJW3FHeeJ(true);
					vkF22g9bTi(taskStepMoveForkWithMove2);
				}
				else
				{
					vkF22g9bTi(new TaskStepMoveForkBeforeStop(path2, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num6, 0.0)
					{
						FinishDistance = num5
					});
				}
				TaskStepDetectWithMoveAndFork taskStepDetectWithMoveAndFork = new TaskStepDetectWithMoveAndFork(P_1, path2, "Z", 0.0, 0.0, num6, 0.0)
				{
					PalletTypeID = PalletTypeID,
					FinishDistance = num5,
					HeightAdaptiveMode = false
				};
				taskStepDetectWithMoveAndFork.k1BhMnLump(F0rXHMygCH);
				vkF22g9bTi(taskStepDetectWithMoveAndFork);
				if (num8 != (double)ULL2yZ3Da6().P)
				{
					vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
				}
			}
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			if (Predefine.NH9eMEIqNh().LastLengthForTraveling > 0.0)
			{
				Path path3 = Path.CutLastLineOfBackwardPath(P_1, Predefine.NH9eMEIqNh().LastLengthForTraveling);
				float num9 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
				TaskStepMove taskStepMove = new TaskStepMove(path3, oODdJQAmG2np1Pp7FaA.None);
				taskStepMove.AdaptiveMode = true;
				taskStepMove.dHsYkGjbGv(0f - (float)Predefine.NH9eMEIqNh().LastLengthForTraveling - num9 + (float)Predefine.MoseQkpfFD().LoadingOffset);
				taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
				TaskStepMove taskStepMove2 = taskStepMove;
				vkF22g9bTi(taskStepMove2);
				vkF22g9bTi(new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0));
				TaskStepMove taskStepMove3 = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1);
				taskStepMove3.dHsYkGjbGv(0f - num9 + (float)Predefine.MoseQkpfFD().LoadingOffset);
				taskStepMove3.AdaptiveMode = true;
				taskStepMove3.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
				vkF22g9bTi(taskStepMove3);
			}
			else
			{
				float num10 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
				TaskStepMove taskStepMove4 = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1);
				taskStepMove4.dHsYkGjbGv(0f - num10 + (float)Predefine.MoseQkpfFD().LoadingOffset);
				taskStepMove4.AdaptiveMode = true;
				taskStepMove4.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
				vkF22g9bTi(taskStepMove4);
				TaskStepMoveFork taskStepMoveFork3 = new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0);
				taskStepMoveFork3.LoadingCheck = LoadingCheck;
				taskStepMoveFork3.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
				taskStepMoveFork3.kPWgQV59dg(_0020: true);
				vkF22g9bTi(taskStepMoveFork3);
			}
			if (AdjustFork)
			{
				TaskStepMoveFork2 taskStepMoveFork4 = new TaskStepMoveFork2("Y");
				taskStepMoveFork4.wFyDNFjCo5(fOjXbXMRos);
				vkF22g9bTi(taskStepMoveFork4);
			}
		}
		else if (Perception || AdjustFork)
		{
			qNZXNfDbM2(P_1, out var path4, out var num11, out var num12, out var _, out var num14);
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, num14));
			if (ParkWhileMovingFork)
			{
				TaskStepMoveForkWithMove taskStepMoveForkWithMove3 = new TaskStepMoveForkWithMove(path4, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num12, 0.0);
				taskStepMoveForkWithMove3.uIJW3FHeeJ(true);
				vkF22g9bTi(taskStepMoveForkWithMove3);
			}
			else
			{
				vkF22g9bTi(new TaskStepMoveForkBeforeStop(path4, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num12, 0.0)
				{
					FinishDistance = num11
				});
			}
			vkF22g9bTi(XSQXfSUDGs = new TaskStepDetectForGet(PathExtensions.fNVtrjefDB(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0)
			{
				PalletTypeID = PalletTypeID
			});
			if (AdjustFork || AdjustMask.Contains("Y"))
			{
				vkF22g9bTi(iO0XaL7QLv = new TaskStepAdjustFork("Y"));
				XSQXfSUDGs.k1BhMnLump(x1eXek3voH);
			}
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			if (num14 != (double)ULL2yZ3Da6().P)
			{
				vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			}
			fZtXjh75sB(P_1);
		}
		else if (ParkWhileMovingFork)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0));
			vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1)
			{
				CutDistance = CutDistance
			});
			TaskStepMoveFork taskStepMoveFork5 = new TaskStepMoveFork("X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0);
			taskStepMoveFork5.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			taskStepMoveFork5.kPWgQV59dg(_0020: true);
			vkF22g9bTi(taskStepMoveFork5);
		}
		else if (EfficientMode || Predefine.NH9eMEIqNh().LastLengthForTraveling <= 0.0)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			TaskStepEnterOfReach taskStepEnterOfReach = new TaskStepEnterOfReach(Path, (oODdJQAmG2np1Pp7FaA)1, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0);
			taskStepEnterOfReach.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			taskStepEnterOfReach.LoadingCheck = LoadingCheck;
			TaskStepEnterOfReach taskStepEnterOfReach2 = taskStepEnterOfReach;
			taskStepEnterOfReach2.fRKDg9L5n8().CutDistance = CutDistance;
			vkF22g9bTi(taskStepEnterOfReach2);
		}
		else
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().P));
			TaskStepEnterOfReach taskStepEnterOfReach3 = new TaskStepEnterOfReach(Path.CutLastLineOfBackwardPath(P_1, Predefine.NH9eMEIqNh().LastLengthForTraveling), (oODdJQAmG2np1Pp7FaA)1, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0);
			taskStepEnterOfReach3.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			taskStepEnterOfReach3.JV7DEwuUQY(Math.Max(0.0, Predefine.NH9eMEIqNh().LiftXStartDistance - Predefine.NH9eMEIqNh().LastLengthForTraveling));
			TaskStepEnterOfReach taskStepEnterOfReach4 = taskStepEnterOfReach3;
			taskStepEnterOfReach4.TaskStepMoveFork2.kPWgQV59dg(_0020: true);
			taskStepEnterOfReach4.fRKDg9L5n8().CutDistance = CutDistance;
			vkF22g9bTi(taskStepEnterOfReach4);
			TaskStepMove taskStepMove5 = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1)
			{
				CutDistance = CutDistance
			};
			vkF22g9bTi(taskStepMove5);
		}
		TaskStepMoveFork taskStepMoveFork6 = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
		taskStepMoveFork6.LoadingCheck = LoadingCheck;
		taskStepMoveFork6.blBgKgfSyI(_0020: true);
		vkF22g9bTi(taskStepMoveFork6);
		if (QbpXQ03cNq)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, Predefine.NH9eMEIqNh().MaxLiftP));
		}
		else if (ULL2yZ3Da6().OutP != ULL2yZ3Da6().P)
		{
			vkF22g9bTi(new TaskStepMoveFork("P", 0.0, 0.0, 0.0, ULL2yZ3Da6().OutP));
		}
		if (aRVXGlQXuk)
		{
			List<ISegment> list = P_1.GetSegments().Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
			{
				return item is LineSegment;
			})
				.ToList();
			list.Sum([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
			{
				return item.Length;
			});
			Point point = default(Point);
			Point point2 = default(Point);
			double num15 = Predefine.MoseQkpfFD().StartDistanceForPushing;
			List<ISegment> list2 = new List<ISegment>();
			for (int num16 = 0; num16 < list.Count(); num16++)
			{
				if (num15 <= list[num16].Length)
				{
					point = list[num16].End;
					Radian radian = list[num16].EndDirection + (P_1.Forward ? 0.0 : Math.PI);
					point2 = point + new Vector(num15, radian);
					list2.Add(new LineSegment(point, point2));
					num15 = 0.0;
					break;
				}
				num15 -= list[num16].Length;
				list2.Add(new LineSegment(list[num16].End, list[num16].Start));
			}
			if (num15 > 0.0)
			{
				point = list.Last().Start;
				point2 = point + new Vector(num15, list.Last().EndDirection + (P_1.Forward ? 0.0 : Math.PI));
				list2.Add(new LineSegment(point, point2));
			}
			vkF22g9bTi(new TaskStepMove(new Path(forward: true, list2), oODdJQAmG2np1Pp7FaA.None));
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, Predefine.NH9eMEIqNh().DefaultLiftZ, 0.0));
			vkF22g9bTi(new TaskStepMoveFork("X", Predefine.NH9eMEIqNh().DefaultLiftX, 0.0, 0.0, 0.0));
			if (num15 > 0.0)
			{
				Path path5 = new Path(forward: false, new List<ISegment>
				{
					new LineSegment(point2, point)
				});
				XNPVQTDWy54().Add(path5);
				vkF22g9bTi(new TaskStepMove(path5, oODdJQAmG2np1Pp7FaA.None));
			}
		}
		else if (!DoNotRecoverFork)
		{
			vkF22g9bTi(new TaskStepMoveFork("X", Predefine.NH9eMEIqNh().DefaultLiftX, 0.0, 0.0, 0.0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void x1eXek3voH(object P_0, EventArgs P_1)
	{
		Posture posture = XSQXfSUDGs.N2PWgW2GIF();
		if (TaskBase.U4yPe6NiYr.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(yErVQzwu9ji());
			stringBuilder.Append(":");
			stringBuilder.Append("Adjust Fork,");
			stringBuilder.Append(posture.ToString());
			TaskBase.U4yPe6NiYr.Info(stringBuilder.ToString());
		}
		iO0XaL7QLv.Y = posture.Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double fOjXbXMRos()
	{
		Transform2D transform2D = new Transform2D(App.AGV.kpDb49tlZJ().Odometer);
		Transform2D transform2D2 = new Transform2D(cA9XvL39js);
		Transform2D transform2D3 = new Transform2D(m8IXM0gEDG);
		Transform2D transform2D4 = transform2D.Inverse() * transform2D2 * transform2D3;
		if (TaskBase.U4yPe6NiYr.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("T_odo_end:");
			stringBuilder.Append(transform2D.ToString());
			stringBuilder.Append(" T_odo_detect:");
			stringBuilder.Append(transform2D2.ToString());
			stringBuilder.Append(" T_detect_pallet:");
			stringBuilder.Append(transform2D3.ToString());
			stringBuilder.Append(" T_end_pallet,");
			stringBuilder.Append(transform2D4.ToString());
			TaskBase.U4yPe6NiYr.Info(stringBuilder.ToString());
		}
		return transform2D4.y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F0rXHMygCH(object P_0, EventArgs P_1)
	{
		cA9XvL39js = App.AGV.kpDb49tlZJ().Odometer;
		m8IXM0gEDG = App.AGV.kpDb49tlZJ().PalletPosture;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskGetOfReach";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fZtXjh75sB(Path P_0)
	{
		if (Predefine.NH9eMEIqNh().LastLengthForTraveling > 0.0)
		{
			TaskStepMoveForkWithMove taskStepMoveForkWithMove = new TaskStepMoveForkWithMove(Path.CutLastLineOfBackwardPath(P_0, Predefine.NH9eMEIqNh().LastLengthForTraveling), (oODdJQAmG2np1Pp7FaA)1, "X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0);
			taskStepMoveForkWithMove.TaskStepMoveFork.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			taskStepMoveForkWithMove.TaskStepMoveFork.kPWgQV59dg(_0020: true);
			taskStepMoveForkWithMove.qe1WbjIhkR().CutDistance = CutDistance;
			vkF22g9bTi(taskStepMoveForkWithMove);
			TaskStepMove taskStepMove = new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.CutDistance = CutDistance;
			vkF22g9bTi(taskStepMove);
		}
		else
		{
			TaskStepMoveForkWithMove taskStepMoveForkWithMove2 = new TaskStepMoveForkWithMove(P_0, (oODdJQAmG2np1Pp7FaA)1, "X", ULL2yZ3Da6().X, 0.0, 0.0, 0.0);
			taskStepMoveForkWithMove2.TaskStepMoveFork.LoadingCheck = LoadingCheck;
			taskStepMoveForkWithMove2.TaskStepMoveFork.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			taskStepMoveForkWithMove2.TaskStepMoveFork.kPWgQV59dg(_0020: true);
			taskStepMoveForkWithMove2.qe1WbjIhkR().CutDistance = CutDistance;
			vkF22g9bTi(taskStepMoveForkWithMove2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		if (LoadingCheck && !switchSencer.TouchGoods)
		{
			P_0 = "请将货物放置在货叉根部";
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
