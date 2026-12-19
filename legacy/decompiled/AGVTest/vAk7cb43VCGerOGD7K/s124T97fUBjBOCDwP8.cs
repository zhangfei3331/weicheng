using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV;
using AGV.LoopTransactor;
using AGVTest.LoopTransactor;
using ExdH0YjEWlhtWMuY6m;

namespace vAk7cb43VCGerOGD7K;

internal static class s124T97fUBjBOCDwP8
{
	[CompilerGenerated]
	private sealed class _003CCreateLoopTransactors_003Ed__0 : IEnumerable<ILoopTransactor>, IEnumerable, IEnumerator<ILoopTransactor>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ILoopTransactor _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		ILoopTransactor IEnumerator<ILoopTransactor>.Current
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
		public _003CCreateLoopTransactors_003Ed__0(int _003C_003E1__state)
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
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
				_003C_003E2__current = new AutoDataLogger();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new SteeringCalibration();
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
		IEnumerator<ILoopTransactor> IEnumerable<ILoopTransactor>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003CCreateLoopTransactors_003Ed__0(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ILoopTransactor>)this).GetEnumerator();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CCreateLoopTransactors_003Ed__0))]
	public static IEnumerable<ILoopTransactor> CMvtLVxeeC()
	{
		return new _003CCreateLoopTransactors_003Ed__0(-2);
	}
}
