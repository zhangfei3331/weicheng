using System.Runtime.InteropServices;

namespace ForkingPerceptionDebugAssistant;

public class ForkingPerception
{
	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_loadParames@20")]
	public static extern int LoadParameters(AGVParam agv_param);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_config@4")]
	public static extern bool config(int mode);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_moveAndScanConfig@8")]
	public static extern bool moveAndScanConfig(MODE mode, float theory_height);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendData@64")]
	public static extern void sendData(SensorData sensordata, ref CheckResult checkresult, int cardkey);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendDataForMoveScan@80")]
	public unsafe static extern void sendDataForMoveScan(SensorData sensordata, ref CheckResult checkresult, int cardkey, byte* arr, ref int arr_len, Argument* args, ref int arg_len);

	[DllImport("ForkingPerceptionModule.dll", EntryPoint = "_sendDataForSafetyCheck@4")]
	public static extern int sendDataForSafetyCheck(int channel);
}
