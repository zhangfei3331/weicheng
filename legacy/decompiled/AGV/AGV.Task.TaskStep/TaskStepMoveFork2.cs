using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Breakdowns.Tester;
using AGV.MotionControl;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepMoveFork2 : TaskStepBase
{
	[CompilerGenerated]
	private bool qRoDeWu0s3;

	[CompilerGenerated]
	private bool wBxDbcpnh7;

	[CompilerGenerated]
	private bool UChDHVEOPU;

	[CompilerGenerated]
	private bool zmaDjlYsUn;

	[CompilerGenerated]
	private bool ouhDBigChl;

	[CompilerGenerated]
	private string KQkDwoPjPB;

	[CompilerGenerated]
	private float wjxDyC1aDx;

	private string ybwD3PpgAZ;

	private double JpfDOBwABf;

	[CompilerGenerated]
	private double JSWDkBtJou;

	private HydraulicPressureSensor XB4DqV6Ze2;

	private SwitchSencer q8jDltuMU8;

	[CompilerGenerated]
	private bool lCaD5mN76b;

	[CompilerGenerated]
	private Func<double> Fj4DJYFtHK;

	private int wBbD2IrNst;

	private ForkChannel SlWDPZ3LAX;

	private double DSlD9SEYtP;

	private double anqDXTxKIr;

	private int YJ0D6c9lye;

	private int B9YDLMR85j;

	public bool PreciseMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qRoDeWu0s3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qRoDeWu0s3 = flag;
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wBxDbcpnh7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wBxDbcpnh7 = flag;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UChDHVEOPU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UChDHVEOPU = uChDHVEOPU;
		}
	}

	public bool HeightCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zmaDjlYsUn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zmaDjlYsUn = flag;
		}
	}

	public float PressureThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wjxDyC1aDx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wjxDyC1aDx = num;
		}
	}

	public double VelocityLimitOfZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JSWDkBtJou;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal set
		{
			JSWDkBtJou = jSWDkBtJou;
		}
	}

	public bool CompletedZWhenDetached
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lCaD5mN76b;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			lCaD5mN76b = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool VB5oFpSUKN()
	{
		return ouhDBigChl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void kKGonaJkGl(bool P_0)
	{
		ouhDBigChl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string kndoZq9UNk()
	{
		return KQkDwoPjPB;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void XWdodhEbnP(string P_0)
	{
		KQkDwoPjPB = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMoveFork2(string P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		JSWDkBtJou = 0.6;
		base._002Ector();
		ybwD3PpgAZ = P_0.ToString();
		XB4DqV6Ze2 = AGV.Sensor.SencerManager.Manager.Devices.OfType<HydraulicPressureSensor>().FirstOrDefault();
		q8jDltuMU8 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		XWdodhEbnP("");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Func<double> cb9DtyRp3i()
	{
		return Fj4DJYFtHK;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void wFyDNFjCo5(Func<double> P_0)
	{
		Fj4DJYFtHK = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveFork2";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		if (VB5oFpSUKN())
		{
			Hb5hrWG8Mh(new OutputCode
			{
				OutputType = OutputType.MuteLoadError,
				IsEnabled = true
			});
		}
		double num = cb9DtyRp3i()();
		switch (ybwD3PpgAZ)
		{
		case "X":
			JpfDOBwABf = yGehDWkxFI(num);
			break;
		case "Y":
			JpfDOBwABf = C00h4nx7Rq(num);
			break;
		case "Z":
			JpfDOBwABf = zQqhhCojpk(num);
			break;
		case "C":
			JpfDOBwABf = jjRhYr04qn(num);
			break;
		case "P":
			JpfDOBwABf = bEMhW2vSGM(num);
			break;
		}
		YJ0D6c9lye = int.MaxValue;
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TaskStepMoveFork2:");
			stringBuilder.Append(ybwD3PpgAZ);
			stringBuilder.Append(",");
			stringBuilder.Append(JpfDOBwABf.ToString("F3"));
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		bool flag = false;
		if (kndoZq9UNk().Contains(ybwD3PpgAZ) && XB4DqV6Ze2 != null && XB4DqV6Ze2.Pressure > (double)PressureThreshold)
		{
			wBbD2IrNst++;
			if ((double)wBbD2IrNst > Predefine.NH9eMEIqNh().OverPressureCount)
			{
				App.AGV.MotionControl.JI7p2we77w();
				flag = true;
			}
		}
		if (!flag)
		{
			switch (ybwD3PpgAZ[0])
			{
			case 'X':
				flag = avgomDyN9x();
				break;
			case 'Y':
				flag = kLooQPldnp();
				break;
			case 'Z':
				flag = SNWoGryym5();
				break;
			case 'C':
				flag = NAAovdUx7h();
				break;
			case 'P':
				flag = enWoMYgiBS();
				break;
			}
		}
		if (flag)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (UnloadingCheck && UnloadingFailBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (LoadingCheck && LoadingNoneBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (LoadingCheck && LoadingCheckHorizontalTester.RuntimeTest())
		{
			return false;
		}
		if (LoadingCheck && WellLoadedTester.RuntimeTest())
		{
			return false;
		}
		if (HeightCheck && GoodsHeightBreakdownTester.RuntimeTest())
		{
			return false;
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled && Enumerable.Contains(ybwD3PpgAZ, 'Z'))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TaskStepMoveFork2:");
			stringBuilder.Append(ybwD3PpgAZ);
			stringBuilder.Append(",");
			stringBuilder.Append(JpfDOBwABf.ToString("F3"));
			stringBuilder.Append("=>");
			stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftHeight);
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
		App.AGV.MotionControl.JI7p2we77w();
		base.DKeVVasMPR8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool avgomDyN9x()
	{
		return klQosRnGKa(ForkChannel.X, JpfDOBwABf, Math.Min(App.AGV.MaxLiftVelocity, Predefine.NH9eMEIqNh().VelocityOfLiftX));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool kLooQPldnp()
	{
		return klQosRnGKa(ForkChannel.Y, JpfDOBwABf, Math.Min(App.AGV.MaxLiftVelocity, Predefine.NH9eMEIqNh().VelocityOfLiftY));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool SNWoGryym5()
	{
		if ((Predefine.MoseQkpfFD().NonePressBar & LoadingCheck) && LoadingNoneBreakdownTester.RuntimeTest())
		{
			return false;
		}
		return klQosRnGKa(ForkChannel.Z, JpfDOBwABf, Math.Min(VelocityLimitOfZ, Math.Min(App.AGV.MaxLiftVelocity, Predefine.NH9eMEIqNh().VelocityOfLiftZ)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool NAAovdUx7h()
	{
		return klQosRnGKa(ForkChannel.C, JpfDOBwABf, Math.Min(App.AGV.MaxLiftVelocity, Predefine.NH9eMEIqNh().VelocityOfLiftC));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool enWoMYgiBS()
	{
		return klQosRnGKa(ForkChannel.P, JpfDOBwABf, Math.Min(App.AGV.MaxLiftVelocity, Predefine.NH9eMEIqNh().VelocityOfLiftP));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool klQosRnGKa(ForkChannel P_0, double P_1, double P_2)
	{
		if (double.IsNaN(P_1))
		{
			return true;
		}
		if (CompletedZWhenDetached && P_0 == ForkChannel.Z && q8jDltuMU8.ForkConstricted == false && Math.Abs(P_1 - App.AGV.kpDb49tlZJ().LiftHeight) < Predefine.MoseQkpfFD().EarlyDetachedDistance)
		{
			B9YDLMR85j++;
			if (B9YDLMR85j > 5)
			{
				TaskStepBase.JsGhcje9vS.Debug("下压开关抬起，货叉任务完成");
				App.AGV.MotionControl.JI7p2we77w();
				return true;
			}
		}
		else
		{
			B9YDLMR85j = 0;
		}
		if (SlWDPZ3LAX != P_0 || DSlD9SEYtP != P_1 || anqDXTxKIr != P_2 || YJ0D6c9lye > 100)
		{
			SlWDPZ3LAX = P_0;
			DSlD9SEYtP = P_1;
			anqDXTxKIr = P_2;
			App.AGV.MotionControl.UrqVQDCM6p1(P_0, P_1, P_2, _0020: false);
			YJ0D6c9lye = 0;
		}
		else
		{
			YJ0D6c9lye++;
		}
		return App.AGV.MotionControl.KFBVQYww5A2();
	}
}
