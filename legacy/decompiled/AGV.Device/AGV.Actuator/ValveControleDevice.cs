using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class ValveControleDevice : ActuatorBase
{
	public enum ValveSelect
	{
		LiftStill,
		LiftUp,
		LiftDown,
		LiftLeft,
		LiftRight,
		LiftForward,
		LiftBackward,
		LiftForerake,
		LiftRetroversion
	}

	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__12 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		OutputType IEnumerator<OutputType>.Current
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
		public _003Cget_OutputTypes_003Ed__12(int _003C_003E1__state)
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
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
				_003C_003E2__current = OutputType.ValveChannel;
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
		IEnumerator<OutputType> IEnumerable<OutputType>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003Cget_OutputTypes_003Ed__12(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__12(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode zaGZqKH8NM()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftUp);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode qYgZPw0xOe()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftDown);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode DIiZQXR5f9()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftLeft);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode TdEZSCKDPa()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftRight);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode w9ZZmvlSKR()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftForward);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode vVHZjD0L5W()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftBackward);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode aMrZZ7C3Ti()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftForerake);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static OutputCode CUcZ4Uk2y9()
	{
		return NJ7ZTVtWW0(ValveSelect.LiftRetroversion);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static OutputCode NJ7ZTVtWW0(ValveSelect P_0)
	{
		return new OutputCode
		{
			OutputType = OutputType.ValveChannel,
			Value = (double)P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ValveControleDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		switch ((ValveSelect)(int)outputCode.Value)
		{
		case ValveSelect.LiftUp:
			base.ByteData.Write(0, (short)128);
			break;
		case ValveSelect.LiftDown:
			base.ByteData.Write(0, (short)64);
			break;
		case ValveSelect.LiftBackward:
			base.ByteData.Write(0, (short)32);
			break;
		case ValveSelect.LiftForward:
			base.ByteData.Write(0, (short)16);
			break;
		case ValveSelect.LiftRight:
			base.ByteData.Write(0, (short)4);
			break;
		case ValveSelect.LiftLeft:
			base.ByteData.Write(0, (short)8);
			break;
		case ValveSelect.LiftForerake:
			base.ByteData.Write(0, (short)2);
			break;
		case ValveSelect.LiftRetroversion:
			base.ByteData.Write(0, (short)1);
			break;
		default:
			base.ByteData.Write(0, (short)0);
			break;
		}
		return true;
	}
}
