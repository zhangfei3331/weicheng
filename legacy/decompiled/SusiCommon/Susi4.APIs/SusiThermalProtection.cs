using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiThermalProtection
{
	public struct SusiThermalProtect
	{
		public uint SourceId;

		public uint EventType;

		public uint SendEventTemperature;

		public uint ClearEventTemperature;
	}

	public const uint SUSI_ID_THERMAL_MAX = 4u;

	public const uint SUSI_ID_THERMAL_PROTECT_1 = 0u;

	public const uint SUSI_ID_THERMAL_PROTECT_2 = 1u;

	public const uint SUSI_ID_THERMAL_PROTECT_3 = 2u;

	public const uint SUSI_ID_THERMAL_PROTECT_4 = 3u;

	public const uint SUSI_ID_TP_EVENT_SUPPORT_FLAGS = 0u;

	public const uint SUSI_ID_TP_EVENT_TRIGGER_MAXIMUM = 1u;

	public const uint SUSI_ID_TP_EVENT_TRIGGER_MINIMUM = 2u;

	public const uint SUSI_ID_TP_EVENT_CLEAR_MAXIMUM = 3u;

	public const uint SUSI_ID_TP_EVENT_CLEAR_MINIMUM = 4u;

	public const uint SUSI_THERMAL_FLAG_SUPPORT_SHUTDOWN = 1u;

	public const uint SUSI_THERMAL_FLAG_SUPPORT_THROTTLE = 2u;

	public const uint SUSI_THERMAL_FLAG_SUPPORT_POWEROFF = 4u;

	public const uint SUSI_THERMAL_EVENT_SHUTDOWN = 0u;

	public const uint SUSI_THERMAL_EVENT_THROTTLE = 1u;

	public const uint SUSI_THERMAL_EVENT_POWEROFF = 2u;

	public const uint SUSI_THERMAL_EVENT_NONE = 255u;

	[DllImport("Susi4")]
	public static extern uint SusiThermalProtectionGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiThermalProtectionSetConfig(uint Id, ref SusiThermalProtect pConfig);

	[DllImport("Susi4")]
	public static extern uint SusiThermalProtectionGetConfig(uint Id, out SusiThermalProtect pConfig);
}
