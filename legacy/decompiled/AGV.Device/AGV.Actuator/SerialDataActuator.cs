using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class SerialDataActuator : ActuatorBase
{
	public class CodeAndData
	{
		[CompilerGenerated]
		private int jMf4MrUigO;

		[CompilerGenerated]
		private string s5R47fY0BJ;

		[XmlAttribute]
		public int Code
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return jMf4MrUigO;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				jMf4MrUigO = value;
			}
		}

		[XmlAttribute]
		public string Data
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return s5R47fY0BJ;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				s5R47fY0BJ = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public byte[] GetBytes()
		{
			byte[] array = new byte[Data.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = byte.Parse(Data.Substring(2 * i, 2), NumberStyles.HexNumber);
			}
			return array;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CodeAndData()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__33 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__33(int _003C_003E1__state)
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
				_003C_003E2__current = OutputType.SerialData;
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
			return new _003Cget_OutputTypes_003Ed__33(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	private SerialPort FlHSFNxJpT;

	private Thread OEAS83pm6L;

	[CompilerGenerated]
	private int tgHSpHIIN8;

	[CompilerGenerated]
	private string qZdSMwxRdm;

	[CompilerGenerated]
	private int kOkS7G1wSV;

	[CompilerGenerated]
	private Parity O2mSXb91Ib;

	[CompilerGenerated]
	private int FJdSksNw3F;

	[CompilerGenerated]
	private StopBits PuoSHr1cBy;

	[CompilerGenerated]
	private List<CodeAndData> nrjSgkrEfK;

	private Dictionary<int, byte[]> PUQSaFrIGT;

	private byte[] EgASwt5WHL;

	private byte[] baQS1P96ih;

	private bool S5eShjmTlH;

	[XmlAttribute]
	public int WriteInterval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tgHSpHIIN8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tgHSpHIIN8 = value;
		}
	}

	[XmlAttribute]
	public string PortName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qZdSMwxRdm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qZdSMwxRdm = value;
		}
	}

	[XmlAttribute]
	public int BaudRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return kOkS7G1wSV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			kOkS7G1wSV = value;
		}
	}

	[XmlAttribute]
	public Parity Parity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			return O2mSXb91Ib;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			O2mSXb91Ib = value;
		}
	}

	[XmlAttribute]
	public int DataBits
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FJdSksNw3F;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FJdSksNw3F = value;
		}
	}

	[XmlAttribute]
	public StopBits StopBits
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			return PuoSHr1cBy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			PuoSHr1cBy = value;
		}
	}

	[XmlElement("CodeAndData")]
	public List<CodeAndData> CodeAndDatas
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nrjSgkrEfK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nrjSgkrEfK = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__33(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SerialDataActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
		WriteInterval = 1000;
		BaudRate = 115200;
		Parity = (Parity)0;
		DataBits = 8;
		StopBits = (StopBits)1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		base.Config();
		FlHSFNxJpT = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
		FlHSFNxJpT.Open();
		PUQSaFrIGT = new Dictionary<int, byte[]>();
		foreach (CodeAndData codeAndData in CodeAndDatas)
		{
			PUQSaFrIGT.Add(codeAndData.Code, codeAndData.GetBytes());
		}
		OEAS83pm6L = new Thread(BRJS207b9P);
		OEAS83pm6L.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BRJS207b9P()
	{
		while (!S5eShjmTlH)
		{
			byte[] array = Interlocked.Exchange(ref baQS1P96ih, null);
			if (array != null)
			{
				FlHSFNxJpT.Write(array, 0, array.Length);
			}
			Thread.Sleep(WriteInterval);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		int key = (int)outputCode.Value;
		PUQSaFrIGT.TryGetValue(key, out EgASwt5WHL);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		base.Action();
		baQS1P96ih = EgASwt5WHL;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		S5eShjmTlH = true;
		OEAS83pm6L.Join();
		FlHSFNxJpT.Close();
	}
}
