using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Actuator;
using AGV.Device.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.ActuatorTransform;

public abstract class MoveForkActuatorTransform : ActuatorTransformBase
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__20 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public MoveForkActuatorTransform _003C_003E4__this;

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
		public _003Cget_OutputTypes_003Ed__20(int _003C_003E1__state)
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
			MoveForkActuatorTransform moveForkActuatorTransform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = moveForkActuatorTransform.NDyZw3sqRT;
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
			_003Cget_OutputTypes_003Ed__20 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_OutputTypes_003Ed__20(0)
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
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CTransform_003Ed__23 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public MoveForkActuatorTransform _003C_003E4__this;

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
		public _003CTransform_003Ed__23(int _003C_003E1__state)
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
			MoveForkActuatorTransform moveForkActuatorTransform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = moveForkActuatorTransform.GetValveControleOutputCode();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OutputCode
				{
					OutputType = moveForkActuatorTransform.TransformedOutputType,
					Value = moveForkActuatorTransform.GetPolyValue(outputCode)
				};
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CTransform_003Ed__23 _003CTransform_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTransform_003Ed__ = this;
			}
			else
			{
				_003CTransform_003Ed__ = new _003CTransform_003Ed__23(0)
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
	private string uNIZkVD7Da;

	[CompilerGenerated]
	private double p7KZHa0PU8;

	[CompilerGenerated]
	private double[] XLdZgTTnnu;

	private bool cRUZaZIAo1;

	private OutputType NDyZw3sqRT;

	[CompilerGenerated]
	private OutputType Uy4Z1Ponxx;

	[XmlAttribute]
	public string Poly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return uNIZkVD7Da;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			uNIZkVD7Da = value;
		}
	}

	[XmlAttribute]
	public double Maxinum
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return p7KZHa0PU8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			p7KZHa0PU8 = value;
		}
	}

	protected double[] PolyCore
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XLdZgTTnnu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			XLdZgTTnnu = value;
		}
	}

	[XmlIgnore]
	protected OutputType TransformedOutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Uy4Z1Ponxx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Uy4Z1Ponxx = value;
		}
	}

	protected internal override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__20(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MoveForkActuatorTransform(OutputType outputType, bool postive)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		NDyZw3sqRT = outputType;
		cRUZaZIAo1 = postive;
		TransformedOutputType = OutputType.PumpMotorDA;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override bool CanTransformCore(OutputCode outputCode)
	{
		if (cRUZaZIAo1)
		{
			return outputCode.Value > 0.0;
		}
		return outputCode.Value < 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		PolyCore = PolyHelper.f4CZuIL3O(Poly);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<OutputCode> Transform(OutputCode outputCode)
	{
		return new _003CTransform_003Ed__23(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__outputCode = outputCode
		};
	}

	protected abstract OutputCode GetValveControleOutputCode();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double GetPolyValue(OutputCode value)
	{
		return Math.Min(PolyHelper.TA8jvUIXx(value.Value, PolyCore), Maxinum);
	}
}
