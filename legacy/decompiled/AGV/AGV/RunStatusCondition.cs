using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml;
using AGV.Breakdowns;
using AGV.Paths;
using AGV.RunStatus;
using AGV.Sensor;
using AGV.Task;
using AGV.Task.TaskStep;
using CNvCa3ArEnhwQJJgia9;
using FqjEL4trGdXtWx5Wo3H;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using qTUR0vAZBCpqMbKDM97;

namespace AGV;

internal abstract class RunStatusCondition : IPostureRegionConfigItem
{
	private List<RunStatusType> r6PRGQoC5Y;

	private float? uh3RvvcycC;

	private float? rjGRM0xDIM;

	private float? t3qRsATFHG;

	private float? GNjR1VJnrV;

	private float? gC5REhm56O;

	private float? afoRCqY2Yb;

	private float? xWZRuAxUO6;

	private float? BkMRcjWvlx;

	private float? JJQRKctfIR;

	private float? zEuRVQ2uUC;

	private float? KeeRSEj9V6;

	private float? gssRFH9duu;

	private float? i6mRnYykKo;

	private float? kQIR77LHGE;

	private bool? Y5DRZopOTs;

	private bool? zMhRdyiUGa;

	private string NGZRIwyAjq;

	private string d1ZRzVExxQ;

	private bool? ljneTYLFwS;

	private bool? qy6eU5FrGl;

	private bool? vcneAgbZ63;

	private bool? r8oe8ksMeh;

	private bool? MayeiQV1JU;

	private bool? MLIetxU86B;

	private bool? XMweNUSm4b;

	private bool? Y0NeRJhvBS;

	private bool? kFVeeM5KLF;

	private bool? O7Qeb17l3w;

