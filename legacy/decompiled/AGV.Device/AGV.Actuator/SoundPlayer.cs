using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class SoundPlayer : ActuatorBase
{
	public class CodeAndSound
	{
		[CompilerGenerated]
		private int GTM4XQNjtE;

		[CompilerGenerated]
		private bool Jl14k6fQAS;

		[CompilerGenerated]
		private string OT44HfMIFf;

		[XmlAttribute]
		public int Code
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return GTM4XQNjtE;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				GTM4XQNjtE = value;
			}
		}

		[XmlAttribute]
		public bool PalyOneTime
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return Jl14k6fQAS;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				Jl14k6fQAS = value;
			}
		}

		[XmlAttribute]
		public string SoundFile
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return OT44HfMIFf;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				OT44HfMIFf = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public CodeAndSound()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__13 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__13(int _003C_003E1__state)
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
			return new _003Cget_OutputTypes_003Ed__13(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	private CodeAndSound lKlSrswULi;

	private CodeAndSound n9XSR97vba;

	private Thread u3pSKnjuaF;

	private int YsFSbWVygw;

	[CompilerGenerated]
	private List<CodeAndSound> xmbSvwe4S7;

	private bool kQYSWXbtRa;

	private Dictionary<int, CodeAndSound> g7PS0ZoO7y;

	[XmlElement("CodeAndSound")]
	public List<CodeAndSound> CodeAndSounds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xmbSvwe4S7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xmbSvwe4S7 = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__13(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SoundPlayer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		g7PS0ZoO7y = new Dictionary<int, CodeAndSound>();
		foreach (CodeAndSound codeAndSound in CodeAndSounds)
		{
			g7PS0ZoO7y.Add(codeAndSound.Code, codeAndSound);
		}
		u3pSKnjuaF = new Thread(eNISfCGFQn);
		u3pSKnjuaF.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		if (outputCode.OutputType == OutputType.PlaySound)
		{
			int num = (int)outputCode.Value;
			if (YsFSbWVygw <= 255 || num > 255)
			{
				YsFSbWVygw = num;
				g7PS0ZoO7y.TryGetValue(num, out lKlSrswULi);
			}
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		YsFSbWVygw = -1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		kQYSWXbtRa = true;
		u3pSKnjuaF.Join();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		base.Action();
		n9XSR97vba = lKlSrswULi;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void eNISfCGFQn(object P_0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		CodeAndSound codeAndSound = null;
		SoundPlayer val = new SoundPlayer();
		while (!kQYSWXbtRa)
		{
			if (codeAndSound != n9XSR97vba)
			{
				codeAndSound = n9XSR97vba;
				val.Stop();
				if (codeAndSound != null && File.Exists(codeAndSound.SoundFile))
				{
					val.SoundLocation = codeAndSound.SoundFile;
					val.Load();
					if (codeAndSound.PalyOneTime)
					{
						val.Play();
					}
					else
					{
						val.PlayLooping();
					}
				}
			}
			else
			{
				Thread.Sleep(100);
			}
		}
	}
}
