using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiSMB
{
	public const uint SUSI_SMBUS_MAX_DEVICE = 5u;

	public const uint SUSI_ID_SMBUS_EXTERNAL = 0u;

	public const uint SUSI_ID_SMBUS_OEM0 = 1u;

	public const uint SUSI_ID_SMBUS_OEM1 = 2u;

	public const uint SUSI_ID_SMBUS_OEM2 = 3u;

	public const uint SUSI_ID_SMBUS_OEM3 = 4u;

	[DllImport("Susi4")]
	public static extern uint SusiSMBReadByte(uint Id, byte Addr, byte Cmd, out byte pBuffer);

	[DllImport("Susi4")]
	public static extern uint SusiSMBWriteByte(uint Id, byte Addr, byte Cmd, byte Data);

	[DllImport("Susi4")]
	public static extern uint SusiSMBReadWord(uint Id, byte Addr, byte Cmd, out ushort pBuffer);

	[DllImport("Susi4")]
	public static extern uint SusiSMBWriteWord(uint Id, byte Addr, byte Cmd, ushort Data);

	[DllImport("Susi4")]
	public static extern uint SusiSMBReceiveByte(uint Id, byte Addr, out byte pBuffer);

	[DllImport("Susi4")]
	public static extern uint SusiSMBSendByte(uint Id, byte Addr, byte Data);

	[DllImport("Susi4")]
	public static extern uint SusiSMBReadQuick(uint Id, byte Addr);

	[DllImport("Susi4")]
	public static extern uint SusiSMBWriteQuick(uint Id, byte Addr);

	[DllImport("Susi4")]
	public static extern uint SusiSMBReadBlock(uint Id, byte Addr, byte Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, ref uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiSMBWriteBlock(uint Id, byte Addr, byte Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiSMBI2CReadBlock(uint Id, byte Addr, byte Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, uint Length);

	[DllImport("Susi4")]
	public static extern uint SusiSMBI2CWriteBlock(uint Id, byte Addr, byte Cmd, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] byte[] pBuffer, uint Length);
}
