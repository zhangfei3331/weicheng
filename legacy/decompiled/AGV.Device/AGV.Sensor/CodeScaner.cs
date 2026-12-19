using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class CodeScaner : SensorBase, IItemsDisplay, ICodeScaner
{
	private SerialPort nKevuNs9R;

	[CompilerGenerated]
	private string cyhWdhCS9;

	[CompilerGenerated]
	private int S800GJKAA;

	[CompilerGenerated]
	private Parity hJOCr5YVl;

	[CompilerGenerated]
	private int CBataC6oy;

	[CompilerGenerated]
	private StopBits UN16pUpeK;

	[CompilerGenerated]
	private IEnumerable<string> wm9OnjrMT;

	[CompilerGenerated]
	private List<string> DhFYBkfab;

	[CompilerGenerated]
	private bool ghdIWT18K;

	private List<Regex> c6ll0oyh6;

	private static readonly byte[] EAWET8qfO;

	private bool FSfo2oisM;

	private DateTime yGMsYb2q2;

	private bool L7aioFJSl;

	private static readonly byte[] cZI5nmUcf;

	[XmlAttribute]
	public string PortName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cyhWdhCS9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cyhWdhCS9 = value;
		}
	}

	[XmlAttribute]
	public int BaudRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return S800GJKAA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			S800GJKAA = value;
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
			return hJOCr5YVl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			hJOCr5YVl = value;
		}
	}

	[XmlAttribute]
	public int DataBits
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CBataC6oy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			CBataC6oy = value;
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
			return UN16pUpeK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			UN16pUpeK = value;
		}
	}

	[XmlIgnore]
	public IEnumerable<string> Codes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wm9OnjrMT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			wm9OnjrMT = value;
		}
	}

	[XmlElement("Regex", typeof(string))]
	public List<string> RegexCollection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DhFYBkfab;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DhFYBkfab = value;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "扫码器";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = string.Concat(Codes);
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 1;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ghdIWT18K;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ghdIWT18K = value;
		}
	}

	[XmlIgnore]
	public bool Started
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return FSfo2oisM;
		}
	}

	public bool ScannedCompleted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (L7aioFJSl)
			{
				return true;
			}
			return DateTime.Now > yGMsYb2q2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CodeScaner()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
		BaudRate = 115200;
		Parity = (Parity)0;
		DataBits = 8;
		StopBits = (StopBits)1;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		Reset();
		c6ll0oyh6 = new List<Regex>();
		foreach (string item in RegexCollection)
		{
			c6ll0oyh6.Add(new Regex(item, RegexOptions.Compiled));
		}
		if (c6ll0oyh6.Count == 0)
		{
			c6ll0oyh6.Add(new Regex("<RESULT>([,;0-9a-zA-Z]*)</RESULT>", RegexOptions.Compiled));
		}
		nKevuNs9R = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
		nKevuNs9R.Open();
		nKevuNs9R.DataReceived += new SerialDataReceivedEventHandler(gL7KSHhoQ);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartScan()
	{
		nKevuNs9R.Write(EAWET8qfO, 0, EAWET8qfO.Length);
		yGMsYb2q2 = DateTime.Now.AddSeconds(3.0);
		FSfo2oisM = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		Codes = Enumerable.Empty<string>();
		L7aioFJSl = false;
		FSfo2oisM = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StopScan()
	{
		nKevuNs9R.Write(cZI5nmUcf, 0, cZI5nmUcf.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		if (nKevuNs9R.IsOpen)
		{
			nKevuNs9R.Close();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gL7KSHhoQ(object P_0, SerialDataReceivedEventArgs P_1)
	{
		Thread.Sleep(50);
		string text = nKevuNs9R.ReadExisting();
		SensorBase.LogInformation("CodeScaner", text);
		foreach (Regex item in c6ll0oyh6)
		{
			Match match = item.Match(text);
			if (match.Success)
			{
				L7aioFJSl = true;
				List<string> list = new List<string>();
				for (int i = 1; i < match.Groups.Count; i++)
				{
					list.Add(match.Groups[i].Value);
				}
				Codes = list;
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static CodeScaner()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		EAWET8qfO = Encoding.UTF8.GetBytes("<START/>");
		cZI5nmUcf = Encoding.UTF8.GetBytes("<STOP/>");
	}
}
