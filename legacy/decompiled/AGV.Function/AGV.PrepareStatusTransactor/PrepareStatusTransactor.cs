using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Sensor;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PrepareStatusTransactor;

public class PrepareStatusTransactor
{
	[CompilerGenerated]
	private sealed class _003CGetSpecificOutputCode_003Ed__5 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		OutputCode IEnumerator<OutputCode>.Current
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
		public _003CGetSpecificOutputCode_003Ed__5(int _003C_003E1__state)
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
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
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.DriversEnable,
					IsEnabled = true
				};
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.CameraLedUp,
					IsEnabled = true
				};
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.CameraLedDown,
					IsEnabled = true
				};
				_003C_003E1__state = 3;
				return true;
			case 3:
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003CGetSpecificOutputCode_003Ed__5(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputCode>)this).GetEnumerator();
		}
	}

	private bool ngaHaPbWc;

	private int WtQIw3lJo;

	private SwitchSencer qTPe0D9Pe;

	public bool Confirmed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ngaHaPbWc;
		}
	}

	public virtual string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PrepareStatusTransactor()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
		qTPe0D9Pe = SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual bool Initialize()
	{
		if (qTPe0D9Pe.StopReset)
		{
			WtQIw3lJo = 0;
		}
		if (WtQIw3lJo < 200)
		{
			WtQIw3lJo++;
		}
		else
		{
			List<OutputCode> list = new List<OutputCode>();
			if (ngaHaPbWc && qTPe0D9Pe.SteeringCoderError)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.StreeingCoderReset,
					IsEnabled = true
				});
			}
			if (ngaHaPbWc && qTPe0D9Pe.MotorError)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.MotorReset,
					IsEnabled = true
				});
			}
			if (ngaHaPbWc && qTPe0D9Pe.HeightCoderError)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.HeightCoderReset,
					IsEnabled = true
				});
			}
			ActuatorManager.Manager.MakeOutput(list);
			ngaHaPbWc = false;
		}
		if (!qTPe0D9Pe.MotorError && !qTPe0D9Pe.SteeringCoderError)
		{
			return !qTPe0D9Pe.HeightCoderError;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetSpecificOutputCode_003Ed__5))]
	public virtual IEnumerable<OutputCode> GetSpecificOutputCode()
	{
		return new _003CGetSpecificOutputCode_003Ed__5(-2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Confirm()
	{
		ngaHaPbWc = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PrepareStatusTransactor Create(string name)
	{
		return new PrepareStatusTransactor();
	}
}
