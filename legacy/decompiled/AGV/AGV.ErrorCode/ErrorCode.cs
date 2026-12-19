using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ErrorCode;

public static class ErrorCode
{
	public static int LoadingHorizontalError;

	public static int ManualCharging;

	public static int PerceptionHeightLow;

	public static int NoCardDetected;

	public static int NotEnoughHeight;

	public const int ChargingSlow = 35651629;

	public static int WifiChargingError;

	public static int SmokeDetectedError;

	public static int SafetySeat;

	public static int LowLayerResetNeeded;

	public static int NoControlPath;

	public static int RearLaser;

	public const int ChargingSlowFromDevice = 35651645;

	public static int LightCurtain;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ErrorCode()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		LoadingHorizontalError = 37748787;
		ManualCharging = 37749266;
		PerceptionHeightLow = 37749267;
		NoCardDetected = 37749272;
		NotEnoughHeight = 37749269;
		WifiChargingError = 37748788;
		SmokeDetectedError = 37748789;
		SafetySeat = 37748790;
		LowLayerResetNeeded = 35651639;
		NoControlPath = 34603065;
		RearLaser = 36700216;
		LightCurtain = 37748793;
	}
}
