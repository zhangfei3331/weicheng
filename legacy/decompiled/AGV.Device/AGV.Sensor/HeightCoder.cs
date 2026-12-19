using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HeightCoder : ForkDisplacementSencer
{
	[XmlIgnore]
	public override string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "Z";
		}
	}

	[XmlIgnore]
	public double Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.RealValue;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HeightCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.Magnification = 0.00025;
	}
}
