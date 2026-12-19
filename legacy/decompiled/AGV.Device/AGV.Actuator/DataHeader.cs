using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class DataHeader : VirtualActuatorBase
{
	private static readonly int ppCjdSPbS6;

	[CompilerGenerated]
	private int ynkjfuOAC3;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ynkjfuOAC3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ynkjfuOAC3 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataHeader()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(ppCjdSPbS6);
		Length = ppCjdSPbS6;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
		for (int i = 0; i < base.Data.Length; i++)
		{
			base.Data[i] = 170;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DataHeader()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		ppCjdSPbS6 = 1;
	}
}
