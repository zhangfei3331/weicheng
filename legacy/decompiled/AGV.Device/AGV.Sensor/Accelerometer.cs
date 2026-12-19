using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Accelerometer : SimpleDataSensor
{
	private string TbPfQgEMX;

	[XmlAttribute]
	public string Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TbPfQgEMX;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			TbPfQgEMX = value.Trim().ToUpper();
		}
	}

	public double Acceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return base.RealValue;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "加速度计" + Function;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Accelerometer()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
		Function = "X";
	}
}
