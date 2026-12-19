using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VirtualVoltageDevice : DataSensor, IVoltageDevice
{
	[CompilerGenerated]
	private double Ie63H69CWp;

	[XmlAttribute]
	public double Voltage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ie63H69CWp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ie63H69CWp = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VirtualVoltageDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
	}
}
