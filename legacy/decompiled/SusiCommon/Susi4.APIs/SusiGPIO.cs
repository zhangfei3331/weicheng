using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiGPIO
{
	public const uint SUSI_ID_GPIO_INPUT_SUPPORT = 0u;

	public const uint SUSI_ID_GPIO_OUTPUT_SUPPORT = 1u;

	public const uint SUSI_GPIO_OUTPUT = 0u;

	public const uint SUSI_GPIO_INPUT = 1u;

	public const uint SUSI_GPIO_LOW = 0u;

	public const uint SUSI_GPIO_HIGH = 1u;

	public static uint SUSI_ID_GPIO(uint Num)
	{
		return Num;
	}

	public static uint SUSI_ID_GPIO_BANK(uint BankNum)
	{
		return BankNum + 65536;
	}

	public static uint SUSI_ID_GPIO_PIN_BANK(uint GPIO_NUM)
	{
		return 0x10000 | (GPIO_NUM >> 5);
	}

	[DllImport("Susi4")]
	public static extern uint SusiGPIOGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiGPIOGetDirection(uint Id, uint Bitmask, out uint pDirection);

	[DllImport("Susi4")]
	public static extern uint SusiGPIOSetDirection(uint Id, uint Bitmask, uint Direction);

	[DllImport("Susi4")]
	public static extern uint SusiGPIOGetLevel(uint Id, uint Bitmask, out uint pLevel);

	[DllImport("Susi4")]
	public static extern uint SusiGPIOSetLevel(uint Id, uint Bitmask, uint Level);
}
