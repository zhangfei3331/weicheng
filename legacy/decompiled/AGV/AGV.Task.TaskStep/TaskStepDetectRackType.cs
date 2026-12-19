using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Pallet;
using MyTLUWUsxXmGnjAX6up;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectRackType : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__21 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectRackType _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__21(int _003C_003E1__state)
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
			TaskStepDetectRackType taskStepDetectRackType = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.v0uJsNQsAf, taskStepDetectRackType.M8ErS2HQyp.ToString());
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
			_003CGetCompleteInformations_003Ed__21 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__21(0)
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

	private dZYoGQUMWRQX69ajyXf Bv2rV3oQuM;

	private int M8ErS2HQyp;

	private int k9WrFTh18v;

	private bool UoGrnhBbQS;

	[CompilerGenerated]
	private int ctcr77Z1MH;

	[CompilerGenerated]
	private float YS1rZf6KUv;

	[CompilerGenerated]
	private bool uZyrdgPNgx;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int TX1rvEDDN7()
	{
		return ctcr77Z1MH;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void mEJrMQTLuO(int P_0)
	{
		ctcr77Z1MH = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float kHsr1aODuN()
	{
		return YS1rZf6KUv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void cHErEaHGUU(float P_0)
	{
		YS1rZf6KUv = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool WPZrusPr4V()
	{
		return uZyrdgPNgx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void mDjrciK9dm(bool P_0)
	{
		uZyrdgPNgx = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectRackType()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		mEJrMQTLuO(-1);
		cHErEaHGUU(0.3f);
		Bv2rV3oQuM = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectRackType";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (WPZrusPr4V())
		{
			UoGrnhBbQS = true;
		}
		if (!UoGrnhBbQS)
		{
			UoGrnhBbQS = App.AGV.MotionControl.PZXVQrqcJZT() < (double)kHsr1aODuN();
		}
		if (!UoGrnhBbQS)
		{
			return;
		}
		Bv2rV3oQuM.RefreshWithLaserData();
		if (!Bv2rV3oQuM.IsCompleted())
		{
			return;
		}
		M8ErS2HQyp = Bv2rV3oQuM.BMXVQS5cPtZ();
		if (M8ErS2HQyp > -1)
		{
			UHShoAX75m();
			return;
		}
		k9WrFTh18v++;
		if (k9WrFTh18v > 3)
		{
			UHShoAX75m();
		}
		else
		{
			Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		base.DKeVVasMPR8();
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Detect.RackType");
			stringBuilder.Append(M8ErS2HQyp);
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__21))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__21(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		Bv2rV3oQuM.Reset();
		Bv2rV3oQuM.ULvVQEo7eHt(TX1rvEDDN7());
		M8ErS2HQyp = -1;
	}
}
