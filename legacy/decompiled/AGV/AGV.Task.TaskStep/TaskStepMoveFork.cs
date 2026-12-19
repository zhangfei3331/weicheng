using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using AGV.Actuator;
using AGV.Breakdowns.Tester;
using AGV.MotionControl;
using AGV.Sensor;
using WMbKQFih5lsF5NIBd8D;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepMoveFork : TaskStepBase, huYiWPi44KRXs3nkvJ6
{
	private class TaskStepMoveFork_nested : IPostureRegionConfigItem
	{
		[CompilerGenerated]
		private double WR318ZZrow;

		public double Height
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return WR318ZZrow;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			private set
			{
				WR318ZZrow = wR318ZZrow;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void Load(XmlElement P_0)
		{
			Height = this.GetDoubleFromSubElements(P_0, "高度");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMoveFork_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__99 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		KeyValuePair<string, string> IEnumerator<KeyValuePair<string, string>>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003CGetCompleteInformations_003Ed__99(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.yWoJVjbXbh, App.AGV.kpDb49tlZJ().TouchGoods.ToString());
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003CGetCompleteInformations_003Ed__99(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string>>)this).GetEnumerator();
		}
	}

	private static readonly PostureRegionConfigs<TaskStepMoveFork_nested> IjxfNUG5Uf;

	private int r6GfRQKUp9;

	private bool itHfeRGbGC;

	[CompilerGenerated]
	private bool jGKfbpaHID;

	[CompilerGenerated]
	private bool QnvfHTMtjH;

	[CompilerGenerated]
	private bool oL0fjPQ9xP;

	[CompilerGenerated]
	private bool LrAfB9c5uZ;

	[CompilerGenerated]
	private bool wlUfwx8VVY;

	[CompilerGenerated]
	private bool or8fyCDh28;

	[CompilerGenerated]
	private bool r4lf3vgAxj;

	[CompilerGenerated]
	private string cP5fOhdHaf;

	[CompilerGenerated]
	private double X1ofkbQHhn;

	[CompilerGenerated]
	private bool gKRfqB0Vcr;

	[CompilerGenerated]
	private bool jMcflC31So;

	private string duNf5WbQNV;

	private double O5lfJlpYVI;

	private double u3if28vtSc;

	private double b27fP2WWBm;

	private double c1Yf9p6Lwg;

	private double DdEfXDVf0y;

	private SwitchSencer IwPf6fgVKm;

	[CompilerGenerated]
	private double O5vfLvBddI;

	[CompilerGenerated]
	private double BjTfxDQFC1;

	[CompilerGenerated]
	private double dbOf097AcG;

	[CompilerGenerated]
	private double mykfrio0ih;

	[CompilerGenerated]
	private double NN9foWeVta;

	private HydraulicPressureSensor x62fDqoK9E;

	private int mogf4SDAIx;

	private ForkChannel LubfhKuaaO;

	private double sB1fWiuvZ2;

	private double pV6fYov2Uf;

	private int OirfgvNMyo;

	private int X0tffsIvHp;

	private int W6kfaDSBmW;

	public bool KeepStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!itHfeRGbGC)
			{
				return iaYg91CvOu();
			}
			return true;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			itHfeRGbGC = flag;
		}
	}

	public bool PreciseMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QnvfHTMtjH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QnvfHTMtjH = qnvfHTMtjH;
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oL0fjPQ9xP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oL0fjPQ9xP = flag;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LrAfB9c5uZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LrAfB9c5uZ = lrAfB9c5uZ;
		}
	}

	public bool HeightCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wlUfwx8VVY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wlUfwx8VVY = flag;
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return or8fyCDh28;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			or8fyCDh28 = flag;
		}
	}

	public double PressureThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return X1ofkbQHhn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			X1ofkbQHhn = x1ofkbQHhn;
		}
	}

	public bool CompletedZWhenDetached
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gKRfqB0Vcr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gKRfqB0Vcr = flag;
		}
	}

	public double VelocityLimitOfZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dbOf097AcG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dbOf097AcG = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool B4sVVAVAFuV()
	{
		return jGKfbpaHID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void cmwVVF4xjk0(bool P_0)
	{
		jGKfbpaHID = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool r4bgmUWLsT()
	{
		return r4lf3vgAxj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void kPWgQV59dg(bool P_0)
	{
		r4lf3vgAxj = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string KlLgvabimg()
	{
		return cP5fOhdHaf;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void CtpgMKnNwZ(string P_0)
	{
		cP5fOhdHaf = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool I1ngcyKu1R()
	{
		return jMcflC31So;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void blBgKgfSyI(bool P_0)
	{
		jMcflC31So = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double RrPgSxsWos()
	{
		return O5vfLvBddI;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void v8TgFkV18M(double P_0)
	{
		O5vfLvBddI = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double S26g7OrMTD()
	{
		return BjTfxDQFC1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void heWgZiFaRZ(double P_0)
	{
		BjTfxDQFC1 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double uUefTBmpYV()
	{
		return mykfrio0ih;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void VbYfUGHiS6(double P_0)
	{
		mykfrio0ih = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double YcBf8WB2Xc()
	{
		return NN9foWeVta;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void fa7fiZHkuN(double P_0)
	{
		NN9foWeVta = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMoveFork(string P_0, double P_1, double P_2, double P_3, double P_4, double P_5 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		duNf5WbQNV = P_0.ToString();
		O5lfJlpYVI = yGehDWkxFI(P_1);
		u3if28vtSc = C00h4nx7Rq(P_2);
		b27fP2WWBm = zQqhhCojpk(P_3);
		c1Yf9p6Lwg = bEMhW2vSGM(P_4);
		DdEfXDVf0y = jjRhYr04qn(P_5);
		v8TgFkV18M(2.0);
		heWgZiFaRZ(2.0);
		VelocityLimitOfZ = 2.0;
		VbYfUGHiS6(2.0);
		fa7fiZHkuN(2.0);
		IwPf6fgVKm = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		x62fDqoK9E = AGV.Sensor.SencerManager.Manager.Devices.OfType<HydraulicPressureSensor>().FirstOrDefault();
		PressureThreshold = 3.4028234663852886E+38;
		CtpgMKnNwZ("");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveFork";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		r6GfRQKUp9 = 0;
		OirfgvNMyo = int.MaxValue;
		mogf4SDAIx = 0;
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TaskStepMoveFork:");
			stringBuilder.Append(duNf5WbQNV);
			stringBuilder.Append(",");
			stringBuilder.Append(O5lfJlpYVI.ToString("F3"));
			stringBuilder.Append(",");
			stringBuilder.Append(u3if28vtSc.ToString("F3"));
			stringBuilder.Append(",");
			stringBuilder.Append(b27fP2WWBm.ToString("F3"));
			stringBuilder.Append(",");
			stringBuilder.Append(c1Yf9p6Lwg.ToString("F3"));
			stringBuilder.Append(",");
			stringBuilder.Append(DdEfXDVf0y.ToString("F3"));
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (I1ngcyKu1R())
		{
			Hb5hrWG8Mh(new OutputCode
			{
				OutputType = OutputType.MuteLoadError,
				IsEnabled = true
			});
		}
		if (B4sVVAVAFuV())
		{
			UHShoAX75m();
			return;
		}
		if (KeepStill)
		{
			App.AGV.MotionControl.UrqVQDCM6p1(LubfhKuaaO, sB1fWiuvZ2, 0.0, _0020: false);
			return;
		}
		bool flag = false;
		if (Enumerable.Contains(KlLgvabimg(), duNf5WbQNV[r6GfRQKUp9]) && x62fDqoK9E != null && x62fDqoK9E.Pressure > PressureThreshold)
		{
			mogf4SDAIx++;
			if ((double)mogf4SDAIx > Predefine.NH9eMEIqNh().OverPressureCount)
			{
				App.AGV.MotionControl.JI7p2we77w();
				flag = true;
			}
		}
		if (!flag)
		{
			switch (duNf5WbQNV[r6GfRQKUp9])
			{
			case 'X':
				flag = lhFgLsMiMF();
				break;
			case 'Y':
				flag = BfPgxWXbbK();
				break;
			case 'Z':
				flag = dm8g0dLq3L();
				break;
			case 'P':
				flag = OxjgXKCMtn();
				break;
			case 'C':
				flag = R6ug6YA8KI();
				break;
			}
		}
		if (flag)
		{
			if (r6GfRQKUp9 + 1 < duNf5WbQNV.Length)
			{
				r6GfRQKUp9++;
				mogf4SDAIx = 0;
			}
			else
			{
				UHShoAX75m();
			}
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
		if (LoadingCheck && duNf5WbQNV.Contains("Z") && WellLoadedTester.RuntimeTest())
		{
			return false;
		}
		if (HeightCheck && GoodsHeightBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (WidthCheck && GoodsWidthBreakdownTester.RuntimeTest())
		{
			return false;
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TaskStepMoveFork:");
			stringBuilder.Append(duNf5WbQNV);
			stringBuilder.Append(";");
			if (!double.IsNaN(O5lfJlpYVI) && duNf5WbQNV.Contains("X"))
			{
				stringBuilder.Append("X,");
				stringBuilder.Append(O5lfJlpYVI.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftX.ToString("F3"));
				stringBuilder.Append(";");
			}
			if (!double.IsNaN(u3if28vtSc) && duNf5WbQNV.Contains("Y"))
			{
				stringBuilder.Append("Y,");
				stringBuilder.Append(u3if28vtSc.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftY.ToString("F3"));
				stringBuilder.Append(";");
			}
			if (!double.IsNaN(b27fP2WWBm) && duNf5WbQNV.Contains("Z"))
			{
				stringBuilder.Append("Z,");
				stringBuilder.Append(b27fP2WWBm.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftHeight.ToString("F3"));
				stringBuilder.Append(";");
			}
			if (!double.IsNaN(c1Yf9p6Lwg) && duNf5WbQNV.Contains("P"))
			{
				stringBuilder.Append("P,");
				stringBuilder.Append(c1Yf9p6Lwg.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftP.ToString("F3"));
				stringBuilder.Append(";");
			}
			if (!double.IsNaN(DdEfXDVf0y) && duNf5WbQNV.Contains("C"))
			{
				stringBuilder.Append("C,");
				stringBuilder.Append(DdEfXDVf0y.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftC.ToString("F3"));
				stringBuilder.Append(";");
			}
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
		App.AGV.MotionControl.JI7p2we77w();
		base.DKeVVasMPR8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool iaYg91CvOu()
	{
		if (IjxfNUG5Uf.TryGetValue(App.AGV.kpDb49tlZJ().ArmPosture, out var value) && App.AGV.kpDb49tlZJ().LiftHeight > value.Height)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool OxjgXKCMtn()
	{
		return syYgrCUXOr(ForkChannel.P, c1Yf9p6Lwg, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftP, Math.Min(App.AGV.MaxLiftVelocity, uUefTBmpYV())));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool R6ug6YA8KI()
	{
		return syYgrCUXOr(ForkChannel.C, DdEfXDVf0y, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftC, Math.Min(App.AGV.MaxLiftVelocity, YcBf8WB2Xc())));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool lhFgLsMiMF()
	{
		return syYgrCUXOr(ForkChannel.X, O5lfJlpYVI, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftX, Math.Min(App.AGV.MaxLiftVelocity, RrPgSxsWos())));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool BfPgxWXbbK()
	{
		return syYgrCUXOr(ForkChannel.Y, u3if28vtSc, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftY, Math.Min(App.AGV.MaxLiftVelocity, S26g7OrMTD())));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool dm8g0dLq3L()
	{
		if (Predefine.MoseQkpfFD().NonePressBar && LoadingCheck && LoadingNoneBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (JRghnmSg8D.TouchGoods || JRghnmSg8D.ForkConstricted == true)
		{
			return syYgrCUXOr(ForkChannel.Z, b27fP2WWBm, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftZWhenLoading, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftZ, Math.Min(App.AGV.MaxLiftVelocity, VelocityLimitOfZ))));
		}
		return syYgrCUXOr(ForkChannel.Z, b27fP2WWBm, Math.Min(Predefine.NH9eMEIqNh().VelocityOfLiftZ, Math.Min(App.AGV.MaxLiftVelocity, VelocityLimitOfZ)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool syYgrCUXOr(ForkChannel P_0, double P_1, double P_2)
	{
		if (double.IsNaN(P_1))
		{
			return true;
		}
		if (r4bgmUWLsT() && P_0 == ForkChannel.X && App.AGV.kpDb49tlZJ().TouchGoods)
		{
			X0tffsIvHp++;
			if (X0tffsIvHp > 5)
			{
				App.AGV.MotionControl.JI7p2we77w();
				return true;
			}
		}
		else
		{
			X0tffsIvHp = 0;
		}
		if (CompletedZWhenDetached && P_0 == ForkChannel.Z && IwPf6fgVKm.ForkConstricted == false && Math.Abs(P_1 - App.AGV.kpDb49tlZJ().LiftHeight) < Predefine.MoseQkpfFD().EarlyDetachedDistance)
		{
			W6kfaDSBmW++;
			if (W6kfaDSBmW > 5)
			{
				App.AGV.MotionControl.JI7p2we77w();
				return true;
			}
		}
		else
		{
			W6kfaDSBmW = 0;
		}
		if (LubfhKuaaO != P_0 || sB1fWiuvZ2 != P_1 || pV6fYov2Uf != P_2 || OirfgvNMyo > 100)
		{
			LubfhKuaaO = P_0;
			sB1fWiuvZ2 = P_1;
			pV6fYov2Uf = P_2;
			App.AGV.MotionControl.UrqVQDCM6p1(P_0, P_1, P_2, _0020: false);
			OirfgvNMyo = 0;
		}
		else
		{
			OirfgvNMyo++;
		}
		return App.AGV.MotionControl.KFBVQYww5A2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__99))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__99(-2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskStepMoveFork()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		IjxfNUG5Uf = new PostureRegionConfigs<TaskStepMoveFork_nested>("config/货叉限高.config");
	}
}
