using System.Runtime.CompilerServices;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class ReachForkDisplacementUtils : ForkDisplacementUtilsBase, IForkDisplacementUtils
{
	private IDistanceSensor JfGPE6vEIR;

	private IDistanceSensor sg2PonWatg;

	private IDistanceSensor ztJPs14Lma;

	private IDistanceSensor p3ZPimCgHu;

	private IDistanceSensor SRSP5LdOJP;

	public string Functions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "XYZPC";
		}
	}

	public double Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (ztJPs14Lma != null)
			{
				return ztJPs14Lma.Distance;
			}
			return 0.0;
		}
	}

	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (JfGPE6vEIR != null)
			{
				return JfGPE6vEIR.Distance;
			}
			return 0.0;
		}
	}

	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (sg2PonWatg != null)
			{
				return sg2PonWatg.Distance;
			}
			return 0.0;
		}
	}

	public double P
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (p3ZPimCgHu != null)
			{
				return p3ZPimCgHu.Distance;
			}
			return 0.0;
		}
	}

	public double C
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (SRSP5LdOJP != null)
			{
				return SRSP5LdOJP.Distance;
			}
			return 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReachForkDisplacementUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		JfGPE6vEIR = GetForkDisplacementSensor("X");
		sg2PonWatg = GetForkDisplacementSensor("Y");
		ztJPs14Lma = GetForkDisplacementSensor("Z");
		p3ZPimCgHu = GetForkDisplacementSensor("P");
		SRSP5LdOJP = GetForkDisplacementSensor("C");
	}
}
