using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HolzerCoder : VelocitySensor
{
	[CompilerGenerated]
	private string FHK3pnjDTa;

	[XmlAttribute]
	public string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FHK3pnjDTa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FHK3pnjDTa = value;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "行走编码器" + Function;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HolzerCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		FHK3pnjDTa = "L";
		base._002Ector();
	}
}
