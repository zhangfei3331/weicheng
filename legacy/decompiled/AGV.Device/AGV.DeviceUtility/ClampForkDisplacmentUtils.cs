using System.Runtime.CompilerServices;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class ClampForkDisplacmentUtils : ForkDisplacementUtilsBase, IForkDisplacementUtils
{
	private IDistanceSensor CcgPJtimDR;

	private IDistanceSensor KXaP3vxqDp;

	private IDistanceSensor wYXPyNl6B3;

	public string Functions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "YZC";
		}
	}

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0.0;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (CcgPJtimDR != null && KXaP3vxqDp != null)
			{
				return (CcgPJtimDR.Distance - KXaP3vxqDp.Distance) / 2.0;
			}
			return 0.0;
		}
	}

	public double Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (wYXPyNl6B3 != null)
			{
				return wYXPyNl6B3.Distance;
			}
			return 0.0;
		}
	}

	public double P
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0.0;
		}
	}

	public double C
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (CcgPJtimDR != null && KXaP3vxqDp != null)
			{
				return CcgPJtimDR.Distance + KXaP3vxqDp.Distance;
			}
			return 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ClampForkDisplacmentUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		wYXPyNl6B3 = GetForkDisplacementSensor("Z");
		CcgPJtimDR = GetForkDisplacementSensor("LC");
		KXaP3vxqDp = GetForkDisplacementSensor("RC");
	}
}
