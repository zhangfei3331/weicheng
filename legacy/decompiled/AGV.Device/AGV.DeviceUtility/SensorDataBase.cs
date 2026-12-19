using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public abstract class SensorDataBase
{
	[CompilerGenerated]
	private int TlUQpEl6oH;

	[XmlAttribute]
	public int Offset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TlUQpEl6oH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TlUQpEl6oH = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config()
	{
	}

	public abstract string GetString(byte[] data);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected SensorDataBase()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
