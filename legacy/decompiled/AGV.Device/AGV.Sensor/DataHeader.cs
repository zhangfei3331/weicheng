using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class DataHeader : DataSensor
{
	private static readonly int z6PqatolFB;

	[CompilerGenerated]
	private int eiNqwR2n8B;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eiNqwR2n8B;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eiNqwR2n8B = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataHeader()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(z6PqatolFB);
		Length = z6PqatolFB;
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
	static DataHeader()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		z6PqatolFB = 1;
	}
}
