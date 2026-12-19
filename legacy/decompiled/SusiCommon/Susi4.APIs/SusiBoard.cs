using System.Runtime.InteropServices;
using System.Text;

namespace Susi4.APIs;

public static class SusiBoard
{
	public const uint SUSI_ID_UNKNOWN = uint.MaxValue;

	public const uint SUSI_ID_GET_SPEC_VERSION = 0u;

	public const uint SUSI_ID_BOARD_BOOT_COUNTER_VAL = 1u;

	public const uint SUSI_ID_BOARD_RUNNING_TIME_METER_VAL = 2u;

	public const uint SUSI_ID_BOARD_PNPID_VAL = 3u;

	public const uint SUSI_ID_BOARD_PLATFORM_REV_VAL = 4u;

	public const uint SUSI_ID_BOARD_DRIVER_VERSION_VAL = 65536u;

	public const uint SUSI_ID_BOARD_LIB_VERSION_VAL = 65537u;

	public const uint SUSI_ID_BOARD_FIRMWARE_VERSION_VAL = 65538u;

	public const uint SUSI_ID_HWM_TEMP_MAX = 10u;

	public const uint SUSI_ID_HWM_TEMP_CPU = 131072u;

	public const uint SUSI_ID_HWM_TEMP_CHIPSET = 131073u;

	public const uint SUSI_ID_HWM_TEMP_SYSTEM = 131074u;

	public const uint SUSI_ID_HWM_TEMP_CPU2 = 131075u;

	public const uint SUSI_ID_HWM_TEMP_OEM0 = 131076u;

	public const uint SUSI_ID_HWM_TEMP_OEM1 = 131077u;

	public const uint SUSI_ID_HWM_TEMP_OEM2 = 131078u;

	public const uint SUSI_ID_HWM_TEMP_OEM3 = 131079u;

	public const uint SUSI_ID_HWM_TEMP_OEM4 = 131080u;

	public const uint SUSI_ID_HWM_TEMP_OEM5 = 131081u;

	public const uint SUSI_ID_HWM_VOLTAGE_MAX = 23u;

	public const uint SUSI_ID_HWM_VOLTAGE_VCORE = 135168u;

	public const uint SUSI_ID_HWM_VOLTAGE_VCORE2 = 135169u;

	public const uint SUSI_ID_HWM_VOLTAGE_2V5 = 135170u;

	public const uint SUSI_ID_HWM_VOLTAGE_3V3 = 135171u;

	public const uint SUSI_ID_HWM_VOLTAGE_5V = 135172u;

	public const uint SUSI_ID_HWM_VOLTAGE_12V = 135173u;

	public const uint SUSI_ID_HWM_VOLTAGE_5VSB = 135174u;

	public const uint SUSI_ID_HWM_VOLTAGE_3VSB = 135175u;

	public const uint SUSI_ID_HWM_VOLTAGE_VBAT = 135176u;

	public const uint SUSI_ID_HWM_VOLTAGE_5NV = 135177u;

	public const uint SUSI_ID_HWM_VOLTAGE_12NV = 135178u;

	public const uint SUSI_ID_HWM_VOLTAGE_VTT = 135179u;

	public const uint SUSI_ID_HWM_VOLTAGE_24V = 135180u;

	public const uint SUSI_ID_HWM_VOLTAGE_DC = 135181u;

	public const uint SUSI_ID_HWM_VOLTAGE_DCSTBY = 135182u;

	public const uint SUSI_ID_HWM_VOLTAGE_VBATLI = 135183u;

	public const uint SUSI_ID_HWM_VOLTAGE_OEM0 = 135184u;

	public const uint SUSI_ID_HWM_VOLTAGE_OEM1 = 135185u;

	public const uint SUSI_ID_HWM_VOLTAGE_OEM2 = 135186u;

	public const uint SUSI_ID_HWM_VOLTAGE_OEM3 = 135187u;

	public const uint SUSI_ID_HWM_VOLTAGE_1V05 = 135188u;

	public const uint SUSI_ID_HWM_VOLTAGE_1V5 = 135189u;

	public const uint SUSI_ID_HWM_VOLTAGE_1V8 = 135190u;

	public const uint SUSI_ID_HWM_FAN_MAX = 10u;

	public const uint SUSI_ID_HWM_FAN_CPU = 139264u;

	public const uint SUSI_ID_HWM_FAN_SYSTEM = 139265u;

	public const uint SUSI_ID_HWM_FAN_CPU2 = 139266u;

	public const uint SUSI_ID_HWM_FAN_OEM0 = 139267u;

	public const uint SUSI_ID_HWM_FAN_OEM1 = 139268u;

	public const uint SUSI_ID_HWM_FAN_OEM2 = 139269u;

	public const uint SUSI_ID_HWM_FAN_OEM3 = 139270u;

	public const uint SUSI_ID_HWM_FAN_OEM4 = 139271u;

	public const uint SUSI_ID_HWM_FAN_OEM5 = 139272u;

	public const uint SUSI_ID_HWM_FAN_OEM6 = 139273u;

	public const uint SUSI_ID_HWM_CURRENT_MAX = 3u;

	public const uint SUSI_ID_HWM_CURRENT_OEM0 = 143360u;

	public const uint SUSI_ID_HWM_CURRENT_OEM1 = 143361u;

	public const uint SUSI_ID_HWM_CURRENT_OEM2 = 143362u;

