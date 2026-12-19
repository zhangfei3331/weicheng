using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class RebotCounterBalanceForkHandleUtils : DeviceUtilityBase, IForkHandleUtils
{
	private HandleDevice R1wQZUgu2x;

	private HandleDevice XFQQ4TrWe8;

	[CompilerGenerated]
	private string KcOQTkfeOv;

	[XmlAttribute]
	public string Functions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KcOQTkfeOv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KcOQTkfeOv = value;
		}
	}

	public ForkChannel ForkChannel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (XFQQ4TrWe8.Velocity != 0.0)
			{
				return ForkChannel.Z;
			}
			if (R1wQZUgu2x.Velocity != 0.0)
			{
				return ForkChannel.Y;
			}
			return ForkChannel.Undefined;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (XFQQ4TrWe8.Velocity != 0.0)
			{
				return XFQQ4TrWe8.Velocity;
			}
			if (R1wQZUgu2x.Velocity != 0.0)
			{
				return R1wQZUgu2x.Velocity;
			}
			return 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RebotCounterBalanceForkHandleUtils()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		R1wQZUgu2x = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Y;
		});
		XFQQ4TrWe8 = SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		R6BQjDYS7Z(ref R1wQZUgu2x, Function.Y);
		R6BQjDYS7Z(ref XFQQ4TrWe8, Function.Z);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void R6BQjDYS7Z(ref HandleDevice P_0, Function P_1)
	{
		if (P_0 == null)
		{
			if (Functions.Contains(P_1.ToString()))
			{
				throw new ArgumentNullException($"missing HandleDevice in {P_1}");
			}
			P_0 = new HandleDevice();
		}
	}
}
