using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using AGV.Geometry;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class SteeringDevice : ActuatorBase, IItemDevice, IItemsDisplay
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__41 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public SteeringDevice _003C_003E4__this;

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
			SteeringDevice steeringDevice = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = steeringDevice.roAjCrqPvt;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = steeringDevice.UX0j0xgmbx;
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

	private OutputType UX0j0xgmbx;

	private OutputType roAjCrqPvt;

	[XmlIgnore]
	private double Drujt04NxH;

	[CompilerGenerated]
	private int tLnj6SM2o8;

	[CompilerGenerated]
	private int tRrjOrhB5V;

	[CompilerGenerated]
	private int BK5jYWUiPC;

	[CompilerGenerated]
	private int zlsjIWC0Lr;

	[CompilerGenerated]
	private string vsmjl1nhG2;

	[CompilerGenerated]
	private bool OtOjEo1d9E;

	[CompilerGenerated]
	private SteeringFunction OI9jotKmqn;

	[XmlIgnore]
	private int PStjsEbh8e;

	private double[] pBrji7AxuZ;

	[CompilerGenerated]
	private bool yjQj5RdHpZ;

	[XmlIgnore]
	public int DefaultControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Middle;
		}
	}

	[XmlIgnore]
	public OutputType DefaultOutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return UX0j0xgmbx;
		}
	}

	[XmlAttribute]
	public int MaxChange
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tLnj6SM2o8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tLnj6SM2o8 = value;
		}
	}

	[XmlAttribute]
	public int MaxControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tRrjOrhB5V;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tRrjOrhB5V = value;
		}
	}

	[XmlIgnore]
	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BK5jYWUiPC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			BK5jYWUiPC = value;
		}
	}

	[XmlAttribute]
	public int MinControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zlsjIWC0Lr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zlsjIWC0Lr = value;
		}
	}

	[XmlAttribute]
	public string Poly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vsmjl1nhG2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vsmjl1nhG2 = value;
		}
	}

	[XmlAttribute]
	public bool Is32Bit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OtOjEo1d9E;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OtOjEo1d9E = value;
		}
	}

	[XmlAttribute]
	public virtual SteeringFunction Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OI9jotKmqn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OI9jotKmqn = value;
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
			return "转向执行器" + Function;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = (double.IsNaN(Drujt04NxH) ? "NA" : Drujt04NxH.ToString("F3"));
			array[1] = PStjsEbh8e.ToString();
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
			return yjQj5RdHpZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yjQj5RdHpZ = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SteeringDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		UX0j0xgmbx = OutputType.SteeringDA;
		roAjCrqPvt = OutputType.Steering;
		Drujt04NxH = double.NaN;
		base._002Ector(2);
		MaxChange = 100000000;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		if (Is32Bit)
		{
			ResetDataLength(4);
		}
		pBrji7AxuZ = PolyHelper.f4CZuIL3O(Poly);
		Middle = cHCjbewcIJ(0.0);
		PStjsEbh8e = Middle;
		base.Config();
		switch (Function)
		{
		case SteeringFunction.LF:
			roAjCrqPvt = OutputType.SteeringLF;
			UX0j0xgmbx = OutputType.SteeringLFDA;
			break;
		case SteeringFunction.RF:
			roAjCrqPvt = OutputType.SteeringRF;
			UX0j0xgmbx = OutputType.SteeringRFDA;
			break;
		case SteeringFunction.LR:
			roAjCrqPvt = OutputType.SteeringLR;
			UX0j0xgmbx = OutputType.SteeringLRDA;
			break;
		case SteeringFunction.RR:
			roAjCrqPvt = OutputType.SteeringRR;
			UX0j0xgmbx = OutputType.SteeringRRDA;
			break;
		default:
			roAjCrqPvt = OutputType.Steering;
			UX0j0xgmbx = OutputType.SteeringDA;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		int middle = Middle;
		if (outputCode.OutputType == UX0j0xgmbx)
		{
			Drujt04NxH = double.NaN;
			middle = (int)outputCode.Value;
		}
		else
		{
			if (outputCode.OutputType != roAjCrqPvt)
			{
				return false;
			}
			double num = (Drujt04NxH = Utils.RoundToPI(outputCode.Value));
			if (num > Math.PI / 2.0)
			{
				num = Math.PI / 2.0;
			}
			else if (num < -Math.PI / 2.0)
			{
				num = -Math.PI / 2.0;
			}
			middle = cHCjbewcIJ(num);
		}
		ka2jKFAnVF(middle);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		gI9jvwNyPo(Middle);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ka2jKFAnVF(int P_0)
	{
		if (P_0 > MaxControl)
		{
			P_0 = MaxControl;
		}
		else if (P_0 < MinControl)
		{
			P_0 = MinControl;
		}
		if (Math.Abs(PStjsEbh8e - P_0) > MaxChange)
		{
			P_0 = ((PStjsEbh8e <= P_0) ? ((short)(PStjsEbh8e + MaxChange)) : ((short)(PStjsEbh8e - MaxChange)));
		}
		PStjsEbh8e = P_0;
		gI9jvwNyPo(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int cHCjbewcIJ(double P_0)
	{
		return (int)PolyHelper.TA8jvUIXx(P_0, pBrji7AxuZ);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gI9jvwNyPo(int P_0)
	{
		if (Is32Bit)
		{
			base.ByteData.Write(0, P_0);
		}
		else
		{
			base.ByteData.Write(0, (short)P_0);
		}
	}
}
