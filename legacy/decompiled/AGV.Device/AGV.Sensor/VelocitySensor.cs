using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class VelocitySensor : SimpleDataSensor, IVelocityDevice, IItemsDisplay
{
	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (base.DataSpan.TotalSeconds == 0.0)
			{
				return 0.0;
			}
			return Distance / base.DataSpan.TotalSeconds;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (base.Is32Bit)
			{
				return (double)(Value - base.LastValue) * base.Magnification;
			}
			return (double)(short)(Value - base.LastValue) * base.Magnification;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public VelocitySensor()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}
}