	public const uint SUSI_ID_HWM_CASEOPEN_MAX = 3u;

	public const uint SUSI_ID_HWM_CASEOPEN_OEM0 = 147456u;

	public const uint SUSI_ID_HWM_CASEOPEN_OEM1 = 147457u;

	public const uint SUSI_ID_HWM_CASEOPEN_OEM2 = 147458u;

	public const uint CASEOPEN_CLEAR_CMD = 1437226410u;

	public const uint SUSI_ID_SMBUS_SUPPORTED = 196608u;

	public const uint SUSI_SMBUS_EXTERNAL_SUPPORTED = 1u;

	public const uint SUSI_SMBUS_OEM0_SUPPORTED = 2u;

	public const uint SUSI_SMBUS_OEM1_SUPPORTED = 4u;

	public const uint SUSI_SMBUS_OEM2_SUPPORTED = 8u;

	public const uint SUSI_SMBUS_OEM3_SUPPORTED = 16u;

	public const uint SUSI_ID_I2C_SUPPORTED = 196864u;

	public const uint SUSI_I2C_EXTERNAL_SUPPORTED = 1u;

	public const uint SUSI_I2C_OEM0_SUPPORTED = 2u;

	public const uint SUSI_I2C_OEM1_SUPPORTED = 4u;

	public const uint SUSI_I2C_OEM2_SUPPORTED = 8u;

	public const uint SUSI_KELVINS_OFFSET = 2731u;

	public const uint SUSI_ID_GET_NAME_MASK = 4026531840u;

	public const uint SUSI_ID_BASE_GET_NAME_HWM = 0u;

	public const uint SUSI_ID_BASE_GET_NAME_HWM_FANCONTROL = 268435456u;

	public const uint SUSI_ID_BASE_GET_NAME_I2C = 536870912u;

	public const uint SUSI_ID_BASE_GET_NAME_SMB = 805306368u;

	public const uint SUSI_ID_BASE_GET_NAME_GPIO = 1073741824u;

	public const uint SUSI_ID_BASE_GET_NAME_WDT = 1342177280u;

	public const uint SUSI_ID_BASE_GET_NAME_VGA_BACKLIGHT = 1610612736u;

	public const uint SUSI_ID_BASE_GET_NAME_STORAGE = 1879048192u;

	public const uint SUSI_ID_BASE_GET_NAME_TML = 2147483648u;

	public const uint SUSI_ID_BASE_GET_NAME_INFO = 2415919104u;

	public const uint SUSI_ID_BOARD_MANUFACTURER_STR = 0u;

	public const uint SUSI_ID_BOARD_NAME_STR = 1u;

	public const uint SUSI_ID_BOARD_REVISION_STR = 2u;

	public const uint SUSI_ID_BOARD_SERIAL_STR = 3u;

	public const uint SUSI_ID_BOARD_BIOS_REVISION_STR = 4u;

	public const uint SUSI_ID_BOARD_HW_REVISION_STR = 5u;

	public const uint SUSI_ID_BOARD_PLATFORM_TYPE_STR = 6u;

	public const uint SUSI_ID_BOARD_OEM0_STR = 16u;

	public const uint SUSI_ID_BOARD_OEM1_STR = 17u;

	public const uint SUSI_ID_BOARD_OEM2_STR = 18u;

	public static uint SusiEncodeCelcius(uint Celsius)
	{
		return Celsius * 10 + 2731;
	}

	public static float SusiDecodeCelcius(uint KelvinsTenth)
	{
		return (float)((long)(int)KelvinsTenth - 2731L) / 10f;
	}

	[DllImport("Susi4")]
	public static extern uint SusiBoardGetValue(uint Id, ref uint pValue);

	public static uint SUSI_ID_GET_NAME_BASE(uint Id)
	{
		return Id & 0xF0000000u;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_HWM(uint Id)
	{
		return Id | 0;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_HWM_FANCONTROL(uint Id)
	{
		return Id | 0x10000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_I2C(uint Id)
	{
		return Id | 0x20000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_SMB(uint Id)
	{
		return Id | 0x30000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_GPIO(uint Id)
	{
		return Id | 0x40000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_WDT(uint Id)
	{
		return Id | 0x50000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_VGA_BACKLIGHT(uint Id)
	{
		return Id | 0x60000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_STORAGE(uint Id)
	{
		return Id | 0x70000000;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_TML(uint Id)
	{
		return Id | 0x80000000u;
	}

	public static uint SUSI_ID_MAPPING_GET_NAME_INFO(uint Id)
	{
		return Id | 0x90000000u;
	}

	[DllImport("Susi4")]
	public static extern uint SusiBoardGetStringA(uint Id, StringBuilder pBuffer, ref uint pBufLen);

	[DllImport("Susi4")]
	public static extern uint SusiBoardReadIO(ushort Port, ref uint pValue, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardWriteIO(ushort Port, uint Value, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardReadPCI(byte Bus, byte Device, byte Function, uint Offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 5)] byte[] pData, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardWritePCI(byte Bus, byte Device, byte Function, uint Offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 5)] byte[] pData, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardReadMemory(uint Address, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pData, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardWriteMemory(uint Address, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pData, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiBoardReadMSR(uint index, ref uint EAX, ref uint EDX);

	[DllImport("Susi4")]
	public static extern uint SusiBoardWriteMSR(uint index, uint EAX, uint EDX);
}
