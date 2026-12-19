using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class PalletTruckForkHandleUtils : DeviceUtilityBase, IForkHandleUtils
{
	private SwitchSencer Tg6PlYa1kZ;

	public ForkChannel ForkChannel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Tg6PlYa1kZ.HandleLiftDown || Tg6PlYa1kZ.HandleLiftUp)
			{
				return ForkChannel.Z;
			}
			return ForkChannel.Undefined;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Tg6PlYa1kZ.HandleLiftUp)
			{
				return 0.1;
			}
			if (Tg6PlYa1kZ.HandleLiftDown)
			{
				return -0.1;
			}
			return 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PalletTruckForkHandleUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		Tg6PlYa1kZ = SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}
}
