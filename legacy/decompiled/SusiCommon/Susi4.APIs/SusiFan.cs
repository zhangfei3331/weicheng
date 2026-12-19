using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiFan
{
	public struct AutoFan
	{
		public uint TmlSource;

		public uint OpMode;

		public uint LowStopLimit;

		public uint LowLimit;

		public uint HighLimit;

		public uint MinPWM;

		public uint MaxPWM;

		public uint MinRPM;

		public uint MaxRPM;
	}

	public struct SusiFanControl
	{
		public uint Mode;

		public uint PWM;

		public AutoFan AutoControl;
	}

	public const uint SUSI_ID_FC_CONTROL_SUPPORT_FLAGS = 0u;

	public const uint SUSI_ID_FC_AUTO_SUPPORT_FLAGS = 1u;

	public const uint SUSI_FC_FLAG_SUPPORT_OFF_MODE = 1u;

	public const uint SUSI_FC_FLAG_SUPPORT_FULL_MODE = 2u;

	public const uint SUSI_FC_FLAG_SUPPORT_MANUAL_MODE = 4u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_MODE = 8u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_LOW_STOP = 1u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_LOW_LIMIT = 2u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_HIGH_LIMIT = 4u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_PWM = 256u;

	public const uint SUSI_FC_FLAG_SUPPORT_AUTO_RPM = 512u;

	public const uint SUSI_FAN_AUTO_CTRL_OPMODE_PWM = 0u;

	public const uint SUSI_FAN_AUTO_CTRL_OPMODE_RPM = 1u;

	public const uint SUSI_FAN_CTRL_MODE_OFF = 0u;

	public const uint SUSI_FAN_CTRL_MODE_FULL = 1u;

	public const uint SUSI_FAN_CTRL_MODE_MANUAL = 2u;

	public const uint SUSI_FAN_CTRL_MODE_AUTO = 3u;

	[DllImport("Susi4")]
	public static extern uint SusiFanControlGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiFanControlGetConfig(uint Id, out SusiFanControl pConfig);

	[DllImport("Susi4")]
	public static extern uint SusiFanControlSetConfig(uint Id, ref SusiFanControl Config);
}
