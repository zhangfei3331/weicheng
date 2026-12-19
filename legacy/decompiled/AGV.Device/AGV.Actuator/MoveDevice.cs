using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class MoveDevice : ActuatorBase, IMoveDevice, IItemDevice, IItemsDisplay
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__41 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public MoveDevice _003C_003E4__this;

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
		public _003Cget_OutputTypes_003Ed__41(int _003C_003E1__state)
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
			MoveDevice moveDevice = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = moveDevice.zuamN4fncQ;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = moveDevice.f2iSzT1clI;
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
			_003Cget_OutputTypes_003Ed__41 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_OutputTypes_003Ed__41(0)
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
	private int VSMSik9nPD;

	[CompilerGenerated]
	private int etJS5GbNwt;

	[CompilerGenerated]
	private MoveFunction jdTSLoQDvC;

	[CompilerGenerated]
	private int cSWSBq9ube;

	[CompilerGenerated]
	private string omFSelXH5a;

	[CompilerGenerated]
	private string rl4SxxuypW;

	[CompilerGenerated]
	private bool bsySGXlQH3;

	private OutputType f2iSzT1clI;

	private OutputType zuamN4fncQ;

	private double[] Q2GmJKEkTZ;

	private double[] JsOm3wi3qK;

	[XmlIgnore]
	public double VelocityControl;

	[XmlIgnore]
	public int Value;

	[CompilerGenerated]
	private bool eyOmy0ZglE;

	[XmlAttribute]
	public int MaxControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VSMSik9nPD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VSMSik9nPD = value;
		}
	}

	[XmlIgnore]
	public int Still
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return etJS5GbNwt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			etJS5GbNwt = value;
		}
	}

	[XmlAttribute]
	public virtual MoveFunction Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jdTSLoQDvC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jdTSLoQDvC = value;
		}
	}

	[XmlAttribute]
	public int MinControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cSWSBq9ube;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cSWSBq9ube = value;
		}
	}

	[XmlAttribute]
	public string ForwardPoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return omFSelXH5a;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			omFSelXH5a = value;
		}
	}

	[XmlAttribute]
	public string BackwardPoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rl4SxxuypW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rl4SxxuypW = value;
		}
	}

	[XmlAttribute]
	public bool IsInt32
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bsySGXlQH3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bsySGXlQH3 = value;
		}
	}

	[XmlIgnore]
	public int DefaultControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Still;
		}
	}

	[XmlIgnore]
	public OutputType DefaultOutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return f2iSzT1clI;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__41(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "行走执行器" + Function;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = (double.IsNaN(VelocityControl) ? "NA" : VelocityControl.ToString("F3"));
			array[1] = Value.ToString();
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 2;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eyOmy0ZglE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eyOmy0ZglE = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MoveDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		f2iSzT1clI = OutputType.VelocityDA;
		zuamN4fncQ = OutputType.Velocity;
		base._002Ector(2);
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		if (IsInt32)
		{
			ResetDataLength(4);
		}
		switch (Function)
		{
		case MoveFunction.LF:
			zuamN4fncQ = OutputType.VelocityLF;
			f2iSzT1clI = OutputType.VelocityLFDA;
			break;
		case MoveFunction.RF:
			zuamN4fncQ = OutputType.VelocityRF;
			f2iSzT1clI = OutputType.VelocityRFDA;
			break;
		default:
			zuamN4fncQ = OutputType.Velocity;
			f2iSzT1clI = OutputType.VelocityDA;
			break;
		}
		Q2GmJKEkTZ = PolyHelper.f4CZuIL3O(ForwardPoly);
		JsOm3wi3qK = PolyHelper.f4CZuIL3O(BackwardPoly);
		int num = (int)PolyHelper.TA8jvUIXx(0.0, Q2GmJKEkTZ);
		int num2 = (int)PolyHelper.TA8jvUIXx(0.0, JsOm3wi3qK);
		Still = (num + num2) / 2;
		Value = Still;
		Clear();
		base.Config();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		int still = Still;
		if (outputCode.OutputType == f2iSzT1clI)
		{
			VelocityControl = double.NaN;
			still = (int)outputCode.Value;
		}
		else
		{
			if (outputCode.OutputType != zuamN4fncQ)
			{
				return false;
			}
			VelocityControl = outputCode.Value;
			still = Y6eSEEXrxA(outputCode.Value);
		}
		gI1SlytabJ(still);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		thCSoyLjQu(Still);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gI1SlytabJ(int P_0)
	{
		if (P_0 < MinControl)
		{
			P_0 = MinControl;
		}
		else if (P_0 > MaxControl)
		{
			P_0 = MaxControl;
		}
		Value = P_0;
		thCSoyLjQu(Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int Y6eSEEXrxA(double P_0)
	{
		if (P_0 == 0.0)
		{
			return Still;
		}
		if (P_0 > 0.0)
		{
			return (int)PolyHelper.TA8jvUIXx(P_0, Q2GmJKEkTZ);
		}
		return (int)PolyHelper.TA8jvUIXx(P_0, JsOm3wi3qK);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void thCSoyLjQu(int P_0)
	{
		if (IsInt32)
		{
			base.ByteData.Write(0, P_0);
		}
		else
		{
			base.ByteData.Write(0, (short)P_0);
		}
	}
}
