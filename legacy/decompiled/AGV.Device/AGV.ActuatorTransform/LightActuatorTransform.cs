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

public class LightActuatorTransform : ActuatorTransformBase
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__11 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__11(int _003C_003E1__state)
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
				_003C_003E2__current = OutputType.LightRightTwinkleG;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightTwinkleY;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightTwinkleR;
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftTwinkleG;
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftTwinkleY;
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftTwinkleR;
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightQuickG;
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightQuickY;
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightQuickR;
				_003C_003E1__state = 9;
				return true;
			case 9:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftQuickG;
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftQuickY;
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLiftQuickR;
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.FloodlightQuick;
				_003C_003E1__state = 13;
				return true;
			case 13:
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
			return new _003Cget_OutputTypes_003Ed__11(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CTransform_003Ed__14 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private OutputCode outputCode;

		public OutputCode _003C_003E3__outputCode;

		public LightActuatorTransform _003C_003E4__this;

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
		public _003CTransform_003Ed__14(int _003C_003E1__state)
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
			LightActuatorTransform lightActuatorTransform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				switch (outputCode.OutputType)
				{
				case OutputType.LightRightTwinkleG:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightG, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 1;
					return true;
				case OutputType.LightRightTwinkleY:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightY, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 2;
					return true;
				case OutputType.LightRightTwinkleR:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightR, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 3;
					return true;
				case OutputType.LightLiftTwinkleG:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftG, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 4;
					return true;
				case OutputType.LightLiftTwinkleY:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftY, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 5;
					return true;
				case OutputType.LightLiftTwinkleR:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftR, outputCode, lightActuatorTransform.TwinkleLoop);
					_003C_003E1__state = 6;
					return true;
				case OutputType.LightRightQuickG:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightG, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 7;
					return true;
				case OutputType.LightRightQuickY:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightY, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 8;
					return true;
				case OutputType.LightRightQuickR:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightRightR, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 9;
					return true;
				case OutputType.LightLiftQuickG:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftG, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 10;
					return true;
				case OutputType.LightLiftQuickY:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftY, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 11;
					return true;
				case OutputType.LightLiftQuickR:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.LightLeftR, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 12;
					return true;
				case OutputType.FloodlightQuick:
					_003C_003E2__current = lightActuatorTransform.hXTZ9kQa3l(OutputType.Floodlight, outputCode, lightActuatorTransform.QucikLoop);
					_003C_003E1__state = 13;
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
			case 5:
				_003C_003E1__state = -1;
				break;
			case 6:
				_003C_003E1__state = -1;
				break;
			case 7:
				_003C_003E1__state = -1;
				break;
			case 8:
				_003C_003E1__state = -1;
				break;
			case 9:
				_003C_003E1__state = -1;
				break;
			case 10:
				_003C_003E1__state = -1;
				break;
			case 11:
				_003C_003E1__state = -1;
				break;
			case 12:
				_003C_003E1__state = -1;
				break;
			case 13:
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
			_003CTransform_003Ed__14 _003CTransform_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTransform_003Ed__ = this;
			}
			else
			{
				_003CTransform_003Ed__ = new _003CTransform_003Ed__14(0)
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

	private static readonly int PiZZ2pIM9d;

	[CompilerGenerated]
	private int XpRZFfbLec;

	[CompilerGenerated]
	private int a0JZ8NgrX9;

	private int EYnZpGxOD3;

	[XmlAttribute]
	public int TwinkleLoop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XpRZFfbLec;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XpRZFfbLec = value;
		}
	}

	[XmlAttribute]
	public int QucikLoop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return a0JZ8NgrX9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			a0JZ8NgrX9 = value;
		}
	}

	protected internal override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__11(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LightActuatorTransform()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		TwinkleLoop = PiZZ2pIM9d;
		QucikLoop = PiZZ2pIM9d / 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh()
	{
		EYnZpGxOD3 = (EYnZpGxOD3 + 1) % TwinkleLoop;
		base.Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<OutputCode> Transform(OutputCode outputCode)
	{
		return new _003CTransform_003Ed__14(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__outputCode = outputCode
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private OutputCode hXTZ9kQa3l(OutputType P_0, OutputCode P_1, int P_2)
	{
		return new OutputCode
		{
			OutputType = P_0,
			IsEnabled = (P_1.IsEnabled && EYnZpGxOD3 >= P_2 / 2)
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LightActuatorTransform()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		PiZZ2pIM9d = 100;
	}
}
