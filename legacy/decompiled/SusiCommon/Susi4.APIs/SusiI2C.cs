using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiI2C
{
	public const uint SUSI_I2C_MAX_DEVICE = 5u;

	public const uint SUSI_ID_I2C_EXTERNAL = 0u;

	public const uint SUSI_ID_I2C_OEM0 = 1u;

	public const uint SUSI_ID_I2C_OEM1 = 2u;

	public const uint SUSI_ID_I2C_OEM2 = 3u;

	public const uint SUSI_ID_I2C_OEM3 = 4u;

	public const uint SUSI_I2C_STD_CMD = 0u;

	public const uint SUSI_I2C_EXT_CMD = 2147483648u;

	public const uint SUSI_I2C_NO_CMD = 1073741824u;

	public const uint SUSI_I2C_CMD_TYPE_MASK = 3221225472u;

	public const uint SUSI_ID_I2C_MAXIMUM_BLOCK_LENGTH = 0u;

	public static uint SUSI_I2C_ENC_7BIT_ADDR(uint addr)
	{
		return addr << 1;
	}

	public static uint SUSI_I2C_DEC_7BIT_ADDR(uint addr)
	{
		return addr >> 1;
	}

	public static uint SUSI_I2C_ENC_10BIT_ADDR(uint addr)
	{
		return (addr & 0xFF) | ((addr & 0x300) << 1) | 0xF000;
	}

	public static uint SUSI_I2C_DEC_10BIT_ADDR(uint addr)
	{
		return (addr & 0xFF) | ((addr >> 1) & 0x300);
	}

	public static bool SUSI_I2C_IS_10BIT_ADDR(uint addr)
	{
		return (addr & 0xF800) == 61440;
	}

	public static bool SUSI_I2C_IS_7BIT_ADDR(uint addr)
	{
		return !SUSI_I2C_IS_10BIT_ADDR(addr);
	}

	public static uint SUSI_I2C_ENC_STD_CMD(uint cmd)
	{
		return (cmd & 0xFF) | 0;
	}

	public static uint SUSI_I2C_ENC_EXT_CMD(uint cmd)
	{
		return (cmd & 0xFFFF) | 0x80000000u;
	}

	public static uint SUSI_I2C_ENC_NO_CMD(uint cmd)
	{
		return (cmd & 0xFFFF) | 0x40000000;
	}

	public static bool SUSI_I2C_IS_EXT_CMD(uint cmd)
	{
		return (cmd & 0xC0000000u) == 2147483648u;
	}

	public static bool SUSI_I2C_IS_STD_CMD(uint cmd)
	{
		return (cmd & 0xC0000000u) == 0;
	}

	public static bool SUSI_I2C_IS_NO_CMD(uint cmd)
	{
		return (cmd & 0xC0000000u) == 1073741824;
	}

	[DllImport("Susi4")]
	public static extern uint SusiI2CGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiI2CWriteReadCombine(uint Id, byte Addr, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] pWBuffer, uint WriteLen, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 5)] byte[] pRBuffer, uint ReadLen);

	[DllImport("Susi4")]
	public static extern uint SusiI2CReadTransfer(uint Id, uint Addr, uint Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, uint ReadLen);

	[DllImport("Susi4")]
	public static extern uint SusiI2CWriteTransfer(uint Id, uint Addr, uint Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, uint ByteCnt);

	[DllImport("Susi4")]
	public static extern uint SusiI2CProbeDevice(uint Id, uint Addr);

	[DllImport("Susi4")]
	public static extern uint SusiI2CGetFrequency(uint Id, out uint pFreq);

	[DllImport("Susi4")]
	public static extern uint SusiI2CSetFrequency(uint Id, uint Freq);
}
