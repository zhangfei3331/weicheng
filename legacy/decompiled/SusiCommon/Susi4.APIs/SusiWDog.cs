using System;
using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiWDog
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate void SUSI_WDT_INT_CALLBACK(IntPtr context);

	public const uint SUSI_ID_WATCHDOG_MAX = 3u;

	public const uint SUSI_ID_WATCHDOG_1 = 0u;

	public const uint SUSI_ID_WATCHDOG_2 = 1u;

	public const uint SUSI_ID_WATCHDOG_3 = 2u;

	public const uint SUSI_WDT_EVENT_TYPE_NONE = 0u;

	public const uint SUSI_WDT_EVENT_TYPE_IRQ = 1u;

	public const uint SUSI_WDT_EVENT_TYPE_SCI = 2u;

	public const uint SUSI_WDT_EVENT_TYPE_PWRBTN = 3u;

	public const uint SUSI_ID_WDT_SUPPORT_FLAGS = 0u;

	public const uint SUSI_ID_WDT_DELAY_MAXIMUM = 1u;

	public const uint SUSI_ID_WDT_DELAY_MINIMUM = 2u;

	public const uint SUSI_ID_WDT_EVENT_MAXIMUM = 3u;

	public const uint SUSI_ID_WDT_EVENT_MINIMUM = 4u;

	public const uint SUSI_ID_WDT_RESET_MAXIMUM = 5u;

	public const uint SUSI_ID_WDT_RESET_MINIMUM = 6u;

	public const uint SUSI_ID_WDT_UNIT_MINIMUM = 15u;

	public const uint SUSI_ID_WDT_DELAY_TIME = 65537u;

	public const uint SUSI_ID_WDT_EVENT_TIME = 65538u;

	public const uint SUSI_ID_WDT_RESET_TIME = 65539u;

	public const uint SUSI_ID_WDT_EVENT_TYPE = 65540u;

	public const uint SUSI_WDT_FLAG_SUPPORT_IRQ = 2u;

	public const uint SUSI_WDT_FLAG_SUPPORT_SCI = 4u;

	public const uint SUSI_WDT_FLAG_SUPPORT_PWRBTN = 8u;

	[DllImport("Susi4")]
	public static extern uint SusiWDogGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiWDogStart(uint Id, uint DelayTime, uint EventTime, uint ResetTime, uint EventType);

	[DllImport("Susi4")]
	public static extern uint SusiWDogStop(uint Id);

	[DllImport("Susi4")]
	public static extern uint SusiWDogTrigger(uint Id);

	[DllImport("Susi4")]
	public static extern uint SusiWDogSetCallBack(uint Id, IntPtr pfnCallback, IntPtr Context);
}
