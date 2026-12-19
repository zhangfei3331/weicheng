using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VirtualCodeScanner : DataSensor, ICodeScaner
{
	[CompilerGenerated]
	private string aUoyC4hMpY;

	[CompilerGenerated]
	private IEnumerable<string> LCEytOM9GK;

	[CompilerGenerated]
	private bool reLy6cPEr5;

	[XmlAttribute]
	public string CodesFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aUoyC4hMpY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aUoyC4hMpY = value;
		}
	}

	[XmlIgnore]
	public IEnumerable<string> Codes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LCEytOM9GK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			LCEytOM9GK = value;
		}
	}

	[XmlIgnore]
	public bool ScannedCompleted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Codes.Any();
		}
	}

	[XmlIgnore]
	public bool Started
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return reLy6cPEr5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			reLy6cPEr5 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VirtualCodeScanner()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		Started = false;
		Codes = Enumerable.Empty<string>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StartScan()
	{
		Started = true;
		if (File.Exists(CodesFile))
		{
			Codes = File.ReadAllLines(CodesFile);
		}
		else
		{
			Codes = Enumerable.Empty<string>();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StopScan()
	{
		Started = false;
	}
}
