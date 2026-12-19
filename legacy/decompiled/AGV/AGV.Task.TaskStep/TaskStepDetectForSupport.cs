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

internal class TaskStepDetectForSupport : TaskStepBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__14 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectForSupport _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__14(int _003C_003E1__state)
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
			TaskStepDetectForSupport taskStepDetectForSupport = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.NXiJv49LlY, taskStepDetectForSupport.O4KLrcBX4U.ToString());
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
			_003CGetCompleteInformations_003Ed__14 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__14(0)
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

	private tlvPcuUmGSwsnZAA3bN PibL0ptLpq;

	private bool O4KLrcBX4U;

	[CompilerGenerated]
	private int EAoLoQavcq;

	private double dePLDHWbvV;

	private Posture QZcL4RvavT;

	private double JheLhe4kVm;

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EAoLoQavcq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EAoLoQavcq = eAoLoQavcq;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForSupport(Posture P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		QZcL4RvavT = P_0;
		JheLhe4kVm = P_1;
		PibL0ptLpq = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectForSupport";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		dePLDHWbvV = double.NaN;
		if (PalletTypeID < 0)
		{
			PalletTypeID = 0;
		}
		PibL0ptLpq.Reset();
		if (PalletTypeID < 0)
		{
			PalletTypeID = 0;
		}
		PibL0ptLpq.EV8VQNGEMw8(QZcL4RvavT, JheLhe4kVm, PalletTypeID);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		Transform2D transform2D = new Transform2D(App.AGV.kpDb49tlZJ().ArmPosture);
		Transform2D transform2D2 = new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
		Transform2D transform2D3 = new Transform2D(JheLhe4kVm, 0.0, 0.0);
		Transform2D transform2D4 = transform2D.Inverse() * new Transform2D(QZcL4RvavT) * transform2D2 * transform2D3.Inverse();
		TaskStepBase.JsGhcje9vS.Debug("expected pallet position:" + transform2D4.x);
		if (PibL0ptLpq.NqGVQWRX8Me(0.0 - transform2D4.x + Predefine.MoseQkpfFD().UnloadingOffset, out var ggjFDfUVdG53gBm95wm, out dePLDHWbvV))
		{
			O4KLrcBX4U = ggjFDfUVdG53gBm95wm.HasFlag((ggjFDfUVdG53gBm95wm)2);
			if (!O4KLrcBX4U)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(36700191, Emergency.Unrecoverable));
			}
			else
			{
				UHShoAX75m();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void GDxLXHd76S(out double P_0)
	{
		PibL0ptLpq.qawVQUZ0dhP(out P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__14))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__14(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double pX1L6Kis02()
	{
		return dePLDHWbvV;
	}
}
