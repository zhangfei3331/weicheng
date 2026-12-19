using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class WeightSensor : SimpleDataSensor, IItemsDisplay
{
	public double Weight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0.0;
		}
	}

	public bool Alarmed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return false;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "重量传感器";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WeightSensor()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}
}
