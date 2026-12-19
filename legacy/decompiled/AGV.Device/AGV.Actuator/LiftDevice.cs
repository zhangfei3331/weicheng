using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class LiftDevice : ForkDevice
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__17 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__17(int _003C_003E1__state)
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
				_003C_003E2__current = OutputType.LiftMoveZ;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LiftMoveZDA;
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
		IEnumerator<OutputType> IEnumerable<OutputType>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003Cget_OutputTypes_003Ed__17(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private string IccS6yW11f;

	[CompilerGenerated]
	private string uacSOVJHC6;

	private double[] buqSYA1cTr;

	private double[] nfZSId2Epu;

	[XmlIgnore]
	public override ForkChannel Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ForkChannel.Z;
		}
	}

	[XmlIgnore]
	public override OutputType DefaultOutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OutputType.LiftMoveZDA;
		}
	}

	[XmlAttribute]
	public string LiftUpPoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return IccS6yW11f;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			IccS6yW11f = value;
		}
	}

	[XmlAttribute]
	public string LiftDownPoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return uacSOVJHC6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			uacSOVJHC6 = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__17(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LiftDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.MaxChange = 100000000;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		Clear();
		buqSYA1cTr = PolyHelper.f4CZuIL3O(LiftUpPoly);
		nfZSId2Epu = PolyHelper.f4CZuIL3O(LiftDownPoly);
		base.Still = (short)((buqSYA1cTr.Last() + nfZSId2Epu.Last()) / 2.0);
		Value = base.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		short still = base.Still;
		if (outputCode.OutputType == OutputType.LiftMoveZDA)
		{
			VelocityControl = double.NaN;
			still = (short)outputCode.Value;
		}
		else
		{
			if (outputCode.OutputType != OutputType.LiftMoveZ)
			{
				return false;
			}
			VelocityControl = outputCode.Value;
			still = PvESt3ADwH(outputCode.Value);
		}
		QoCSCslaLc(still);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		Write(base.Still);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QoCSCslaLc(short P_0)
	{
		if (P_0 > base.MaxControl)
		{
			P_0 = (short)base.MaxControl;
		}
		else if (P_0 < base.MinControl)
		{
			P_0 = (short)base.MinControl;
		}
		int value = P_0 - Value;
		if (Math.Abs(value) > base.MaxChange)
		{
			Value += (short)(base.MaxChange * Math.Sign(value));
		}
		else
		{
			Value = P_0;
		}
		Write(Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private short PvESt3ADwH(double P_0)
	{
		if (P_0 == 0.0)
		{
			return base.Still;
		}
		if (P_0 > 0.0)
		{
			return (short)PolyHelper.TA8jvUIXx(P_0, buqSYA1cTr);
		}
		return (short)PolyHelper.TA8jvUIXx(P_0, nfZSId2Epu);
	}
}
