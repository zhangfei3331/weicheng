using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Actuator;
using vtkmKOytRNBvqhRD8P;

namespace AGV.ActuatorTransform;

public class SoundPlayerActuatorTransform : ActuatorTransformBase
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__2 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__2(int _003C_003E1__state)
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
				_003C_003E2__current = OutputType.PlaySound;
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
			return new _003Cget_OutputTypes_003Ed__2(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CTransform_003Ed__3 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private OutputCode outputCode;

		public OutputCode _003C_003E3__outputCode;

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
		public _003CTransform_003Ed__3(int _003C_003E1__state)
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
			{
				_003C_003E1__state = -1;
				double value = outputCode.Value;
				if (value <= 2.0)
				{
					if (value == 1.0)
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.PlaySound1,
							IsEnabled = true
						};
						_003C_003E1__state = 1;
						return true;
					}
					if (value == 2.0)
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.PlaySound1,
							IsEnabled = false
						};
						_003C_003E1__state = 5;
						return true;
					}
				}
				else
				{
					if (value == 3.0)
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.PlaySound1,
							IsEnabled = false
						};
						_003C_003E1__state = 9;
						return true;
					}
					if (value == 4.0)
					{
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.PlaySound1,
							IsEnabled = false
						};
						_003C_003E1__state = 13;
						return true;
					}
				}
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound1,
					IsEnabled = false
				};
				_003C_003E1__state = 17;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound2,
					IsEnabled = false
				};
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound3,
					IsEnabled = false
				};
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound4,
					IsEnabled = false
				};
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				break;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound2,
					IsEnabled = true
				};
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound3,
					IsEnabled = false
				};
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound4,
					IsEnabled = false
				};
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				break;
			case 9:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound2,
					IsEnabled = false
				};
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound3,
					IsEnabled = true
				};
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound4,
					IsEnabled = false
				};
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				break;
			case 13:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound2,
					IsEnabled = false
				};
				_003C_003E1__state = 14;
				return true;
			case 14:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound3,
					IsEnabled = false
				};
				_003C_003E1__state = 15;
				return true;
			case 15:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound4,
					IsEnabled = true
				};
				_003C_003E1__state = 16;
				return true;
			case 16:
				_003C_003E1__state = -1;
				break;
			case 17:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound2,
					IsEnabled = false
				};
				_003C_003E1__state = 18;
				return true;
			case 18:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound3,
					IsEnabled = false
				};
				_003C_003E1__state = 19;
				return true;
			case 19:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.PlaySound4,
					IsEnabled = false
				};
				_003C_003E1__state = 20;
				return true;
			case 20:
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
			_003CTransform_003Ed__3 _003CTransform_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTransform_003Ed__ = this;
			}
			else
			{
				_003CTransform_003Ed__ = new _003CTransform_003Ed__3(0);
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

	protected internal override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__2(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SoundPlayerActuatorTransform()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<OutputCode> Transform(OutputCode outputCode)
	{
		return new _003CTransform_003Ed__3(-2)
		{
			_003C_003E3__outputCode = outputCode
		};
	}
}
