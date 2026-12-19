using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Geometry;
using AGV.Pallet;
using F9KB2NUSoVWOhWQ1qTU;
using hNVhfoNY7cpAMwaF6Si;
using jthtLWUQLZgK3rC6ydD;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForPut : TaskStepBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__19 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectForPut _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__19(int _003C_003E1__state)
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
			TaskStepDetectForPut taskStepDetectForPut = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.NXiJv49LlY, taskStepDetectForPut.ysoWrySrXn.ToString());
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
			_003CGetCompleteInformations_003Ed__19 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__19(0)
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

	private tlvPcuUmGSwsnZAA3bN D4uW0U0sHp;

	private bool ysoWrySrXn;

	[CompilerGenerated]
	private bool GlcWoZu9ld;

	[CompilerGenerated]
	private int l5oWDwcbhf;

	private double iiJW4Ggpst;

	private double I1fWhs4Rjg;

	private Posture QdDWWD0bLq;

	private double Cv3WYZ9k5s;

	public bool Breakdown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GlcWoZu9ld;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GlcWoZu9ld = glcWoZu9ld;
		}
	}

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return l5oWDwcbhf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			l5oWDwcbhf = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForPut(Posture P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		QdDWWD0bLq = P_0;
		Cv3WYZ9k5s = P_1;
		D4uW0U0sHp = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectForUnloadingSafety";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		iiJW4Ggpst = double.NaN;
		if (PalletTypeID < 0)
		{
			PalletTypeID = 0;
		}
		D4uW0U0sHp.Reset();
		if (PalletTypeID < 0)
		{
			PalletTypeID = 0;
		}
		D4uW0U0sHp.EV8VQNGEMw8(QdDWWD0bLq, Cv3WYZ9k5s, PalletTypeID);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		Transform2D transform2D = new Transform2D(App.AGV.kpDb49tlZJ().ArmPosture);
		Transform2D transform2D2 = new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
		Transform2D transform2D3 = new Transform2D(Cv3WYZ9k5s, 0.0, 0.0);
		Transform2D transform2D4 = transform2D.Inverse() * new Transform2D(QdDWWD0bLq) * transform2D2 * transform2D3.Inverse();
		TaskStepBase.JsGhcje9vS.Debug("expected pallet position:" + transform2D4.x);
		if (!D4uW0U0sHp.NqGVQWRX8Me(0.0 - transform2D4.x + Predefine.MoseQkpfFD().UnloadingOffset, out var ggjFDfUVdG53gBm95wm, out iiJW4Ggpst))
		{
			return;
		}
		ysoWrySrXn = ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)2);
		if (ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)1) && !ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)2))
		{
			UHShoAX75m();
		}
		else if (Breakdown)
		{
			if (!ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)1))
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748773, Emergency.Unrecoverable));
			}
			if (ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)2))
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748773, Emergency.Unrecoverable));
			}
		}
		else
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void BrnWPIHqBV(out double P_0)
	{
		D4uW0U0sHp.qawVQUZ0dhP(out P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__19))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__19(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double OthW9I6ilg()
	{
		return iiJW4Ggpst;
	}
}
