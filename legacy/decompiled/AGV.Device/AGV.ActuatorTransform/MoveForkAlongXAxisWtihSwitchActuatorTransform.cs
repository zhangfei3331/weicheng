using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Actuator;
using vtkmKOytRNBvqhRD8P;

namespace AGV.ActuatorTransform;

public class MoveForkAlongXAxisWtihSwitchActuatorTransform : ActuatorTransformBase
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__6 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__6(int _003C_003E1__state)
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
				_003C_003E2__current = OutputType.LiftMoveX;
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
			return new _003Cget_OutputTypes_003Ed__6(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CTransform_003Ed__7 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private OutputCode outputCode;

		public OutputCode _003C_003E3__outputCode;

		public MoveForkAlongXAxisWtihSwitchActuatorTransform _003C_003E4__this;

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
		public _003CTransform_003Ed__7(int _003C_003E1__state)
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
			int num = _003C_003E1__state;
			MoveForkAlongXAxisWtihSwitchActuatorTransform moveForkAlongXAxisWtihSwitchActuatorTransform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (outputCode.Value > 0.0)
				{
					if (double.IsNaN(moveForkAlongXAxisWtihSwitchActuatorTransform.SlowSpeed) || Math.Abs(outputCode.Value) > Math.Abs(moveForkAlongXAxisWtihSwitchActuatorTransform.SlowSpeed))
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.ForkForward,
							IsEnabled = true
						};
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.ForkForwardSlowly,
						IsEnabled = true
					};
					_003C_003E1__state = 2;
					return true;
				}
				if (outputCode.Value < 0.0)
				{
					if (double.IsNaN(moveForkAlongXAxisWtihSwitchActuatorTransform.SlowSpeed) || Math.Abs(outputCode.Value) > Math.Abs(moveForkAlongXAxisWtihSwitchActuatorTransform.SlowSpeed))
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.ForkBackward,
							IsEnabled = true
						};
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.ForkBackwardSlowly,
						IsEnabled = true
					};
					_003C_003E1__state = 4;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			case 4:
				_003C_003E1__state = -1;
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CTransform_003Ed__7 _003CTransform_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTransform_003Ed__ = this;
			}
			else
			{
				_003CTransform_003Ed__ = new _003CTransform_003Ed__7(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CTransform_003Ed__.outputCode = _003C_003E3__outputCode;
			return _003CTransform_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputCode>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private double fBHZDSNOZ4;

	[XmlAttribute]
	public double SlowSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fBHZDSNOZ4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			fBHZDSNOZ4 = value;
		}
	}

	protected internal override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__6(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MoveForkAlongXAxisWtihSwitchActuatorTransform()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		SlowSpeed = double.NaN;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<OutputCode> Transform(OutputCode outputCode)
	{
		return new _003CTransform_003Ed__7(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__outputCode = outputCode
		};
	}
}
