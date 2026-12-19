using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VoltageDevice : SimpleDataSensor, IItemsDisplay, IVoltageDevice
{
	public double Voltage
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
			return "电压";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VoltageDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}
}
