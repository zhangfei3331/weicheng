using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class NullSencer : DataSensor
{
	private static readonly int oX7ybH81m3;

	[CompilerGenerated]
	private int Ln4yvFhpXC;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ln4yvFhpXC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ln4yvFhpXC = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NullSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(oX7ybH81m3);
		Length = oX7ybH81m3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static NullSencer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		oX7ybH81m3 = 1;
	}
}
