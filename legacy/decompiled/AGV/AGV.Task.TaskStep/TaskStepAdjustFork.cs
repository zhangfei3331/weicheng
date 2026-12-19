using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.MotionControl;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepAdjustFork : TaskStepBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__27 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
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
		public _003CGetCompleteInformations_003Ed__27(int _003C_003E1__state)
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
			return new _003CGetCompleteInformations_003Ed__27(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string>>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private bool SmZhAhnqdQ;

	private int Ydhh8bDhuj;

	private string gP0hiHVnav;

	private double dHfhtDq4wi;

	private double OgEhNpcFmL;

	private ForkChannel tQEhRiFgpZ;

	private double UKehejNTj9;

	private double cb4hblFP5i;

	private int jDYhHqhQL4;

	private int I05hj2Kw2x;

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return dHfhtDq4wi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			dHfhtDq4wi = yGehDWkxFI(num);
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OgEhNpcFmL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			OgEhNpcFmL = C00h4nx7Rq(num);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool E7Y47cwfUW()
	{
		return SmZhAhnqdQ;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void FPX4ZIJTyx(bool P_0)
	{
		SmZhAhnqdQ = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepAdjustFork(string P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		gP0hiHVnav = P_0.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepAdjustFork";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Ydhh8bDhuj = 0;
		jDYhHqhQL4 = int.MaxValue;
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(l55VVfuJMi6());
			stringBuilder.Append(":");
			stringBuilder.Append(gP0hiHVnav);
			stringBuilder.Append(",");
			stringBuilder.Append(dHfhtDq4wi.ToString("F3"));
			stringBuilder.Append(",");
			stringBuilder.Append(OgEhNpcFmL.ToString("F3"));
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		bool flag = false;
		if (gP0hiHVnav[Ydhh8bDhuj] switch
		{
			'X' => SrI4SH8ZpX(), 
			'Y' => iRo4FtNOm9(), 
			_ => true, 
		})
		{
			if (Ydhh8bDhuj + 1 < gP0hiHVnav.Length)
			{
				Ydhh8bDhuj++;
			}
			else
			{
				UHShoAX75m();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(l55VVfuJMi6());
			stringBuilder.Append(":");
			stringBuilder.Append(gP0hiHVnav);
			stringBuilder.Append(",");
			if (!double.IsNaN(dHfhtDq4wi) && gP0hiHVnav.Contains("X"))
			{
				stringBuilder.Append("X,");
				stringBuilder.Append(dHfhtDq4wi.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftX.ToString("F3"));
				stringBuilder.Append(";");
			}
			if (!double.IsNaN(OgEhNpcFmL) && gP0hiHVnav.Contains("Y"))
			{
				stringBuilder.Append("Y,");
				stringBuilder.Append(OgEhNpcFmL.ToString("F3"));
				stringBuilder.Append("=>");
				stringBuilder.Append(App.AGV.kpDb49tlZJ().LiftY.ToString("F3"));
				stringBuilder.Append(";");
			}
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
		base.DKeVVasMPR8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool SrI4SH8ZpX()
	{
		return D6Y4nH1GZl(ForkChannel.X, dHfhtDq4wi, Predefine.NH9eMEIqNh().VelocityOfLiftX);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool iRo4FtNOm9()
	{
		return D6Y4nH1GZl(ForkChannel.Y, OgEhNpcFmL, Predefine.NH9eMEIqNh().VelocityOfLiftY);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool D6Y4nH1GZl(ForkChannel P_0, double P_1, double P_2)
	{
		if (double.IsNaN(P_1))
		{
			return true;
		}
		if (E7Y47cwfUW() && P_0 == ForkChannel.X && App.AGV.kpDb49tlZJ().TouchGoods)
		{
			I05hj2Kw2x++;
			if (I05hj2Kw2x > 5)
			{
				App.AGV.MotionControl.JI7p2we77w();
				return true;
			}
		}
		else
		{
			I05hj2Kw2x = 0;
		}
		if (tQEhRiFgpZ != P_0 || UKehejNTj9 != P_1 || cb4hblFP5i != P_2 || jDYhHqhQL4 > 100)
		{
			tQEhRiFgpZ = P_0;
			UKehejNTj9 = P_1;
			cb4hblFP5i = P_2;
			App.AGV.MotionControl.UrqVQDCM6p1(P_0, P_1, P_2, _0020: false);
			jDYhHqhQL4 = 0;
		}
		else
		{
			jDYhHqhQL4++;
		}
		return App.AGV.MotionControl.KFBVQYww5A2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__27))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__27(-2);
	}
}
