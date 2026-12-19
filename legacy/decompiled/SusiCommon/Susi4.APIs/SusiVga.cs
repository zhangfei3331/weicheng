using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiVga
{
	public const uint SUSI_ID_BACKLIGHT_MAX = 3u;

	public const uint SUSI_ID_BACKLIGHT_1 = 0u;

	public const uint SUSI_ID_BACKLIGHT_2 = 1u;

	public const uint SUSI_ID_BACKLIGHT_3 = 2u;

	public const uint SUSI_ID_VGA_BRIGHTNESS_MAXIMUM = 65536u;

	public const uint SUSI_ID_VGA_BRIGHTNESS_MINIMUM = 65537u;

	public const uint SUSI_BACKLIGHT_SET_OFF = 0u;

	public const uint SUSI_BACKLIGHT_SET_ON = 1u;

	public const uint SUSI_BACKLIGHT_LEVEL_MAXIMUM = 9u;

	public const uint SUSI_BACKLIGHT_LEVEL_MINIMUM = 0u;

	public const uint SUSI_SCREEN_ON = 1u;

	public const uint SUSI_SCREEN_OFF = 0u;

	public const uint SUSI_BACKLIGHT_POLARITY_ON = 1u;

	public const uint SUSI_BACKLIGHT_POLARITY_OFF = 0u;

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetBacklightEnable(uint Id, out uint pEnable);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetBacklightEnable(uint Id, uint Enable);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetBacklightBrightness(uint Id, out uint pBright);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetBacklightBrightness(uint Id, uint Bright);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetBacklightLevel(uint Id, out uint pLevel);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetBacklightLevel(uint Id, uint Level);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetScreenEnable(uint Id, out uint pEnable);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetScreenEnable(uint Id, uint Enable);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetPolarity(uint Id, out uint pPolarity);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetPolarity(uint Id, uint Polarity);

	[DllImport("Susi4")]
	public static extern uint SusiVgaGetFrequency(uint Id, out uint pFrequency);

	[DllImport("Susi4")]
	public static extern uint SusiVgaSetFrequency(uint Id, uint Frequency);
}
