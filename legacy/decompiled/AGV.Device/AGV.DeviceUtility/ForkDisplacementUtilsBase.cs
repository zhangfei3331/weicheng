using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class ForkDisplacementUtilsBase : DeviceUtilityBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public string Function;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass0_0()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetForkDisplacementSensor_003Eb__0(IDistanceSensor item)
		{
			if (item.Function == Function)
			{
				return item.Priority == Priority.Primary;
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetForkDisplacementSensor_003Eb__1(IDistanceSensor item)
		{
			if (item.Function == Function)
			{
				return item.Priority == Priority.Secondary;
			}
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected IDistanceSensor GetForkDisplacementSensor(string Function)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals3.Function = Function;
		IDistanceSensor distanceSensor = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == CS_0024_003C_003E8__locals3.Function && item.Priority == Priority.Primary;
		});
		if (distanceSensor == null)
		{
			distanceSensor = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
			{
				return item.Function == CS_0024_003C_003E8__locals3.Function && item.Priority == Priority.Secondary;
			});
		}
		return distanceSensor;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForkDisplacementUtilsBase()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
