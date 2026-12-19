using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VirtualBattery : DataSensor, IBatterySencer
{
	[CompilerGenerated]
	private float DKG3XO6Ndd;

	[XmlAttribute]
	public float Percentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DKG3XO6Ndd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DKG3XO6Ndd = value;
		}
	}

	public float BatteryPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Percentage;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VirtualBattery()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
		Percentage = 0.2f;
	}
}
