using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiStorage
{
	public const uint SUSI_ID_STORAGE_MAX = 3u;

	public const uint SUSI_ID_STORAGE_STD = 0u;

	public const uint SUSI_ID_STORAGE_OEM0 = 1u;

	public const uint SUSI_ID_STORAGE_OEM1 = 2u;

	public const uint SUSI_ID_STORAGE_TOTAL_SIZE = 0u;

	public const uint SUSI_ID_STORAGE_BLOCK_SIZE = 1u;

	public const uint SUSI_ID_STORAGE_LOCK_STATUS = 65536u;

	public const uint SUSI_ID_STORAGE_PSW_MAX_LEN = 65537u;

	public const uint SUSI_STORAGE_STATUS_LOCK = 1u;

	public const uint SUSI_STORAGE_STATUS_UNLOCK = 0u;

	[DllImport("Susi4")]
	public static extern uint SusiStorageGetCaps(uint Id, uint ItemId, out uint pValue);

	[DllImport("Susi4")]
	public static extern uint SusiStorageAreaRead(uint Id, uint Offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] pBuffer, uint BufLen);

	[DllImport("Susi4")]
	public static extern uint SusiStorageAreaWrite(uint Id, uint Offset, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] pBuffer, uint BufLen);

	[DllImport("Susi4")]
	public static extern uint SusiStorageAreaSetUnlock(uint Id, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pBuffer, uint BufLen);

	[DllImport("Susi4")]
	public static extern uint SusiStorageAreaSetLock(uint Id, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] pBuffer, uint BufLen);
}
