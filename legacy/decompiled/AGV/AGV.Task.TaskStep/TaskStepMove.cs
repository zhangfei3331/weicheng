using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.Breakdowns.Tester;
using AGV.ErrorCode;
using AGV.Geometry;
using AGV.MotionControl;
using AGV.Pallet;
using AGV.PathCorrecter;
using AGV.Paths;
using AGV.RunStatus;
using AGV.Sensor;
using FqjEL4trGdXtWx5Wo3H;
using WMbKQFih5lsF5NIBd8D;
using XSG2XZvnYr9JGfk2nT;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using yGCDm0iDr8u5MJIVCZD;

namespace AGV.Task.TaskStep;

internal class TaskStepMove : TaskStepBase, XJwX6Pio3B4a7FcMxlZ, huYiWPi44KRXs3nkvJ6
{
	private class TaskStepMove_PostureRegionConfigItem_nested : RunStatusCondition
	{
		[CompilerGenerated]
		private double bfZsNYS56W;

		[CompilerGenerated]
		private double TsqsRmLA9H;

		public double Height
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return bfZsNYS56W;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			private set
			{
				bfZsNYS56W = num;
			}
		}

		public double Velocity
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return TsqsRmLA9H;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			private set
			{
				TsqsRmLA9H = tsqsRmLA9H;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			Height = this.GetDoubleFromSubElements(P_0, "货叉高度");
			Velocity = this.GetDoubleFromSubElements(P_0, "速度");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override bool SpeciaFulfill(IAGVParameter P_0, WK16wAt0psfo4gNrXWF P_1, IRunStatus P_2)
		{
			return Height > App.AGV.kpDb49tlZJ().LiftHeight;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_2 : RunStatusCondition
	{
		[CompilerGenerated]
		private double? xums39hP25;

		[CompilerGenerated]
		private double? eXDsOP3q8d;

		public float? oPnsk25ngX;

		public float? XFdsqA3OKV;

		public float? yQ6slxTUUY;

		public float? wK1s5Nojcf;

		private static IDistanceSensor CYLsJMaEBv;

		private static IDistanceSensor FCJs2GMFUx;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double? Yv0sbkFLT6()
		{
			return xums39hP25;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void cNIsH3tQBg(double? P_0)
		{
			xums39hP25 = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double? H0tsBNBcxf()
		{
			return eXDsOP3q8d;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void Rh4swBDGKY(double? P_0)
		{
			eXDsOP3q8d = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static TaskStepMove_PostureRegionConfigItem_nested_2()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			CYLsJMaEBv = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
			{
				return item.Function == "LEL";
			});
			FCJs2GMFUx = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
			{
				return item.Function == "REL";
			});
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			cNIsH3tQBg(this.GetDoubleOrNullFromSubElements(P_0, "左距离示数"));
			Rh4swBDGKY(this.GetDoubleOrNullFromSubElements(P_0, "右距离示数"));
			Y60RasDGRq(P_0, "左距离范围", out oPnsk25ngX, out XFdsqA3OKV);
			Y60RasDGRq(P_0, "右距离范围", out yQ6slxTUUY, out wK1s5Nojcf);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool H0gsebL0gd()
		{
			if ((CYLsJMaEBv == null || !Yv0sbkFLT6().HasValue || !((double)CYLsJMaEBv.Value < Yv0sbkFLT6())) && (FCJs2GMFUx == null || !H0tsBNBcxf().HasValue || !((double)FCJs2GMFUx.Value < H0tsBNBcxf())) && (CYLsJMaEBv == null || !XFdsqA3OKV.HasValue || !((float)CYLsJMaEBv.Value >= XFdsqA3OKV) || !((float)CYLsJMaEBv.Value <= oPnsk25ngX)))
			{
				if (FCJs2GMFUx != null && wK1s5Nojcf.HasValue && (float)FCJs2GMFUx.Value >= wK1s5Nojcf)
				{
					return (float)FCJs2GMFUx.Value <= yQ6slxTUUY;
				}
				return false;
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_2()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_3 : RunStatusCondition
	{
		[CompilerGenerated]
		private double UyXsXvGc5s;

		public double Velocity
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return UyXsXvGc5s;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			private set
			{
				UyXsXvGc5s = uyXsXvGc5s;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			Velocity = this.GetDoubleFromSubElements(P_0, "速度");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_3()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_4 : RunStatusCondition
	{
		[CompilerGenerated]
		private bool xoHs4gr3sO;

		[CompilerGenerated]
		private bool is9sh6w20e;

		private static SwitchSencer PgNsWtWdBc;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool ounsLxX2OT()
		{
			return xoHs4gr3sO;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void iSFsx6aYrZ(bool P_0)
		{
			xoHs4gr3sO = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool sCKsrd8QIS()
		{
			return is9sh6w20e;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void bKVso8ZYKf(bool P_0)
		{
			is9sh6w20e = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static TaskStepMove_PostureRegionConfigItem_nested_4()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			PgNsWtWdBc = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			iSFsx6aYrZ(this.GetBooleanFromSubElements(P_0, "左边触发停车"));
			bKVso8ZYKf(this.GetBooleanFromSubElements(P_0, "右边触发停车"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool Crls6s2sF0()
		{
			if (!ounsLxX2OT() || !PgNsWtWdBc.LeftUltrasonic)
			{
				if (sCKsrd8QIS())
				{
					return PgNsWtWdBc.RightUltrasonic;
				}
				return false;
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_4()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_5 : RunStatusCondition
	{
		[CompilerGenerated]
		private bool gdEsG6vIaP;

		[CompilerGenerated]
		private bool nvGsvBvcva;

		private static SwitchSencer L0NsMO4AJ0;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool gIZsgpBwJm()
		{
			return gdEsG6vIaP;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void FVLsfMGD6V(bool P_0)
		{
			gdEsG6vIaP = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool lrYsp3alkR()
		{
			return nvGsvBvcva;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void RYasmfmJsx(bool P_0)
		{
			nvGsvBvcva = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static TaskStepMove_PostureRegionConfigItem_nested_5()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			L0NsMO4AJ0 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			FVLsfMGD6V(this.GetBooleanFromSubElements(P_0, "左边触发停车"));
			RYasmfmJsx(this.GetBooleanFromSubElements(P_0, "右边触发停车"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool l6rsYfQFje()
		{
			int num;
			if (!gIZsgpBwJm() || !L0NsMO4AJ0.LeftBackObstacle)
			{
				if (lrYsp3alkR())
				{
					num = (L0NsMO4AJ0.RightBackObstacle ? 1 : 0);
					if (num != 0)
					{
						goto IL_004f;
					}
				}
				else
				{
					num = 0;
				}
				goto IL_0065;
			}
			num = 1;
			goto IL_004f;
			IL_004f:
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748737, Emergency.Unrecoverable));
			goto IL_0065;
			IL_0065:
			return (byte)num != 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_5()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_6 : RunStatusCondition
	{
		[CompilerGenerated]
		private bool m9xsukbFkr;

		private static SwitchSencer u7dscXss52;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool TRVs1l3gTo()
		{
			return m9xsukbFkr;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void IXusEPIgUZ(bool P_0)
		{
			m9xsukbFkr = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static TaskStepMove_PostureRegionConfigItem_nested_6()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			u7dscXss52 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			IXusEPIgUZ(this.GetBooleanFromSubElements(P_0, "触发停车"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool dWJss6qbQy()
		{
			if (TRVs1l3gTo())
			{
				return u7dscXss52.OverheadObstacle;
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_6()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private class TaskStepMove_PostureRegionConfigItem_nested_7 : RunStatusCondition
	{
		[CompilerGenerated]
		private double DAVsdCBFEb;

		[CompilerGenerated]
		private double MiCsIIBG1G;

		private static IDistanceSensor zAWszRuhSw;

		private static IDistanceSensor wuu1T6PRgm;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double QT2sVT1Za9()
		{
			return DAVsdCBFEb;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void gl9sS5DfKC(double P_0)
		{
			DAVsdCBFEb = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double XOGsnZ9pEZ()
		{
			return MiCsIIBG1G;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void o6Ks7oE1Bt(double P_0)
		{
			MiCsIIBG1G = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static TaskStepMove_PostureRegionConfigItem_nested_7()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			zAWszRuhSw = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
			{
				return item.Function == "LF";
			});
			wuu1T6PRgm = AGV.Sensor.SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
			{
				return item.Function == "RF";
			});
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			gl9sS5DfKC(this.GetDoubleFromSubElements(P_0, "左距离示数"));
			o6Ks7oE1Bt(this.GetDoubleFromSubElements(P_0, "右距离示数"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool RhYsK1u8kW()
		{
			if (zAWszRuhSw == null || !((double)zAWszRuhSw.Value < QT2sVT1Za9()))
			{
				if (wuu1T6PRgm != null)
				{
					return (double)wuu1T6PRgm.Value < XOGsnZ9pEZ();
				}
				return false;
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskStepMove_PostureRegionConfigItem_nested_7()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__107 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepMove _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__107(int _003C_003E1__state)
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
			int num = _003C_003E1__state;
			TaskStepMove taskStepMove = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (taskStepMove.FunctionOfMove == (oODdJQAmG2np1Pp7FaA)1)
				{
					bool touchGoods = App.AGV.kpDb49tlZJ().TouchGoods;
					_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.TARJcbcFA6, touchGoods.ToString().ToLower());
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_007f;
			case 1:
				_003C_003E1__state = -1;
				goto IL_007f;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_007f:
				if (taskStepMove.UnloadingEarlier)
				{
					double num2 = taskStepMove.Path.Segments.Last().Start.DistanceFrom(App.AGV.kpDb49tlZJ().ArmPosture.GetPosition());
					_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.IeHJK12FSJ, num2.ToString());
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			return false;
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
			_003CGetCompleteInformations_003Ed__107 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__107(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string>>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass108_0
	{
		public List<LineSegment> lastLines;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass108_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetCutPath_003Eb__2(ISegment item)
		{
			return !lastLines.Contains(item);
		}
	}

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested> qHUYaSGEuv;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_2> IQHYp6eUqg;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_3> r3OYmqTokD;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_4> eRLYQqMx6s;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_5> rHPYG2FeHl;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_6> IwIYvIIDjb;

	private static readonly PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_7> VPtYMCFxHP;

	[CompilerGenerated]
	private Path WdOYs9n7t5;

	[CompilerGenerated]
	private Vector SSoY1552Wl;

	[CompilerGenerated]
	private bool zpJYE7OfT4;

	[CompilerGenerated]
	private bool XZhYCC8r1M;

	[CompilerGenerated]
	private bool hPJYuRwar9;

	[CompilerGenerated]
	private bool fcnYcIcKjL;

	[CompilerGenerated]
	private bool GDuYKuRTpl;

	[CompilerGenerated]
	private bool ckdYVUYBow;

	[CompilerGenerated]
	private float gMPYSiaJxb;

	private float bX9YF0wDnW;

	[CompilerGenerated]
	private bool qiTYnm3Gts;

	[CompilerGenerated]
	private bool nElY7xBiNh;

	private Path V0SYZZWIJ1;

	private oODdJQAmG2np1Pp7FaA UbQYdNw0Sx;

	public static bool vpdYIfpudv;

	[CompilerGenerated]
	private bool ihxYztXID9;

	public Posture wLYgTXOobM;

	private bool iajgU3XHxk;

	private int BcsgAg0F7q;

	private SwitchSencer Fhig8h5IcN;

	private int D7GgicJM9V;

	private DateTime gyxgtWhlLV;

	private int daXgN6IvYU;

	private int upUgRNpvjD;

	private float mDygeSA5Dc;

	private bool dT3gb82LQF;

	private static bool v1sgHj4gd2;

	[CompilerGenerated]
	private string RSHgjvZg08;

	[CompilerGenerated]
	private bool xxogBNW2uF;

	[CompilerGenerated]
	private int xtjgw4XlG6;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WdOYs9n7t5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			WdOYs9n7t5 = wdOYs9n7t;
		}
	}

	public bool KeepStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zpJYE7OfT4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zpJYE7OfT4 = flag;
		}
	}

	public bool PreciseMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hPJYuRwar9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hPJYuRwar9 = flag;
		}
	}

	public bool UnloadingEarlier
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fcnYcIcKjL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			fcnYcIcKjL = flag;
		}
	}

	public bool AdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ckdYVUYBow;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ckdYVUYBow = flag;
		}
	}

	public float AdaptiveOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gMPYSiaJxb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gMPYSiaJxb = num;
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return bX9YF0wDnW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (num < 0f)
			{
				throw new ArgumentException("CutDistance不可以小于0");
			}
			tqlY87fgRv(Path, num);
			bX9YF0wDnW = num;
		}
	}

	public bool CompletedByTimeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nElY7xBiNh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nElY7xBiNh = flag;
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ihxYztXID9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ihxYztXID9 = flag;
		}
	}

	internal oODdJQAmG2np1Pp7FaA FunctionOfMove
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return UbQYdNw0Sx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			UbQYdNw0Sx = ubQYdNw0Sx;
		}
	}

	public string AdaptiveMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RSHgjvZg08;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal set
		{
			RSHgjvZg08 = rSHgjvZg;
		}
	}

	public int ChargingPile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xtjgw4XlG6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xtjgw4XlG6 = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Vector epnVVewG9R0()
	{
		return SSoY1552Wl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void bFpYN7SjD5(Vector P_0)
	{
		SSoY1552Wl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool B4sVVAVAFuV()
	{
		return XZhYCC8r1M;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void cmwVVF4xjk0(bool P_0)
	{
		XZhYCC8r1M = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool gZPYj5H1BG()
	{
		return GDuYKuRTpl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void J8EYBATV9d(bool P_0)
	{
		GDuYKuRTpl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public float TZIYOYA8oy()
	{
		return mDygeSA5Dc;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public void dHsYkGjbGv(float P_0)
	{
		if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)2)
		{
			mDygeSA5Dc += P_0;
		}
		else
		{
			mDygeSA5Dc = P_0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool TrqYPdoKir()
	{
		return qiTYnm3Gts;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void zPPY9JKMda(bool P_0)
	{
		qiTYnm3Gts = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMove(Path P_0, oODdJQAmG2np1Pp7FaA P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		bX9YF0wDnW = -1f;
		Fhig8h5IcN = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		RSHgjvZg08 = "XYT";
		base._002Ector();
		Path = P_0;
		V0SYZZWIJ1 = P_0;
		FunctionOfMove = P_1;
		if (P_1 == (oODdJQAmG2np1Pp7FaA)1 || P_1 == (oODdJQAmG2np1Pp7FaA)2)
		{
			if (P_0.Forward)
			{
				throw new NotSupportedException("路径必须是倒车路径");
			}
			if (!(P_0.Segments.Last() is LineSegment))
			{
				throw new NotSupportedException("最后一段必须是直线");
			}
			PreciseMode = true;
		}
		switch (P_1)
		{
		case (oODdJQAmG2np1Pp7FaA)2:
			P_0.CheckLengthOfLastLinesOfBackwardPath(Predefine.MoseQkpfFD().CutDistanceOfPut);
			dHsYkGjbGv((float)Predefine.MoseQkpfFD().UnloadingOffset);
			break;
		case (oODdJQAmG2np1Pp7FaA)1:
			P_0.CheckLengthOfLastLinesOfBackwardPath(Predefine.MoseQkpfFD().CutDistanceOfGet);
			dHsYkGjbGv((float)Predefine.MoseQkpfFD().LoadingOffset);
			break;
		default:
			dHsYkGjbGv(0f);
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMove";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Path c5mWulY3YW(Path P_0, oODdJQAmG2np1Pp7FaA P_1)
	{
		if (!P_0.Forward)
		{
			if (CutDistance >= 0f)
			{
				P_0 = yxMYABE5f2(P_0, CutDistance);
			}
			else
			{
				switch (P_1)
				{
				case (oODdJQAmG2np1Pp7FaA)2:
					P_0 = yxMYABE5f2(P_0, Predefine.MoseQkpfFD().CutDistanceOfPut);
					break;
				case (oODdJQAmG2np1Pp7FaA)1:
					P_0 = yxMYABE5f2(P_0, Predefine.MoseQkpfFD().CutDistanceOfGet);
					break;
				}
			}
			if (P_1 == (oODdJQAmG2np1Pp7FaA)2 && Predefine.MoseQkpfFD().LiftCorrect && App.AGV.kpDb49tlZJ().PalletPosture.IsEmpty)
			{
				Path correctedPath = new PathCorrecterByPalletPosture
				{
					CorrectedLimit = Predefine.MoseQkpfFD().LiftCorrectLimit
				}.GetCorrectedPath(App.AGV.kpDb49tlZJ(), P_0);
				if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Path=");
					stringBuilder.Append(P_0.ToString());
					stringBuilder.Append(" CorrectedPath=");
					stringBuilder.Append(correctedPath.ToString());
					TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
				}
				return correctedPath;
			}
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double XclWcc4tXY()
	{
		return App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(wLYgTXOobM.GetPosition());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qfsVVXRdiXv()
	{
		base.qfsVVXRdiXv();
		wLYgTXOobM = App.AGV.kpDb49tlZJ().ArmPosture;
		V0SYZZWIJ1 = c5mWulY3YW(Path, FunctionOfMove);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Q6sWK6ChNc()
	{
		LiftPerceptionFunction.LiftPerception.ResetPostureMaskExcept(AdaptiveMask);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		iajgU3XHxk = false;
		gyxgtWhlLV = DateTime.Now;
		Q6sWK6ChNc();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mtvWVjwYiS()
	{
		if (Predefine.AGVType != AGVType.Reach)
		{
			return;
		}
		DisplacementSencer displacementSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<DisplacementSencer>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (DisplacementSencer item) =>
		{
			return item.Function == "P";
		});
		if (displacementSencer != null && displacementSencer.Distance > 0.014)
		{
			BcsgAg0F7q++;
		}
		else
		{
			BcsgAg0F7q = 0;
		}
		if (BcsgAg0F7q > 5)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748752, Emergency.Unrecoverable));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Cq4WSbqK4h()
	{
		if (WidthCheck)
		{
			bool? forkConstricted = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().ForkConstricted;
			App.AGV.PostureAnalyser.ArmPosture.GetPosition();
			if (forkConstricted.HasValue && forkConstricted.Value && XclWcc4tXY() > Predefine.NH9eMEIqNh().LiftStartDistance)
			{
				GoodsWidthBreakdownTester.RuntimeTest();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		if (!iajgU3XHxk)
		{
			if (AdaptiveMode)
			{
				TaskStepBase.JsGhcje9vS.Info("AdaptiveOffset:" + TZIYOYA8oy());
				TaskStepBase.JsGhcje9vS.Info("AdaptiveOffsetY:" + AdaptiveOffsetY);
			}
			TaskStepBase.JsGhcje9vS.Info("PreciseMode:" + PreciseMode);
			daXgN6IvYU = 0;
			D7GgicJM9V = 0;
			upUgRNpvjD = 0;
			iajgU3XHxk = App.AGV.MotionControl.kpdVQO8OJnc(V0SYZZWIJ1, PreciseMode, AdaptiveMode, FunctionOfMove, TZIYOYA8oy(), AdaptiveOffsetY);
		}
		if (iajgU3XHxk)
		{
			if ((App.AGV.MotionControl.dE4VQkGFY7K() && App.AGV.MotionControl.GqDVQcf2wfg()) || B4sVVAVAFuV())
			{
				if (ovsYhe0oKW())
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.WifiChargingError, Emergency.Unrecoverable));
				}
				UHShoAX75m();
			}
			else if (ovsYhe0oKW())
			{
				lw5YilIiFO();
				if (k9VWF9Ld9V())
				{
					UHShoAX75m();
				}
			}
			else if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)1)
			{
				vpdYIfpudv = false;
				double num = App.AGV.MotionControl.PZXVQrqcJZT();
				if (num < 0.4 || (gZPYj5H1BG() && num < V0SYZZWIJ1.Segments.Last().Length))
				{
					Hb5hrWG8Mh(new OutputCode
					{
						OutputType = OutputType.MuteLoadError,
						IsEnabled = true
					});
				}
				hjqWdmmdbs();
				if (CompletedByTimeout)
				{
					GQNWIw5kTf();
				}
				mtvWVjwYiS();
			}
			else if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)2)
			{
				vpdYIfpudv = true;
				if (wiHWzIsN5W())
				{
					double num2 = App.AGV.MotionControl.PZXVQrqcJZT();
					if (UnloadingEarlier && num2 < V0SYZZWIJ1.Segments.Last().Length)
					{
						F0LYTDmwTe();
					}
				}
				if (CompletedByTimeout)
				{
					GQNWIw5kTf();
				}
			}
			else
			{
				if (TrqYPdoKir())
				{
					hjqWdmmdbs();
				}
				if (XclWcc4tXY() < 0.15 && v1sgHj4gd2)
				{
					Hb5hrWG8Mh(new OutputCode
					{
						OutputType = OutputType.MuteLoadError,
						IsEnabled = true
					});
				}
				else
				{
					v1sgHj4gd2 = false;
				}
				Cq4WSbqK4h();
				vpdYIfpudv = false;
				upUgRNpvjD = 0;
			}
		}
		lw5YilIiFO();
		Hb5hrWG8Mh(new OutputCode
		{
			OutputType = OutputType.Parking,
			Value = 0.0
		});
		base.qKrVVDyemOG();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool k9VWF9Ld9V()
	{
		return Fhig8h5IcN.InChargingArea;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool aMvWn7HdLE()
	{
		return Fhig8h5IcN.ChargeStopped;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PtqW7A4sIg()
	{
		OutputCode[] outputCodes = new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = OutputType.ChargingPile,
				IsEnabled = true,
				Value = ChargingPile
			}
		};
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VByWZFpku5()
	{
		OutputCode[] outputCodes = new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = OutputType.Charging,
				IsEnabled = true
			}
		};
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hjqWdmmdbs()
	{
		if (App.AGV.kpDb49tlZJ().TouchGoods)
		{
			daXgN6IvYU++;
		}
		else
		{
			daXgN6IvYU = 0;
		}
		if (JRghnmSg8D.TouchGoodsAll)
		{
			D7GgicJM9V++;
		}
		else
		{
			D7GgicJM9V = 0;
		}
		if (!((double)daXgN6IvYU > Predefine.MoseQkpfFD().TouchGoodsCount) && !((double)D7GgicJM9V > Predefine.MoseQkpfFD().TouchGoodsAllCount))
		{
			return;
		}
		double num = App.AGV.MotionControl.PZXVQrqcJZT();
		if (num < 0.3 || (gZPYj5H1BG() && num < V0SYZZWIJ1.Segments.Last().Length))
		{
			if ((double)daXgN6IvYU > Predefine.MoseQkpfFD().TouchGoodsCount)
			{
				TaskStepBase.JsGhcje9vS.Debug("touch goods");
			}
			else
			{
				TaskStepBase.JsGhcje9vS.Debug("touch goods all");
			}
			UHShoAX75m();
		}
		else
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748778, Emergency.Unrecoverable));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GQNWIw5kTf()
	{
		if (App.AGV.MotionControl.PZXVQrqcJZT() < Predefine.MoseQkpfFD().TaskTimeoutDistance && Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < Predefine.MoseQkpfFD().TaskTimeoutVelocity)
		{
			if ((DateTime.Now - gyxgtWhlLV).TotalSeconds > Predefine.MoseQkpfFD().TaskTimeout)
			{
				UHShoAX75m();
			}
		}
		else
		{
			gyxgtWhlLV = DateTime.Now;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool wiHWzIsN5W()
	{
		if (IQHYp6eUqg.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_) && taskStepMove_PostureRegionConfigItem_nested_.H0gsebL0gd())
		{
			return true;
		}
		if (rHPYG2FeHl.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_2) && taskStepMove_PostureRegionConfigItem_nested_2.l6rsYfQFje())
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F0LYTDmwTe()
	{
		upUgRNpvjD++;
		if (upUgRNpvjD > 10)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		base.DKeVVasMPR8();
		App.AGV.MotionControl.lPqpPKEKfQ();
		uSMYUhkyQm();
		if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)2 || FunctionOfMove == (oODdJQAmG2np1Pp7FaA)1)
		{
			LiftPerceptionFunction.LiftPerception.ResetPostureMask();
		}
		if (FunctionOfMove == (oODdJQAmG2np1Pp7FaA)2)
		{
			v1sgHj4gd2 = true;
		}
		else
		{
			v1sgHj4gd2 = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uSMYUhkyQm()
	{
		if (V0SYZZWIJ1.Segments.Count != 0)
		{
			ISegment segment = V0SYZZWIJ1.Segments.Last();
			Vector vector = App.AGV.kpDb49tlZJ().ArmPosture.GetPosition() - segment.End;
			Radian radian = vector.Radian - (segment.EndDirection + Math.PI * (double)((!V0SYZZWIJ1.Forward) ? 1 : 0));
			bFpYN7SjD5(new Vector(vector.Length, radian));
			if (TaskStepBase.JsGhcje9vS.IsInfoEnabled && PreciseMode)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("StopError=");
				stringBuilder.Append(epnVVewG9R0().ToString("F3"));
				stringBuilder.Append(";EndPoint=");
				stringBuilder.Append(segment.End.ToString("F3"));
				TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__107))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__107(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Path yxMYABE5f2(Path P_0, double P_1)
	{
		_003C_003Ec__DisplayClass108_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass108_0();
		if (P_1 == 0.0)
		{
			return P_0;
		}
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("路径最后一段必须是直线路径");
		}
		CS_0024_003C_003E8__locals4.lastLines = P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList();
		double num = CS_0024_003C_003E8__locals4.lastLines.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return item.Length;
		}) - P_1;
		if (num < -0.1)
		{
			throw new ArgumentOutOfRangeException("最后的直线路径过短");
		}
		Queue<LineSegment> queue = new Queue<LineSegment>(CS_0024_003C_003E8__locals4.lastLines);
		List<ISegment> list = P_0.Segments.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return !CS_0024_003C_003E8__locals4.lastLines.Contains(item);
		}).ToList();
		while (num > 0.0 && queue.Count != 0)
		{
			LineSegment lineSegment = queue.Dequeue();
			if (num > lineSegment.Length)
			{
				num -= lineSegment.Length;
				list.Add(lineSegment);
				continue;
			}
			Point end = lineSegment.Start + new Vector(num, lineSegment.EndDirection);
			list.Add(new LineSegment(lineSegment.Start, end));
			break;
		}
		return new Path(forward: false, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tqlY87fgRv(Path P_0, double P_1)
	{
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("路径最后一段必须是直线路径");
		}
		if (P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList()
			.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
			{
				return item.Length;
			}) - P_1 < 0.0)
		{
			throw new ArgumentOutOfRangeException("最后的直线路径过短");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool ovsYhe0oKW()
	{
		return xxogBNW2uF;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void fVyYWRxQ6a(bool P_0)
	{
		xxogBNW2uF = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lw5YilIiFO()
	{
		if (RearLaserSetting.lm9tPgP0I2() == 0)
		{
			if (LaserHelper.xDt8x41b1j())
			{
				App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForSecurity, (KWfQeLGPsL366ktBZq)16);
			}
			else
			{
				App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)19);
			}
		}
		else if (RearLaserSetting.lm9tPgP0I2() == 1)
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForLaserMedium, (KWfQeLGPsL366ktBZq)19);
		}
		else if (RearLaserSetting.lm9tPgP0I2() == 2)
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForLaserFar, (KWfQeLGPsL366ktBZq)19);
		}
		if (LaserHelper.UTH85tfYve())
		{
			if (LaserHelper.xDt8x41b1j())
			{
				App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().VelocityForSecurity, (KWfQeLGPsL366ktBZq)16);
			}
			else
			{
				App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)4);
			}
		}
		if (KeepStill)
		{
			App.AGV.OdPeFi3U7S(0.0, KWfQeLGPsL366ktBZq.KeepStill);
			return;
		}
		if (ovsYhe0oKW())
		{
			App.AGV.OdPeFi3U7S(0.1, (KWfQeLGPsL366ktBZq)18);
		}
		if (Path.Forward)
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().kZqUrZSG2X(), (KWfQeLGPsL366ktBZq)9);
		}
		else
		{
			App.AGV.OdPeFi3U7S(Predefine.MoseQkpfFD().Y8wU44bk6d(), (KWfQeLGPsL366ktBZq)9);
		}
		if (eRLYQqMx6s.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_) && taskStepMove_PostureRegionConfigItem_nested_.Crls6s2sF0())
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)14);
		}
		if (rHPYG2FeHl.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_2) && taskStepMove_PostureRegionConfigItem_nested_2.l6rsYfQFje())
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)15);
		}
		if (IwIYvIIDjb.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_3) && taskStepMove_PostureRegionConfigItem_nested_3.dWJss6qbQy())
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)17);
		}
		if (IQHYp6eUqg.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_4) && taskStepMove_PostureRegionConfigItem_nested_4.H0gsebL0gd())
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)12);
		}
		if (VPtYMCFxHP.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_5) && taskStepMove_PostureRegionConfigItem_nested_5.RhYsK1u8kW())
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)18);
		}
		if ((Predefine.AGVType == AGVType.Storage || Predefine.AGVType == AGVType.Reach || Predefine.AGVType == AGVType.Clamped || Predefine.AGVType == AGVType.CounterBalanced) && qHUYaSGEuv.TryGetValue(App.AGV.kpDb49tlZJ().ArmPosture, RunStatusCondition.nPDRw8athA, out var value) && App.AGV.kpDb49tlZJ().LiftHeight > value.Height)
		{
			App.AGV.OdPeFi3U7S(value.Velocity, (KWfQeLGPsL366ktBZq)10);
		}
		if (r3OYmqTokD.GhwejCucwC(out var taskStepMove_PostureRegionConfigItem_nested_6))
		{
			App.AGV.OdPeFi3U7S(taskStepMove_PostureRegionConfigItem_nested_6.Velocity, (KWfQeLGPsL366ktBZq)11);
		}
		double num = App.AGV.bTjbruwZue().WTtVVNudeUx(App.AGV.PostureAnalyser.ArmPosture, App.AGV.PostureAnalyser.District, Path);
		App.AGV.OdPeFi3U7S(num, (KWfQeLGPsL366ktBZq)2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskStepMove()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		qHUYaSGEuv = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested>("config\\货叉高度限速.config");
		IQHYp6eUqg = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_2>("config\\货叉距离检测.config");
		r3OYmqTokD = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_3>("config\\速度限制.config");
		eRLYQqMx6s = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_4>("config\\超声波停车.config");
		rHPYG2FeHl = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_5>("config\\货叉障碍物.config");
		IwIYvIIDjb = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_6>("config\\高处障碍物.config");
		VPtYMCFxHP = new PostureRegionConfigs<TaskStepMove_PostureRegionConfigItem_nested_7>("config\\车前距离检测.config");
		vpdYIfpudv = false;
		v1sgHj4gd2 = false;
	}
}