	private static readonly Regex H7EeHF94RB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private SwitchSencer G80RmsTCbj()
	{
		return AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().Single();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RunStatusCondition()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		r6PRGQoC5Y = new List<RunStatusType>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool nPDRw8athA(RunStatusCondition P_0)
	{
		return P_0.hw8RyfVmGn(App.AGV.kpDb49tlZJ(), App.AGV.MotionControl, App.AGV.KNRbkBLh4g());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool hw8RyfVmGn(IAGVParameter P_0, WK16wAt0psfo4gNrXWF P_1, IRunStatus P_2)
	{
		if (FalRPhMhfM(P_0) && AlTRoWiMov(P_0) && sb0RXwKZSW(P_2) && kkcR4pcnsc(P_1) && U9RRWfPG48(P_1, P_2) && xTKRYQVKTV(P_1, P_2) && x5fRgiw7kH() && rVtRfHUTbR() && CYVRDybAGi(P_0) && aSeR2Inhrp() && ldZR9BT0ti() && r2wRLUvxnd(P_0) && XGHR6tBOeY(P_0) && VflR0vS9YK(P_0) && cIyRxrhiI4(P_0) && G2IRJl140Y() && c1sR5aPX9s() && vsRRlkMY1N() && y8ZRq8jlof() && XifRkoAUSJ() && blHR3deT91() && FvvROMVHPH() && tvvRrVl90i() && epmRh3QSYs(P_1))
		{
			return SpeciaFulfill(P_0, P_1, P_2);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool blHR3deT91()
	{
		if (!kFVeeM5KLF.HasValue)
		{
			return true;
		}
		if (!((App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx()) is TaskBase taskBase))
		{
			return false;
		}
		if (taskBase.pZ12SxJGeN is TaskStepMove)
		{
			if ((taskBase.pZ12SxJGeN as TaskStepMove).FunctionOfMove == (oODdJQAmG2np1Pp7FaA)1)
			{
				return kFVeeM5KLF.Value;
			}
			return false;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool FvvROMVHPH()
	{
		if (!O7Qeb17l3w.HasValue)
		{
			return true;
		}
		if (!((App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx()) is TaskBase taskBase))
		{
			return false;
		}
		if (taskBase.pZ12SxJGeN is TaskStepMove)
		{
			if ((taskBase.pZ12SxJGeN as TaskStepMove).FunctionOfMove == (oODdJQAmG2np1Pp7FaA)2)
			{
				return O7Qeb17l3w.Value;
			}
			return false;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool XifRkoAUSJ()
	{
		if (MLIetxU86B.HasValue)
		{
			return MLIetxU86B.Value == G80RmsTCbj().ForkConstricted;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool y8ZRq8jlof()
	{
		if (MayeiQV1JU.HasValue)
		{
			return MayeiQV1JU.Value == G80RmsTCbj().ManualMode;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool vsRRlkMY1N()
	{
		IBatteryManager batteryManager = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().FirstOrDefault();
		if (batteryManager == null)
		{
			return false;
		}
		if (r8oe8ksMeh.HasValue)
		{
			return r8oe8ksMeh.Value == batteryManager.IsLow;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool c1sR5aPX9s()
	{
		if (!qy6eU5FrGl.HasValue)
		{
			return true;
		}
		if (qy6eU5FrGl.Value != LaserHelper.ja882Xf9FN())
		{
			return RearLaserSetting.lm9tPgP0I2() == 0;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool G2IRJl140Y()
	{
		if (!ljneTYLFwS.HasValue)
		{
			return true;
		}
		return BreakdownManager.LalQzPqFBI().cx3GAKdZaV().Any([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
		{
			return item.Emergency > Emergency.Warning;
		}) == ljneTYLFwS.Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool aSeR2Inhrp()
	{
		string strA = DateTime.Now.ToString("HH:mm:ss");
		if (!string.IsNullOrEmpty(NGZRIwyAjq) && string.Compare(strA, NGZRIwyAjq) < 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(d1ZRzVExxQ) && string.Compare(strA, d1ZRzVExxQ) > 0)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual bool SpeciaFulfill(IAGVParameter P_0, WK16wAt0psfo4gNrXWF P_1, IRunStatus P_2)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool FalRPhMhfM(IAGVParameter P_0)
	{
		if (Predefine.AGVType != AGVType.Carry)
		{
			return true;
		}
		if (zMhRdyiUGa.HasValue)
		{
			return zMhRdyiUGa.Value == P_0.ArmButtom;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool ldZR9BT0ti()
	{
		if (vcneAgbZ63.HasValue)
		{
			return vcneAgbZ63.Value == G80RmsTCbj().Stop;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool sb0RXwKZSW(IRunStatus P_0)
	{
		if (r6PRGQoC5Y.Count != 0)
		{
			return r6PRGQoC5Y.Contains(P_0.RunStatusType);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool XGHR6tBOeY(IAGVParameter P_0)
	{
		if (rjGRM0xDIM.HasValue)
		{
			return Math.Abs(P_0.Velocity) >= (double)rjGRM0xDIM.Value;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool r2wRLUvxnd(IAGVParameter P_0)
	{
		if (uh3RvvcycC.HasValue)
		{
			return Math.Abs(P_0.Velocity) <= (double)uh3RvvcycC.Value;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool cIyRxrhiI4(IAGVParameter P_0)
	{
		if (GNjR1VJnrV.HasValue)
		{
			return P_0.SteeringAngle >= (double)GNjR1VJnrV.Value;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool VflR0vS9YK(IAGVParameter P_0)
	{
		if (t3qRsATFHG.HasValue)
		{
			return P_0.SteeringAngle <= (double)t3qRsATFHG.Value;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool tvvRrVl90i()
	{
		if (!XMweNUSm4b.HasValue)
		{
			return true;
		}
		return XMweNUSm4b.Value == (LaserHelper.xDt8x41b1j() || G80RmsTCbj().ForceMove);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool AlTRoWiMov(IAGVParameter P_0)
	{
		if (Predefine.AGVType == AGVType.Reach)
		{
			if (xWZRuAxUO6.HasValue && Math.Abs(P_0.LiftX) > (double)xWZRuAxUO6.Value)
			{
				return false;
			}
			if (BkMRcjWvlx.HasValue && Math.Abs(P_0.LiftX) < (double)BkMRcjWvlx.Value)
			{
				return false;
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool CYVRDybAGi(IAGVParameter P_0)
	{
		if (Predefine.AGVType == AGVType.Carry || Predefine.AGVType == AGVType.Storage)
		{
			return true;
		}
		if (!gC5REhm56O.HasValue || !afoRCqY2Yb.HasValue)
		{
			return true;
		}
		if (P_0.LiftHeight >= (double?)afoRCqY2Yb)
		{
			return P_0.LiftHeight <= (double?)gC5REhm56O;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool kkcR4pcnsc(WK16wAt0psfo4gNrXWF P_0)
	{
		Path path = P_0.Path;
		if (!Y5DRZopOTs.HasValue)
		{
			return true;
		}
		if (path == null)
		{
			return false;
		}
		return Y5DRZopOTs.Value == path.Forward;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool epmRh3QSYs(WK16wAt0psfo4gNrXWF P_0)
	{
		if (!Y0NeRJhvBS.HasValue)
		{
			return true;
		}
		return P_0.KFBVQYww5A2() != Y0NeRJhvBS.Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool U9RRWfPG48(WK16wAt0psfo4gNrXWF P_0, IRunStatus P_1)
	{
		if (!JJQRKctfIR.HasValue)
		{
			return true;
		}
		if (P_1 is AutoStatus && (P_1 as AutoStatus).Task is TaskGetOfCounterBalanced)
		{
			if (P_0.Path == null)
			{
				return false;
			}
			return P_0.PZXVQrqcJZT() < (double?)JJQRKctfIR;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool xTKRYQVKTV(WK16wAt0psfo4gNrXWF P_0, IRunStatus P_1)
	{
		if (!zEuRVQ2uUC.HasValue)
		{
			return true;
		}
		if (P_1 is AutoStatus && (P_1 as AutoStatus).Task is TaskGetOfCounterBalanced)
		{
			if (P_0.Path == null)
			{
				return false;
			}
			return P_0.PZXVQrqcJZT() > (double?)zEuRVQ2uUC;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool x5fRgiw7kH()
	{
		if (!KeeRSEj9V6.HasValue)
		{
			return true;
		}
		if (!gssRFH9duu.HasValue)
		{
			return true;
		}
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx();
		if (z3BhX8A7cWWMh32cd5Y == null || (z3BhX8A7cWWMh32cd5Y as TaskBase).adU2GG0Fps())
		{
			return false;
		}
		if (z3BhX8A7cWWMh32cd5Y is OJ7UTQAdFESyZ2y2uSi oJ7UTQAdFESyZ2y2uSi)
		{
			double num = oJ7UTQAdFESyZ2y2uSi.Path.GetSegments().Last().End.DistanceFrom(App.AGV.PostureAnalyser.ArmPosture.GetPosition());
			if (num < (double?)KeeRSEj9V6)
			{
				return num > (double?)gssRFH9duu;
			}
			return false;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool rVtRfHUTbR()
	{
		if (!i6mRnYykKo.HasValue)
		{
			return true;
		}
		if (!kQIR77LHGE.HasValue)
		{
			return true;
		}
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx();
		if (z3BhX8A7cWWMh32cd5Y == null || (z3BhX8A7cWWMh32cd5Y as TaskBase).adU2GG0Fps())
		{
			return false;
		}
		if (z3BhX8A7cWWMh32cd5Y is RPS6O8A05jVsRMYT6q3 rPS6O8A05jVsRMYT6q)
		{
			if (rPS6O8A05jVsRMYT6q.UdQVQLcbaCb() < (double?)i6mRnYykKo)
			{
				return rPS6O8A05jVsRMYT6q.UdQVQLcbaCb() > (double?)kQIR77LHGE;
			}
			return false;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Load(XmlElement P_0)
	{
		zMhRdyiUGa = this.GetBooleanOrNullFromSubElements(P_0, "货叉在下");
		Y5DRZopOTs = this.GetBooleanOrNullFromSubElements(P_0, "向前行驶");
		vcneAgbZ63 = this.GetBooleanOrNullFromSubElements(P_0, "紧急停止");
		ljneTYLFwS = this.GetBooleanOrNullFromSubElements(P_0, "异常");
		qy6eU5FrGl = this.GetBooleanOrNullFromSubElements(P_0, "近距激光");
		r8oe8ksMeh = this.GetBooleanOrNullFromSubElements(P_0, "低电量");
		MayeiQV1JU = this.GetBooleanOrNullFromSubElements(P_0, "手动");
		MLIetxU86B = this.GetBooleanOrNullFromSubElements(P_0, "有货");
		XMweNUSm4b = this.GetBooleanOrNullFromSubElements(P_0, "屏蔽激光");
		Y0NeRJhvBS = this.GetBooleanOrNullFromSubElements(P_0, "货叉运动");
		kFVeeM5KLF = this.GetBooleanOrNullFromSubElements(P_0, "取货");
		O7Qeb17l3w = this.GetBooleanOrNullFromSubElements(P_0, "放货");
		Y60RasDGRq(P_0, "速度范围", out uh3RvvcycC, out rjGRM0xDIM);
		Y60RasDGRq(P_0, "舵角范围", out t3qRsATFHG, out GNjR1VJnrV);
		Y60RasDGRq(P_0, "剩余距离", out JJQRKctfIR, out zEuRVQ2uUC);
		Y60RasDGRq(P_0, "终点距离", out KeeRSEj9V6, out gssRFH9duu);
		Y60RasDGRq(P_0, "起点距离", out i6mRnYykKo, out kQIR77LHGE);
		Y60RasDGRq(P_0, "货叉高度范围", out gC5REhm56O, out afoRCqY2Yb);
		Y60RasDGRq(P_0, "货叉深度范围", out xWZRuAxUO6, out BkMRcjWvlx);
		lm0Rpdsxoj(P_0, "时间范围", out d1ZRzVExxQ, out NGZRIwyAjq);
		foreach (string stringsFromSubString in this.GetStringsFromSubStrings(P_0, "运行状态"))
		{
			RunStatusType item = (RunStatusType)Enum.Parse(typeof(RunStatusType), stringsFromSubString);
			r6PRGQoC5Y.Add(item);
		}
		LoadSpecial(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void Y60RasDGRq(XmlElement P_0, string P_1, out float? P_2, out float? P_3)
	{
		XmlNodeList elementsByTagName = P_0.GetElementsByTagName(P_1);
		if (elementsByTagName.Count > 0)
		{
			string[] array = elementsByTagName[0].InnerText.Split(new char[1] { ',' });
			if (array.Length != 2)
			{
				throw new FormatException(P_1);
			}
			P_3 = float.Parse(array[0]);
			P_2 = float.Parse(array[1]);
		}
		else
		{
			P_3 = null;
			P_2 = null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lm0Rpdsxoj(XmlElement P_0, string P_1, out string P_2, out string P_3)
	{
		XmlNodeList elementsByTagName = P_0.GetElementsByTagName(P_1);
		if (elementsByTagName.Count > 0)
		{
			string[] array = elementsByTagName[0].InnerText.Split(new char[1] { ',' });
			if (array.Length != 2 || !H7EeHF94RB.IsMatch(array[0]) || !H7EeHF94RB.IsMatch(array[1]))
			{
				throw new FormatException(P_1);
			}
			P_3 = array[0];
			P_2 = array[1];
		}
		else
		{
			P_3 = null;
			P_2 = null;
		}
	}

	protected abstract void LoadSpecial(XmlElement P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RunStatusCondition()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		H7EeHF94RB = new Regex("^\\d{2}:\\d{2}:\\d{2}$", RegexOptions.Compiled);
	}
}
