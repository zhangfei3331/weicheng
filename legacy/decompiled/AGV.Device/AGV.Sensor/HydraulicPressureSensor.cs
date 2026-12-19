using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HydraulicPressureSensor : SimpleDataSensor, IItemsDisplay
{
	public double Pressure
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
			return "液压传感器";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HydraulicPressureSensor()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
