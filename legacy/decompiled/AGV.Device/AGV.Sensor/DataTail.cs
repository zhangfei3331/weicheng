using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class DataTail : DataSensor
{
	private static readonly int yrJq1LFIKI;

	[CompilerGenerated]
	private int ASNqhOrfrB;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ASNqhOrfrB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ASNqhOrfrB = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataTail()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(yrJq1LFIKI);
		Length = yrJq1LFIKI;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Check()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DataTail()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		yrJq1LFIKI = 1;
	}
}
