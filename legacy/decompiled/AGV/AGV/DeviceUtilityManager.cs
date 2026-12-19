using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.DeviceUtility;

namespace AGV;

internal static class DeviceUtilityManager
{
	private static AGV.DeviceUtility.DeviceUtilityManager ztR8wyXgHL;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static AGV.DeviceUtility.DeviceUtilityManager yxk8jT0og3()
	{
		return ztR8wyXgHL;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Initialize()
	{
		ztR8wyXgHL = new AGV.DeviceUtility.DeviceUtilityManager();
		ztR8wyXgHL.ConfigFile = "config//DeviceUtilities.config";
		ztR8wyXgHL.Config();
		foreach (DeviceUtilityBase utility in ztR8wyXgHL.Utilities)
		{
			utility.Fault += ik38HP98l7;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ik38HP98l7(object P_0, DeviceFaultEventArgs P_1)
	{
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(P_1.EventCode, Emergency.Unrecoverable));
	}
}
