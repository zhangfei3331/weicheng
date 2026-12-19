using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class DataTail : VirtualActuatorBase
{
	private static readonly int oUJjrbtQcF;

	[CompilerGenerated]
	private int qE4jRWq3bJ;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qE4jRWq3bJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qE4jRWq3bJ = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataTail()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(oUJjrbtQcF);
		Length = oUJjrbtQcF;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
		for (int i = 0; i < base.Data.Length; i++)
		{
			base.Data[i] = 85;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DataTail()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		oUJjrbtQcF = 1;
	}
}
