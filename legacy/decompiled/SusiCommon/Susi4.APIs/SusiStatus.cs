namespace Susi4.APIs;

public static class SusiStatus
{
	public const uint SUSI_STATUS_NOT_INITIALIZED = uint.MaxValue;

	public const uint SUSI_STATUS_INITIALIZED = 4294967294u;

	public const uint SUSI_STATUS_ALLOC_ERROR = 4294967293u;

	public const uint SUSI_STATUS_DRIVER_TIMEOUT = 4294967292u;

	public const uint SUSI_STATUS_INVALID_PARAMETER = 4294967039u;

	public const uint SUSI_STATUS_INVALID_BLOCK_ALIGNMENT = 4294967038u;

	public const uint SUSI_STATUS_INVALID_BLOCK_LENGTH = 4294967037u;

	public const uint SUSI_STATUS_INVALID_DIRECTION = 4294967036u;

	public const uint SUSI_STATUS_INVALID_BITMASK = 4294967035u;

	public const uint SUSI_STATUS_RUNNING = 4294967034u;

	public const uint SUSI_STATUS_UNSUPPORTED = 4294966527u;

	public const uint SUSI_STATUS_NOT_FOUND = 4294966271u;

	public const uint SUSI_STATUS_TIMEOUT = 4294966270u;

	public const uint SUSI_STATUS_BUSY_COLLISION = 4294966269u;

	public const uint SUSI_STATUS_READ_ERROR = 4294966015u;

	public const uint SUSI_STATUS_WRITE_ERROR = 4294966014u;

	public const uint SUSI_STATUS_MORE_DATA = 4294965759u;

	public const uint SUSI_STATUS_ERROR = 4294963455u;

	public const uint SUSI_STATUS_SUCCESS = 0u;
}
