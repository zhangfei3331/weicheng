using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.ErrorCode;
using AGV.Pallet;
using SkVrtRUDyXgHLq3mD6S;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectGoodsHeightWhileLifting : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__17 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectGoodsHeightWhileLifting _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__17(int _003C_003E1__state)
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
			TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.UBsJFkbXIx, taskStepDetectGoodsHeightWhileLifting.ydsoPELesx.ToString());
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
			_003CGetCompleteInformations_003Ed__17 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__17(0)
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

	private u8l70xUokT0og36hK34 h60oJYxrh1;

	private double D1Do2AC3Fr;

	private double ydsoPELesx;

	private double ubCo9WE7Xu;

	private bool J17oXHmpSQ;

	private TaskStepMoveFork Na6o6awAnF;

	private double NpioLYqQ0b;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectGoodsHeightWhileLifting(double P_0, double P_1 = 0.0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		D1Do2AC3Fr = double.NaN;
		ydsoPELesx = double.NaN;
		base._002Ector();
		ubCo9WE7Xu = P_0;
		NpioLYqQ0b = P_1;
		h60oJYxrh1 = LiftPerceptionFunction.LiftPerception;
		Na6o6awAnF = new TaskStepMoveFork("Z", 0.0, 0.0, P_0, 0.0)
		{
			VelocityLimitOfZ = Predefine.KxHeEslDxB().ForkVelocityWhilePerception
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectGoodsHeightWhileLifting";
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
		J17oXHmpSQ = h60oJYxrh1.AcaVQBWhISe(out var num, out var d1Do2AC3Fr);
		if (J17oXHmpSQ)
		{
			Na6o6awAnF.cmwVVF4xjk0(_0020: true);
			D1Do2AC3Fr = d1Do2AC3Fr;
			ydsoPELesx = num;
		}
		Na6o6awAnF.s1MVV62bqXN();
		if (Na6o6awAnF.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (!J17oXHmpSQ)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.NotEnoughHeight, Emergency.Unrecoverable));
			return false;
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		J17oXHmpSQ = false;
		D1Do2AC3Fr = double.NaN;
		ydsoPELesx = double.NaN;
		h60oJYxrh1.Reset();
		h60oJYxrh1.BuVVQgJNik0();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ul2oOUNuCG()
	{
		return ydsoPELesx + NpioLYqQ0b;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double fejokc0oSc()
	{
		return ul2oOUNuCG() + Predefine.KxHeEslDxB().StorageHeightDifference;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double LJKoqbSOKB()
	{
		return ul2oOUNuCG() + Predefine.KxHeEslDxB().LoadingHeightDifference;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double jr4olfyffX()
	{
		return D1Do2AC3Fr;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__17))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__17(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void kpNo5Fwq6v(double P_0)
	{
		Na6o6awAnF.VelocityLimitOfZ = Math.Min(P_0, Na6o6awAnF.VelocityLimitOfZ);
	}
}
