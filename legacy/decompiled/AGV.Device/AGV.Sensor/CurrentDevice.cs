using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class CurrentDevice : SimpleDataSensor
{
	public double Current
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
			return "电流";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CurrentDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}
}
