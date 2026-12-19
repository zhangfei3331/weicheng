using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class SerialSoundPlayer : ActuatorBase
{
	public class SoundAndData
	{
		[CompilerGenerated]
		private int Nuq489PbTB;

		[CompilerGenerated]
		private string uDZ4p0GlfP;

		[XmlAttribute]
		public int Sound
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return Nuq489PbTB;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				Nuq489PbTB = value;
			}
		}

		[XmlAttribute]
		public string Data
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return uDZ4p0GlfP;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				uDZ4p0GlfP = value;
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
		public SoundAndData()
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
			return new _003Cget_OutputTypes_003Ed__33(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	private SerialPort aZ3SU5qewE;

	private Thread kcsSc5LkNB;

	[CompilerGenerated]
	private int PkeSqeH2Pk;

	[CompilerGenerated]
	private string DYPSPZ6NDw;

	[CompilerGenerated]
	private int qBbSQkyFAR;

	[CompilerGenerated]
	private Parity S0bSS6fSqS;

	[CompilerGenerated]
	private int OfTSmXlMD6;

	[CompilerGenerated]
	private StopBits tpaSjUsPOk;

	[CompilerGenerated]
	private List<SoundAndData> enHSZN7GaU;

	private Dictionary<int, byte[]> F9WS4QW1T9;

	private byte[] QBvSTGQ7EP;

	private byte[] buBSVapEUj;

	private int uXYSDAW323;

	private bool i1dS9TuWy2;

	[XmlAttribute]
	public int WriteInterval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PkeSqeH2Pk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PkeSqeH2Pk = value;
		}
	}

	[XmlAttribute]
	public string PortName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DYPSPZ6NDw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DYPSPZ6NDw = value;
		}
	}

	[XmlAttribute]
	public int BaudRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qBbSQkyFAR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qBbSQkyFAR = value;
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
			return S0bSS6fSqS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			S0bSS6fSqS = value;
		}
	}

	[XmlAttribute]
	public int DataBits
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OfTSmXlMD6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OfTSmXlMD6 = value;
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
			return tpaSjUsPOk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			tpaSjUsPOk = value;
		}
	}

	[XmlElement("SoundAndData")]
	public List<SoundAndData> CodeAndDatas
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return enHSZN7GaU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			enHSZN7GaU = value;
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
	public SerialSoundPlayer()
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		base.Config();
		F9WS4QW1T9 = new Dictionary<int, byte[]>();
		aZ3SU5qewE = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
		try
		{
			aZ3SU5qewE.Open();
		}
		catch (Exception ex)
		{
			i1dS9TuWy2 = true;
			MessageBox.Show("无法打开串口，请检查。错误：" + ex.ToString());
			return;
		}
		foreach (SoundAndData codeAndData in CodeAndDatas)
		{
			F9WS4QW1T9.Add(codeAndData.Sound, codeAndData.GetBytes());
		}
		kcsSc5LkNB = new Thread(n6hS3HBAkW);
		kcsSc5LkNB.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void n6hS3HBAkW()
	{
		while (!i1dS9TuWy2)
		{
			byte[] array = Interlocked.Exchange(ref buBSVapEUj, null);
			if (array != null)
			{
				aZ3SU5qewE.Write(array, 0, array.Length);
			}
			Thread.Sleep(WriteInterval);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		if (outputCode.OutputType == OutputType.PlaySound && tfFSy96hPb((int)outputCode.Value))
		{
			int num = (int)outputCode.Value;
			if (uXYSDAW323 <= 255 || num > 255)
			{
				uXYSDAW323 = num;
				F9WS4QW1T9.TryGetValue(num, out QBvSTGQ7EP);
			}
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool tfFSy96hPb(int P_0)
	{
		return F9WS4QW1T9.ContainsKey(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		base.Action();
		buBSVapEUj = QBvSTGQ7EP;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		uXYSDAW323 = -1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		if (!i1dS9TuWy2)
		{
			i1dS9TuWy2 = true;
			kcsSc5LkNB.Join();
			if (F9WS4QW1T9.TryGetValue(0, out var value))
			{
				aZ3SU5qewE.Write(value, 0, value.Length);
			}
			aZ3SU5qewE.Close();
		}
	}
}
