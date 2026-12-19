using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Pallet;
using AGV.Task;
using AGV.Task.TaskStep;
using F9KB2NUSoVWOhWQ1qTU;
using hNVhfoNY7cpAMwaF6Si;
using jthtLWUQLZgK3rC6ydD;

namespace yPfRmVi5lAYvvomh0th;

internal class XnWbGHiliiMiUOyHOyN : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__18 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public XnWbGHiliiMiUOyHOyN _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__18(int _003C_003E1__state)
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
			XnWbGHiliiMiUOyHOyN xnWbGHiliiMiUOyHOyN = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.JFSJGHm2xC, xnWbGHiliiMiUOyHOyN.kd24lrOoUJ.HasFlag((ggjFDfUVdG53gBm95wm)1).ToString());
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.NXiJv49LlY, xnWbGHiliiMiUOyHOyN.kd24lrOoUJ.HasFlag((ggjFDfUVdG53gBm95wm)2).ToString());
				_003C_003E1__state = 2;
				return true;
			case 2:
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
			_003CGetCompleteInformations_003Ed__18 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__18(0)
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

	private tlvPcuUmGSwsnZAA3bN NXB4qlZQCm;

	private ggjFDfUVdG53gBm95wm kd24lrOoUJ;

	private int mU845abxb8;

	private bool mLr4J9ek4Z;

	[CompilerGenerated]
	private float g7b42jG3rB;

	[CompilerGenerated]
	private double gWV4P0suj7;

	private Posture xL249etqnb;

	private double HIl4Xqrd4q;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float Tt84BtF7tR()
	{
		return g7b42jG3rB;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void ax24wKO3TK(float P_0)
	{
		g7b42jG3rB = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double a50434kZOo()
	{
		return gWV4P0suj7;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void E3H4OCFGE0(double P_0)
	{
		gWV4P0suj7 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public XnWbGHiliiMiUOyHOyN(Posture P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		xL249etqnb = P_0;
		HIl4Xqrd4q = P_1;
		ax24wKO3TK(0.3f);
		E3H4OCFGE0(0.0);
		NXB4qlZQCm = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectSpace";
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
		if (!mLr4J9ek4Z)
		{
			mLr4J9ek4Z = App.AGV.MotionControl.PZXVQrqcJZT() < (double)Tt84BtF7tR();
		}
		if (!mLr4J9ek4Z || !NXB4qlZQCm.NqGVQWRX8Me(a50434kZOo(), out kd24lrOoUJ, out var _))
		{
			return;
		}
		if (kd24lrOoUJ.HasFlag((ggjFDfUVdG53gBm95wm)1) || !kd24lrOoUJ.HasFlag((ggjFDfUVdG53gBm95wm)2))
		{
			UHShoAX75m();
			return;
		}
		mU845abxb8++;
		if (mU845abxb8 > 3)
		{
			UHShoAX75m();
		}
		else
		{
			Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__18))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__18(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		NXB4qlZQCm.Reset();
		NXB4qlZQCm.EV8VQNGEMw8(xL249etqnb, HIl4Xqrd4q, 0);
		kd24lrOoUJ = (ggjFDfUVdG53gBm95wm)0;
	}
}
